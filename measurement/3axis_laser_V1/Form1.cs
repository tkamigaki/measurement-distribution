using SHOT302GSLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PS4000Lib;

namespace _3axis_laser_V1
{
    public partial class Form1 : Form
    {
        SHOT304GS cnt = null;//ステージ: インスタンス生成
        //ArduinoCtrl cntArduino = null;
        PS4000 cntPico = null;

        // ===== PicoScope 電圧レンジ =====
        // レンジを変えるときはここだけ書き換える
        // （SetVoltage と CSV の電圧換算の両方に自動で反映される）
        readonly PS4000Lib.Range rangeA = PS4000Lib.Range.Range_100MV;
        readonly PS4000Lib.Range rangeB = PS4000Lib.Range.Range_1V;

        // PS4000 の ADC フルスケール値
        const double ADC_MAX = 32764.0;

        // スキャン時，ステージ移動後に待つ時間 [ms]
        const int SETTLE_MS = 600;

        // トリガー待ちがこれ以上続いたら画面に表示する [s]
        const double TRIGGER_WARN_SEC = 5.0;

        // ===== 測定状態 =====
        enum MeasState { Disconnected, Idle, Scanning, Continuous, OneData }
        MeasState state = MeasState.Disconnected;
        Color lampColor = Color.Gray;

        // 中断・終了ボタン用
        CancellationTokenSource stopCts = null;

        // 測定スレッド → 画面表示 の受け渡し
        readonly object progressLock = new object();
        int scanDone = 0;
        int scanTotal = 0;
        DateTime scanStart;
        int contCount = 0;
        DateTime contNext;
        bool acquiring = false;          // Pico で取得中（トリガー待ちを含む）
        DateTime acquireStart;

        System.Windows.Forms.Timer uiTimer;

        // ===== スリープ防止（Windows API） =====
        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);
        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;

        // 測定中だけ自動スリープを止める（画面の消灯は止めない）
        void PreventSleep(bool on)
        {
            SetThreadExecutionState(on ? (ES_CONTINUOUS | ES_SYSTEM_REQUIRED) : ES_CONTINUOUS);
        }

        public Form1()
        {
            InitializeComponent();
            //cntArduino = new ArduinoCtrl();
            cntPico = new PS4000();

            // 進捗表示の更新（0.5 秒ごと）
            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 500;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();

            ApplyState(MeasState.Disconnected);
        }

        // =========================================================
        //  共通処理
        // =========================================================

        // Range 列挙子の名前（例: Range_2V, Range_500MV）からフルスケール電圧[V]を求める
        static double RangeToVolts(PS4000Lib.Range r)
        {
            string s = r.ToString().Replace("Range_", "").ToUpper();
            if (s.EndsWith("MV"))
                return double.Parse(s.Substring(0, s.Length - 2)) / 1000.0;
            if (s.EndsWith("V"))
                return double.Parse(s.Substring(0, s.Length - 1));
            throw new ArgumentException("Unknown range: " + r);
        }

        // 日時の文字列（例: 20261210_143005）
        static string Stamp(DateTime t)
        {
            return t.ToString("yyyyMMdd_HHmmss");
        }

        // 例: scan_xy_20261210_143005 フォルダを作成（exe と同じ場所）
        static string CreateFolder(string prefix, DateTime t)
        {
            string dir = prefix + "_" + Stamp(t);
            Directory.CreateDirectory(dir);
            return dir;
        }

        // 同名ファイルがあれば _2, _3 ... を付ける
        static string UniquePath(string folder, string baseName)
        {
            string path = Path.Combine(folder, baseName + ".csv");
            int i = 2;
            while (File.Exists(path))
            {
                path = Path.Combine(folder, baseName + "_" + i + ".csv");
                i++;
            }
            return path;
        }

        static string FormatSpan(TimeSpan t)
        {
            if (t < TimeSpan.Zero) t = TimeSpan.Zero;
            return string.Format("{0}:{1:00}:{2:00}", (int)t.TotalHours, t.Minutes, t.Seconds);
        }

        // 取得データを CSV に書き出す
        // 列: chA[ADC], chB[ADC], chA[V], chB[V]
        // BNC 直結のためプローブ倍率は掛けない
        void WriteCsv(string path, short[][][] res)
        {
            double vA = RangeToVolts(rangeA);
            double vB = RangeToVolts(rangeB);

            using (var writer = new StreamWriter(path))
            {
                for (int seg = 0; seg < res.Length; seg++)
                {
                    for (int i = 0; i < res[seg][0].Length; i++)
                    {
                        var chA = res[seg][0][i];
                        var chB = res[seg][1][i];
                        var chA_V = chA / ADC_MAX * vA;
                        var chB_V = chB / ADC_MAX * vB;
                        writer.WriteLine(chA + "," + chB + "," + chA_V + "," + chB_V);
                    }
                }
            }
        }

        // 計測条件をフォルダ内に記録（あとで換算を確認できるように）
        void WriteSettings(string folder, string extra)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Created = " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
            sb.AppendLine("ChannelA range = " + rangeA + " (" + RangeToVolts(rangeA) + " V)");
            sb.AppendLine("ChannelB range = " + rangeB + " (" + RangeToVolts(rangeB) + " V)");
            sb.AppendLine("ADC max = " + ADC_MAX);
            sb.AppendLine("CSV columns: chA[ADC], chB[ADC], chA[V], chB[V]");
            sb.Append(extra);
            File.WriteAllText(Path.Combine(folder, "measurement_settings.txt"), sb.ToString());
        }

        // Pico で 1 回取得（トリガー待ちを含む）
        short[][][] Acquire()
        {
            lock (progressLock)
            {
                acquiring = true;
                acquireStart = DateTime.Now;
            }
            try
            {
                return cntPico.CollectBlockRapid(1);
            }
            finally
            {
                lock (progressLock) { acquiring = false; }
            }
        }

        // 軸の対応: x = Second, y = Third, z = First
        // （button_Move の cnt.Move(z, x, y) と同じ）
        void MoveAxis(char axis, int um)
        {
            switch (axis)
            {
                case 'x': cnt.MoveTo(SHOT302GSLib.Axis.Second, um); break;
                case 'y': cnt.MoveTo(SHOT302GSLib.Axis.Third, um); break;
                case 'z': cnt.MoveTo(SHOT302GSLib.Axis.First, um); break;
            }
        }

        // =========================================================
        //  状態表示（ランプ・ボタンの有効/無効）
        // =========================================================

        void ApplyState(MeasState s)
        {
            state = s;
            bool idle = (s == MeasState.Idle);
            bool editable = (s == MeasState.Idle || s == MeasState.Disconnected);

            button_Connect.Enabled = (s == MeasState.Disconnected);

            // 待機中だけ押せるもの
            button_MoveOrigin.Enabled = idle;
            button_Move.Enabled = idle;
            button_SetLogicalOrigin.Enabled = idle;
            button_Move_to_Logical_Origin.Enabled = idle;
            button_Scan.Enabled = idle;
            button_ContStart.Enabled = idle;
            button_OneData.Enabled = idle;

            // 測定中だけ押せるもの
            button_ScanAbort.Enabled = (s == MeasState.Scanning);
            button_ContStop.Enabled = (s == MeasState.Continuous);

            // 入力欄
            textBox_Xaxis.Enabled = editable;
            textBox_Yaxis.Enabled = editable;
            textBox_Zaxis.Enabled = editable;
            radioButton_XY.Enabled = editable;
            radioButton_XZ.Enabled = editable;
            radioButton_YZ.Enabled = editable;
            textBox_interval.Enabled = editable;
            UpdateScanInputs();

            // ランプ
            if (s == MeasState.Disconnected)
            {
                lampColor = Color.Gray;
                label_status.Text = "未接続";
            }
            else if (idle)
            {
                lampColor = Color.LimeGreen;
                label_status.Text = "待機中（測定可能）";
            }
            else
            {
                lampColor = Color.Red;
                label_status.Text = StatusText();
            }
            panel_lamp.Invalidate();
        }

        string StatusText()
        {
            switch (state)
            {
                case MeasState.Scanning: return "測定中（スキャン）";
                case MeasState.Continuous: return "測定中（連続測定）";
                case MeasState.OneData: return "測定中（1点取得）";
                default: return "";
            }
        }

        // 選択中のスキャン面（"xy", "xz", "yz"）
        string SelectedPlane()
        {
            if (radioButton_XZ.Checked) return "xz";
            if (radioButton_YZ.Checked) return "yz";
            return "xy";
        }

        // スキャン面で使わない軸の入力欄は無効にする
        void UpdateScanInputs()
        {
            bool editable = (state == MeasState.Idle || state == MeasState.Disconnected);
            string p = SelectedPlane();
            textBox_x_scan_step.Enabled = editable && p.Contains("x");
            textBox_x_scan_width.Enabled = editable && p.Contains("x");
            textBox_y_scan_step.Enabled = editable && p.Contains("y");
            textBox_y_scan_width.Enabled = editable && p.Contains("y");
            textBox_z_scan_step.Enabled = editable && p.Contains("z");
            textBox_z_scan_width.Enabled = editable && p.Contains("z");
        }

        private void radioButton_plane_CheckedChanged(object sender, EventArgs e)
        {
            UpdateScanInputs();
        }

        private void panel_lamp_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(1, 1, panel_lamp.Width - 3, panel_lamp.Height - 3);
            using (var b = new SolidBrush(lampColor))
                e.Graphics.FillEllipse(b, r);
            using (var p = new Pen(Color.DimGray))
                e.Graphics.DrawEllipse(p, r);
        }

        // 0.5 秒ごとに進捗表示を更新
        private void UiTimer_Tick(object sender, EventArgs e)
        {
            if (state == MeasState.Disconnected || state == MeasState.Idle) return;

            DateTime now = DateTime.Now;
            int done, total, count;
            DateTime start, next;
            bool acq;
            DateTime acqStart;
            lock (progressLock)
            {
                done = scanDone; total = scanTotal; start = scanStart;
                count = contCount; next = contNext;
                acq = acquiring; acqStart = acquireStart;
            }

            // ランプ横の表示（トリガーが来ないときに分かるように）
            string status = StatusText();
            if (stopCts != null && stopCts.IsCancellationRequested)
                status += " 停止処理中…";
            else if (acq && (now - acqStart).TotalSeconds > TRIGGER_WARN_SEC)
                status += " トリガー待ち " + (int)(now - acqStart).TotalSeconds + " 秒";
            label_status.Text = status;

            if (state == MeasState.Scanning)
            {
                TimeSpan elapsed = now - start;
                string remain = "計算中";
                string finish = "－";
                if (done > 0)
                {
                    var r = TimeSpan.FromTicks((long)(elapsed.Ticks * (double)(total - done) / done));
                    remain = "約" + FormatSpan(r);
                    finish = (now + r).ToString("MM/dd HH:mm");
                }
                label_scan_progress.Text = string.Format(
                    "進捗：{0} / {1} 点　経過 {2}　残り {3}　終了予定 {4}",
                    done, total, FormatSpan(elapsed), remain, finish);
            }
            else if (state == MeasState.Continuous)
            {
                label_cont_count.Text = "取得回数：" + count + " 回";
                if (acq)
                    label_cont_next.Text = "次の測定まで：取得中";
                else
                {
                    TimeSpan r = next - now;
                    if (r < TimeSpan.Zero) r = TimeSpan.Zero;
                    label_cont_next.Text = string.Format("次の測定まで：{0}分{1:00}秒（{2}）",
                        (int)r.TotalMinutes, r.Seconds, next.ToString("HH:mm:ss"));
                }
            }
        }

        // =========================================================
        //  接続・切断
        // =========================================================

        private void button_Connect_Click(object sender, EventArgs e)
        {
            try
            {
                //ステージ接続
                cnt = SHOT304GS.Create("kashiwa_3E0.xml");
                cnt.Open("COM19");
                //Arduino接続
                //cntArduino.Open_arduino("COM3");

                //picoオープン
                cntPico.Open();
                //サンプリング間隔 100*(timebase + 1) ns
                uint timebase = (1 - 1);//この場合, 0.1us    変更点
                cntPico.SetTimebase(ref timebase, out int _);

                // レンジはクラス先頭の rangeA / rangeB で変更する
                cntPico.SetVoltage(Channel.ChannelA, rangeA);
                cntPico.SetVoltage(Channel.ChannelB, rangeB);

                // Trigger Setting
                cntPico.AddTriggerProperties(Channel.ChannelA, 20);
                // 以下は💩仕様のせいで
                // 使わなくても指定しないとダメ
                cntPico.AddTriggerConditions(new TriggerConditions(
                        TriggerState.True, // ChannelA
                        TriggerState.DontCare, // ChannelB
                        TriggerState.DontCare, // ChannelC
                        TriggerState.DontCare, // ChannelD
                        TriggerState.DontCare, // Channel ext
                        TriggerState.DontCare, // Channel aux
                        TriggerState.DontCare  // Channel pwq
                    ));
                cntPico.AddTriggerThresholdDirection(ThresholdDirection.Rising); // ChannnelA
                cntPico.AddTriggerThresholdDirection(ThresholdDirection.None); // ChannnelB
                cntPico.AddTriggerThresholdDirection(ThresholdDirection.None); // ChannnelC
                cntPico.AddTriggerThresholdDirection(ThresholdDirection.None); // ChannnelD
                cntPico.AddTriggerThresholdDirection(ThresholdDirection.None); // Channnel ext
                cntPico.AddTriggerThresholdDirection(ThresholdDirection.None); // Channnel aux
                // この組み合わせで, 立ち上がりがTrueならトリガー

                ApplyState(MeasState.Idle);
            }
            catch (Exception ex)
            {
                MessageBox.Show("接続に失敗しました。\n" + ex.Message, "Connect",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MyClose()
        {
            stopCts?.Cancel();
            PreventSleep(false);
            cntPico?.Close();
            cnt?.Dispose();//ステージポートクローズ
            //cntArduino?.Close_arduino();//Arduinoポートクローズ
            Environment.Exit(-1);
        }

        private void button_Disonnect_Click(object sender, EventArgs e)
        {
            MyClose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MyClose();
        }

        // =========================================================
        //  ステージ手動操作
        // =========================================================

        //機械原点に移動
        private void button_MoveOrigin_Click(object sender, EventArgs e)
        {
            cnt.ReturnToMechanicalOrigin();
        }

        //手動で移動(um単位)
        private void button_Move_Click(object sender, EventArgs e)
        {
            int x_manual, y_manual, z_manual;
            if (!int.TryParse(textBox_Xaxis.Text, out x_manual) ||
                !int.TryParse(textBox_Yaxis.Text, out y_manual) ||
                !int.TryParse(textBox_Zaxis.Text, out z_manual))
            {
                MessageBox.Show("移動量は整数（um）で入力してください。");
                return;
            }
            cnt.Move(z_manual, x_manual, y_manual);
        }

        //現在位置を論理原点にする
        private void button_SetLogicalOrigin_Click(object sender, EventArgs e)
        {
            cnt.ReturnToLogicOrigin();//中心
        }

        private void button_Move_to_Logical_Origin_Click(object sender, EventArgs e)
        {
            cnt.MoveTo(0, 0, 0);
        }

        // =========================================================
        //  スキャン（XY / XZ / YZ）
        // =========================================================

        TextBox StepBox(char axis)
        {
            if (axis == 'x') return textBox_x_scan_step;
            if (axis == 'y') return textBox_y_scan_step;
            return textBox_z_scan_step;
        }

        TextBox WidthBox(char axis)
        {
            if (axis == 'x') return textBox_x_scan_width;
            if (axis == 'y') return textBox_y_scan_width;
            return textBox_z_scan_width;
        }

        // 論理原点を中心に -width/2 ～ +width/2 を step 刻みで
        static int[] ScanPoints(int step, int width)
        {
            var list = new List<int>();
            for (int p = -width / 2; p <= width / 2; p += step)
                list.Add(p);
            return list.ToArray();
        }

        private async void button_Scan_Click(object sender, EventArgs e)
        {
            if (state != MeasState.Idle) return;

            string plane = SelectedPlane();
            char a1 = plane[0];
            char a2 = plane[1];

            int step1, step2, width1, width2;
            if (!int.TryParse(StepBox(a1).Text, out step1) || !int.TryParse(StepBox(a2).Text, out step2) ||
                !int.TryParse(WidthBox(a1).Text, out width1) || !int.TryParse(WidthBox(a2).Text, out width2))
            {
                MessageBox.Show("ScanStep / ScanWidth は整数（um）で入力してください。");
                return;
            }
            if (step1 <= 0 || step2 <= 0 || width1 < 0 || width2 < 0)
            {
                MessageBox.Show("ScanStep は 1 以上、ScanWidth は 0 以上にしてください。");
                return;
            }

            int[] p1 = ScanPoints(step1, width1);
            int[] p2 = ScanPoints(step2, width2);

            DateTime t0 = DateTime.Now;
            string folder = CreateFolder("scan_" + plane, t0);
            WriteSettings(folder,
                "Scan plane = " + plane.ToUpper() + "\r\n" +
                a1 + ": step " + step1 + " um, width " + width1 + " um, " + p1.Length + " points\r\n" +
                a2 + ": step " + step2 + " um, width " + width2 + " um, " + p2.Length + " points\r\n" +
                "Settle time = " + SETTLE_MS + " ms\r\n");

            lock (progressLock)
            {
                scanDone = 0;
                scanTotal = p1.Length * p2.Length;
                scanStart = t0;
            }
            label_scan_folder.Text = "保存先：" + folder;
            label_scan_progress.Text = string.Format("進捗：0 / {0} 点", p1.Length * p2.Length);

            stopCts = new CancellationTokenSource();
            CancellationToken tk = stopCts.Token;
            ApplyState(MeasState.Scanning);
            PreventSleep(true);

            bool aborted = false;
            Exception error = null;
            try
            {
                aborted = await Task.Run(() => RunScan(plane, p1, p2, folder, tk));
            }
            catch (Exception ex)
            {
                error = ex;
            }
            finally
            {
                PreventSleep(false);
                ApplyState(MeasState.Idle);
            }

            int done;
            lock (progressLock) { done = scanDone; }
            string result = (error != null) ? "エラー" : (aborted ? "中断" : "完了");
            label_scan_progress.Text = string.Format("進捗：{0}　{1} / {2} 点　所要 {3}",
                result, done, p1.Length * p2.Length, FormatSpan(DateTime.Now - t0));

            if (error != null)
                MessageBox.Show("スキャン中にエラーが発生しました。\n" + error.Message, "Scan",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // 測定スレッドで実行。中断されたら true を返す
        bool RunScan(string plane, int[] p1, int[] p2, string folder, CancellationToken tk)
        {
            char a1 = plane[0];
            char a2 = plane[1];

            foreach (int v1 in p1)
            {
                foreach (int v2 in p2)
                {
                    if (tk.IsCancellationRequested) return true;

                    //ステージ移動（スキャンしない軸は動かさない）
                    MoveAxis(a1, v1);
                    MoveAxis(a2, v2);

                    Thread.Sleep(SETTLE_MS);

                    //pico読み込み
                    var res = Acquire();

                    // 例: xy_x_-1200um_y_300um.csv
                    string name = plane + "_" + a1 + "_" + v1 + "um_" + a2 + "_" + v2 + "um.csv";
                    WriteCsv(Path.Combine(folder, name), res);

                    lock (progressLock) { scanDone++; }
                }
            }
            return false;
        }

        private void button_ScanAbort_Click(object sender, EventArgs e)
        {
            stopCts?.Cancel();
            button_ScanAbort.Enabled = false;
        }

        // =========================================================
        //  連続測定（1点を一定間隔で取得）
        // =========================================================

        private async void button_ContStart_Click(object sender, EventArgs e)
        {
            if (state != MeasState.Idle) return;

            double intervalMin;
            if (!double.TryParse(textBox_interval.Text, out intervalMin) || intervalMin <= 0)
            {
                MessageBox.Show("測定間隔は 0 より大きい数（分）で入力してください。");
                return;
            }

            DateTime t0 = DateTime.Now;
            string folder = CreateFolder("continuous", t0);
            WriteSettings(folder, "Interval = " + intervalMin + " min\r\n");

            lock (progressLock)
            {
                contCount = 0;
                contNext = t0;
            }
            label_cont_folder.Text = "保存先：" + folder;
            label_cont_count.Text = "取得回数：0 回";

            stopCts = new CancellationTokenSource();
            CancellationToken tk = stopCts.Token;
            ApplyState(MeasState.Continuous);
            PreventSleep(true);

            Exception error = null;
            try
            {
                await Task.Run(() => RunContinuous(intervalMin, folder, tk));
            }
            catch (Exception ex)
            {
                error = ex;
            }
            finally
            {
                PreventSleep(false);
                ApplyState(MeasState.Idle);
            }

            int count;
            lock (progressLock) { count = contCount; }
            label_cont_count.Text = "取得回数：" + count + " 回（" + (error != null ? "エラーで停止" : "終了") + "）";
            label_cont_next.Text = "次の測定まで：－";

            if (error != null)
                MessageBox.Show("連続測定中にエラーが発生しました。\n" + error.Message, "連続測定",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // 測定スレッドで実行。開始直後に 1 回目を取り，以降は開始時刻から interval ごと
        void RunContinuous(double intervalMin, string folder, CancellationToken tk)
        {
            TimeSpan interval = TimeSpan.FromMinutes(intervalMin);
            DateTime next = DateTime.Now;

            while (!tk.IsCancellationRequested)
            {
                lock (progressLock) { contNext = next; }

                // 次の測定時刻まで待つ（終了ボタンですぐ抜ける）
                TimeSpan wait = next - DateTime.Now;
                if (wait > TimeSpan.Zero && tk.WaitHandle.WaitOne(wait))
                    return;

                // ファイル名は取得した日時（例: 20261210_150000.csv）
                DateTime t = DateTime.Now;
                var res = Acquire();
                WriteCsv(UniquePath(folder, Stamp(t)), res);

                lock (progressLock) { contCount++; }

                // 取得に時間がかかって予定を過ぎた分は飛ばす
                next += interval;
                while (next <= DateTime.Now) next += interval;
            }
        }

        private void button_ContStop_Click(object sender, EventArgs e)
        {
            stopCts?.Cancel();
            button_ContStop.Enabled = false;
        }

        // =========================================================
        //  1点取得
        // =========================================================

        private async void button_OneData_Click(object sender, EventArgs e)
        {
            if (state != MeasState.Idle) return;

            // 1点取得は日ごとのフォルダにまとめる（例: onedata_20261210）
            DateTime t = DateTime.Now;
            string folder = "onedata_" + t.ToString("yyyyMMdd");
            Directory.CreateDirectory(folder);
            if (!File.Exists(Path.Combine(folder, "measurement_settings.txt")))
                WriteSettings(folder, "");

            stopCts = null;
            ApplyState(MeasState.OneData);
            try
            {
                await Task.Run(() =>
                {
                    Thread.Sleep(SETTLE_MS);
                    var res = Acquire();
                    WriteCsv(UniquePath(folder, Stamp(t)), res);
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("取得中にエラーが発生しました。\n" + ex.Message, "OneData",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ApplyState(MeasState.Idle);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox_Zaxis_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
