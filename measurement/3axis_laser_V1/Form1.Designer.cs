namespace _3axis_laser_V1
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージ リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.button_Connect = new System.Windows.Forms.Button();
            this.button_Disonnect = new System.Windows.Forms.Button();
            this.button_MoveOrigin = new System.Windows.Forms.Button();
            this.panel_lamp = new System.Windows.Forms.Panel();
            this.label_status = new System.Windows.Forms.Label();
            this.groupBox_manual = new System.Windows.Forms.GroupBox();
            this.label_x_manual = new System.Windows.Forms.Label();
            this.label_y_manual = new System.Windows.Forms.Label();
            this.label_z_manual = new System.Windows.Forms.Label();
            this.label_manual = new System.Windows.Forms.Label();
            this.textBox_Xaxis = new System.Windows.Forms.TextBox();
            this.textBox_Yaxis = new System.Windows.Forms.TextBox();
            this.textBox_Zaxis = new System.Windows.Forms.TextBox();
            this.label_unit_um_1 = new System.Windows.Forms.Label();
            this.button_Move = new System.Windows.Forms.Button();
            this.button_SetLogicalOrigin = new System.Windows.Forms.Button();
            this.button_Move_to_Logical_Origin = new System.Windows.Forms.Button();
            this.groupBox_scan = new System.Windows.Forms.GroupBox();
            this.label_plane = new System.Windows.Forms.Label();
            this.radioButton_XY = new System.Windows.Forms.RadioButton();
            this.radioButton_XZ = new System.Windows.Forms.RadioButton();
            this.radioButton_YZ = new System.Windows.Forms.RadioButton();
            this.label_x_scan = new System.Windows.Forms.Label();
            this.label_y_scan = new System.Windows.Forms.Label();
            this.label_z_scan = new System.Windows.Forms.Label();
            this.label_scan_step = new System.Windows.Forms.Label();
            this.textBox_x_scan_step = new System.Windows.Forms.TextBox();
            this.textBox_y_scan_step = new System.Windows.Forms.TextBox();
            this.textBox_z_scan_step = new System.Windows.Forms.TextBox();
            this.label_unit_um = new System.Windows.Forms.Label();
            this.label_scan_width = new System.Windows.Forms.Label();
            this.textBox_x_scan_width = new System.Windows.Forms.TextBox();
            this.textBox_y_scan_width = new System.Windows.Forms.TextBox();
            this.textBox_z_scan_width = new System.Windows.Forms.TextBox();
            this.label_unit_um_2 = new System.Windows.Forms.Label();
            this.button_Scan = new System.Windows.Forms.Button();
            this.button_ScanAbort = new System.Windows.Forms.Button();
            this.label_scan_progress = new System.Windows.Forms.Label();
            this.label_scan_folder = new System.Windows.Forms.Label();
            this.groupBox_cont = new System.Windows.Forms.GroupBox();
            this.label_interval = new System.Windows.Forms.Label();
            this.textBox_interval = new System.Windows.Forms.TextBox();
            this.label_interval_unit = new System.Windows.Forms.Label();
            this.button_ContStart = new System.Windows.Forms.Button();
            this.button_ContStop = new System.Windows.Forms.Button();
            this.label_cont_count = new System.Windows.Forms.Label();
            this.label_cont_next = new System.Windows.Forms.Label();
            this.label_cont_folder = new System.Windows.Forms.Label();
            this.button_OneData = new System.Windows.Forms.Button();
            this.groupBox_manual.SuspendLayout();
            this.groupBox_scan.SuspendLayout();
            this.groupBox_cont.SuspendLayout();
            this.SuspendLayout();
            //
            // button_Connect
            //
            this.button_Connect.Location = new System.Drawing.Point(12, 10);
            this.button_Connect.Name = "button_Connect";
            this.button_Connect.Size = new System.Drawing.Size(95, 31);
            this.button_Connect.TabIndex = 0;
            this.button_Connect.Text = "Connect";
            this.button_Connect.UseVisualStyleBackColor = true;
            this.button_Connect.Click += new System.EventHandler(this.button_Connect_Click);
            //
            // button_MoveOrigin
            //
            this.button_MoveOrigin.Location = new System.Drawing.Point(115, 10);
            this.button_MoveOrigin.Name = "button_MoveOrigin";
            this.button_MoveOrigin.Size = new System.Drawing.Size(106, 31);
            this.button_MoveOrigin.TabIndex = 1;
            this.button_MoveOrigin.Text = "MoveOrigin";
            this.button_MoveOrigin.UseVisualStyleBackColor = true;
            this.button_MoveOrigin.Click += new System.EventHandler(this.button_MoveOrigin_Click);
            //
            // panel_lamp
            //
            this.panel_lamp.Location = new System.Drawing.Point(480, 14);
            this.panel_lamp.Name = "panel_lamp";
            this.panel_lamp.Size = new System.Drawing.Size(24, 24);
            this.panel_lamp.TabIndex = 2;
            this.panel_lamp.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_lamp_Paint);
            //
            // label_status
            //
            this.label_status.AutoSize = true;
            this.label_status.Font = new System.Drawing.Font("MS UI Gothic", 11F, System.Drawing.FontStyle.Bold);
            this.label_status.Location = new System.Drawing.Point(510, 18);
            this.label_status.Name = "label_status";
            this.label_status.Size = new System.Drawing.Size(52, 15);
            this.label_status.TabIndex = 3;
            this.label_status.Text = "未接続";
            //
            // groupBox_manual
            //
            this.groupBox_manual.Controls.Add(this.label_x_manual);
            this.groupBox_manual.Controls.Add(this.label_y_manual);
            this.groupBox_manual.Controls.Add(this.label_z_manual);
            this.groupBox_manual.Controls.Add(this.label_manual);
            this.groupBox_manual.Controls.Add(this.textBox_Xaxis);
            this.groupBox_manual.Controls.Add(this.textBox_Yaxis);
            this.groupBox_manual.Controls.Add(this.textBox_Zaxis);
            this.groupBox_manual.Controls.Add(this.label_unit_um_1);
            this.groupBox_manual.Controls.Add(this.button_Move);
            this.groupBox_manual.Controls.Add(this.button_SetLogicalOrigin);
            this.groupBox_manual.Controls.Add(this.button_Move_to_Logical_Origin);
            this.groupBox_manual.Location = new System.Drawing.Point(12, 50);
            this.groupBox_manual.Name = "groupBox_manual";
            this.groupBox_manual.Size = new System.Drawing.Size(676, 78);
            this.groupBox_manual.TabIndex = 4;
            this.groupBox_manual.TabStop = false;
            this.groupBox_manual.Text = "ステージ手動移動";
            //
            // label_x_manual
            //
            this.label_x_manual.AutoSize = true;
            this.label_x_manual.Location = new System.Drawing.Point(93, 20);
            this.label_x_manual.Name = "label_x_manual";
            this.label_x_manual.Size = new System.Drawing.Size(11, 12);
            this.label_x_manual.TabIndex = 0;
            this.label_x_manual.Text = "x";
            //
            // label_y_manual
            //
            this.label_y_manual.AutoSize = true;
            this.label_y_manual.Location = new System.Drawing.Point(185, 20);
            this.label_y_manual.Name = "label_y_manual";
            this.label_y_manual.Size = new System.Drawing.Size(11, 12);
            this.label_y_manual.TabIndex = 1;
            this.label_y_manual.Text = "y";
            //
            // label_z_manual
            //
            this.label_z_manual.AutoSize = true;
            this.label_z_manual.Location = new System.Drawing.Point(277, 20);
            this.label_z_manual.Name = "label_z_manual";
            this.label_z_manual.Size = new System.Drawing.Size(10, 12);
            this.label_z_manual.TabIndex = 2;
            this.label_z_manual.Text = "z";
            //
            // label_manual
            //
            this.label_manual.AutoSize = true;
            this.label_manual.Location = new System.Drawing.Point(10, 42);
            this.label_manual.Name = "label_manual";
            this.label_manual.Size = new System.Drawing.Size(41, 12);
            this.label_manual.TabIndex = 3;
            this.label_manual.Text = "Manual";
            //
            // textBox_Xaxis
            //
            this.textBox_Xaxis.Location = new System.Drawing.Point(60, 39);
            this.textBox_Xaxis.Name = "textBox_Xaxis";
            this.textBox_Xaxis.Size = new System.Drawing.Size(76, 19);
            this.textBox_Xaxis.TabIndex = 4;
            this.textBox_Xaxis.Text = "0";
            //
            // textBox_Yaxis
            //
            this.textBox_Yaxis.Location = new System.Drawing.Point(152, 39);
            this.textBox_Yaxis.Name = "textBox_Yaxis";
            this.textBox_Yaxis.Size = new System.Drawing.Size(76, 19);
            this.textBox_Yaxis.TabIndex = 5;
            this.textBox_Yaxis.Text = "0";
            //
            // textBox_Zaxis
            //
            this.textBox_Zaxis.Location = new System.Drawing.Point(244, 39);
            this.textBox_Zaxis.Name = "textBox_Zaxis";
            this.textBox_Zaxis.Size = new System.Drawing.Size(76, 19);
            this.textBox_Zaxis.TabIndex = 6;
            this.textBox_Zaxis.Text = "0";
            this.textBox_Zaxis.TextChanged += new System.EventHandler(this.textBox_Zaxis_TextChanged);
            //
            // label_unit_um_1
            //
            this.label_unit_um_1.AutoSize = true;
            this.label_unit_um_1.Location = new System.Drawing.Point(326, 42);
            this.label_unit_um_1.Name = "label_unit_um_1";
            this.label_unit_um_1.Size = new System.Drawing.Size(20, 12);
            this.label_unit_um_1.TabIndex = 7;
            this.label_unit_um_1.Text = "um";
            //
            // button_Move
            //
            this.button_Move.Location = new System.Drawing.Point(356, 31);
            this.button_Move.Name = "button_Move";
            this.button_Move.Size = new System.Drawing.Size(60, 33);
            this.button_Move.TabIndex = 8;
            this.button_Move.Text = "Move";
            this.button_Move.UseVisualStyleBackColor = true;
            this.button_Move.Click += new System.EventHandler(this.button_Move_Click);
            //
            // button_SetLogicalOrigin
            //
            this.button_SetLogicalOrigin.Location = new System.Drawing.Point(422, 31);
            this.button_SetLogicalOrigin.Name = "button_SetLogicalOrigin";
            this.button_SetLogicalOrigin.Size = new System.Drawing.Size(115, 33);
            this.button_SetLogicalOrigin.TabIndex = 9;
            this.button_SetLogicalOrigin.Text = "Set Logical Origin";
            this.button_SetLogicalOrigin.UseVisualStyleBackColor = true;
            this.button_SetLogicalOrigin.Click += new System.EventHandler(this.button_SetLogicalOrigin_Click);
            //
            // button_Move_to_Logical_Origin
            //
            this.button_Move_to_Logical_Origin.Location = new System.Drawing.Point(543, 31);
            this.button_Move_to_Logical_Origin.Name = "button_Move_to_Logical_Origin";
            this.button_Move_to_Logical_Origin.Size = new System.Drawing.Size(125, 33);
            this.button_Move_to_Logical_Origin.TabIndex = 10;
            this.button_Move_to_Logical_Origin.Text = "Move to Logical Origin";
            this.button_Move_to_Logical_Origin.UseVisualStyleBackColor = true;
            this.button_Move_to_Logical_Origin.Click += new System.EventHandler(this.button_Move_to_Logical_Origin_Click);
            //
            // groupBox_scan
            //
            this.groupBox_scan.Controls.Add(this.label_plane);
            this.groupBox_scan.Controls.Add(this.radioButton_XY);
            this.groupBox_scan.Controls.Add(this.radioButton_XZ);
            this.groupBox_scan.Controls.Add(this.radioButton_YZ);
            this.groupBox_scan.Controls.Add(this.label_x_scan);
            this.groupBox_scan.Controls.Add(this.label_y_scan);
            this.groupBox_scan.Controls.Add(this.label_z_scan);
            this.groupBox_scan.Controls.Add(this.label_scan_step);
            this.groupBox_scan.Controls.Add(this.textBox_x_scan_step);
            this.groupBox_scan.Controls.Add(this.textBox_y_scan_step);
            this.groupBox_scan.Controls.Add(this.textBox_z_scan_step);
            this.groupBox_scan.Controls.Add(this.label_unit_um);
            this.groupBox_scan.Controls.Add(this.label_scan_width);
            this.groupBox_scan.Controls.Add(this.textBox_x_scan_width);
            this.groupBox_scan.Controls.Add(this.textBox_y_scan_width);
            this.groupBox_scan.Controls.Add(this.textBox_z_scan_width);
            this.groupBox_scan.Controls.Add(this.label_unit_um_2);
            this.groupBox_scan.Controls.Add(this.button_Scan);
            this.groupBox_scan.Controls.Add(this.button_ScanAbort);
            this.groupBox_scan.Controls.Add(this.label_scan_progress);
            this.groupBox_scan.Controls.Add(this.label_scan_folder);
            this.groupBox_scan.Location = new System.Drawing.Point(12, 136);
            this.groupBox_scan.Name = "groupBox_scan";
            this.groupBox_scan.Size = new System.Drawing.Size(676, 180);
            this.groupBox_scan.TabIndex = 5;
            this.groupBox_scan.TabStop = false;
            this.groupBox_scan.Text = "スキャン";
            //
            // label_plane
            //
            this.label_plane.AutoSize = true;
            this.label_plane.Location = new System.Drawing.Point(10, 24);
            this.label_plane.Name = "label_plane";
            this.label_plane.Size = new System.Drawing.Size(58, 12);
            this.label_plane.TabIndex = 0;
            this.label_plane.Text = "スキャン面";
            //
            // radioButton_XY
            //
            this.radioButton_XY.AutoSize = true;
            this.radioButton_XY.Checked = true;
            this.radioButton_XY.Location = new System.Drawing.Point(80, 22);
            this.radioButton_XY.Name = "radioButton_XY";
            this.radioButton_XY.Size = new System.Drawing.Size(39, 16);
            this.radioButton_XY.TabIndex = 1;
            this.radioButton_XY.TabStop = true;
            this.radioButton_XY.Text = "XY";
            this.radioButton_XY.UseVisualStyleBackColor = true;
            this.radioButton_XY.CheckedChanged += new System.EventHandler(this.radioButton_plane_CheckedChanged);
            //
            // radioButton_XZ
            //
            this.radioButton_XZ.AutoSize = true;
            this.radioButton_XZ.Location = new System.Drawing.Point(130, 22);
            this.radioButton_XZ.Name = "radioButton_XZ";
            this.radioButton_XZ.Size = new System.Drawing.Size(39, 16);
            this.radioButton_XZ.TabIndex = 2;
            this.radioButton_XZ.Text = "XZ";
            this.radioButton_XZ.UseVisualStyleBackColor = true;
            this.radioButton_XZ.CheckedChanged += new System.EventHandler(this.radioButton_plane_CheckedChanged);
            //
            // radioButton_YZ
            //
            this.radioButton_YZ.AutoSize = true;
            this.radioButton_YZ.Location = new System.Drawing.Point(180, 22);
            this.radioButton_YZ.Name = "radioButton_YZ";
            this.radioButton_YZ.Size = new System.Drawing.Size(39, 16);
            this.radioButton_YZ.TabIndex = 3;
            this.radioButton_YZ.Text = "YZ";
            this.radioButton_YZ.UseVisualStyleBackColor = true;
            this.radioButton_YZ.CheckedChanged += new System.EventHandler(this.radioButton_plane_CheckedChanged);
            //
            // label_x_scan
            //
            this.label_x_scan.AutoSize = true;
            this.label_x_scan.Location = new System.Drawing.Point(93, 48);
            this.label_x_scan.Name = "label_x_scan";
            this.label_x_scan.Size = new System.Drawing.Size(11, 12);
            this.label_x_scan.TabIndex = 4;
            this.label_x_scan.Text = "x";
            //
            // label_y_scan
            //
            this.label_y_scan.AutoSize = true;
            this.label_y_scan.Location = new System.Drawing.Point(185, 48);
            this.label_y_scan.Name = "label_y_scan";
            this.label_y_scan.Size = new System.Drawing.Size(11, 12);
            this.label_y_scan.TabIndex = 5;
            this.label_y_scan.Text = "y";
            //
            // label_z_scan
            //
            this.label_z_scan.AutoSize = true;
            this.label_z_scan.Location = new System.Drawing.Point(277, 48);
            this.label_z_scan.Name = "label_z_scan";
            this.label_z_scan.Size = new System.Drawing.Size(10, 12);
            this.label_z_scan.TabIndex = 6;
            this.label_z_scan.Text = "z";
            //
            // label_scan_step
            //
            this.label_scan_step.AutoSize = true;
            this.label_scan_step.Location = new System.Drawing.Point(6, 69);
            this.label_scan_step.Name = "label_scan_step";
            this.label_scan_step.Size = new System.Drawing.Size(53, 12);
            this.label_scan_step.TabIndex = 7;
            this.label_scan_step.Text = "ScanStep";
            //
            // textBox_x_scan_step
            //
            this.textBox_x_scan_step.Location = new System.Drawing.Point(60, 66);
            this.textBox_x_scan_step.Name = "textBox_x_scan_step";
            this.textBox_x_scan_step.Size = new System.Drawing.Size(76, 19);
            this.textBox_x_scan_step.TabIndex = 8;
            this.textBox_x_scan_step.Text = "100";
            //
            // textBox_y_scan_step
            //
            this.textBox_y_scan_step.Location = new System.Drawing.Point(152, 66);
            this.textBox_y_scan_step.Name = "textBox_y_scan_step";
            this.textBox_y_scan_step.Size = new System.Drawing.Size(76, 19);
            this.textBox_y_scan_step.TabIndex = 9;
            this.textBox_y_scan_step.Text = "100";
            //
            // textBox_z_scan_step
            //
            this.textBox_z_scan_step.Location = new System.Drawing.Point(244, 66);
            this.textBox_z_scan_step.Name = "textBox_z_scan_step";
            this.textBox_z_scan_step.Size = new System.Drawing.Size(76, 19);
            this.textBox_z_scan_step.TabIndex = 10;
            this.textBox_z_scan_step.Text = "100";
            //
            // label_unit_um
            //
            this.label_unit_um.AutoSize = true;
            this.label_unit_um.Location = new System.Drawing.Point(326, 69);
            this.label_unit_um.Name = "label_unit_um";
            this.label_unit_um.Size = new System.Drawing.Size(20, 12);
            this.label_unit_um.TabIndex = 11;
            this.label_unit_um.Text = "um";
            //
            // label_scan_width
            //
            this.label_scan_width.AutoSize = true;
            this.label_scan_width.Location = new System.Drawing.Point(2, 97);
            this.label_scan_width.Name = "label_scan_width";
            this.label_scan_width.Size = new System.Drawing.Size(58, 12);
            this.label_scan_width.TabIndex = 12;
            this.label_scan_width.Text = "ScanWidth";
            //
            // textBox_x_scan_width
            //
            this.textBox_x_scan_width.Location = new System.Drawing.Point(60, 94);
            this.textBox_x_scan_width.Name = "textBox_x_scan_width";
            this.textBox_x_scan_width.Size = new System.Drawing.Size(76, 19);
            this.textBox_x_scan_width.TabIndex = 13;
            this.textBox_x_scan_width.Text = "2400";
            //
            // textBox_y_scan_width
            //
            this.textBox_y_scan_width.Location = new System.Drawing.Point(152, 94);
            this.textBox_y_scan_width.Name = "textBox_y_scan_width";
            this.textBox_y_scan_width.Size = new System.Drawing.Size(76, 19);
            this.textBox_y_scan_width.TabIndex = 14;
            this.textBox_y_scan_width.Text = "2400";
            //
            // textBox_z_scan_width
            //
            this.textBox_z_scan_width.Location = new System.Drawing.Point(244, 94);
            this.textBox_z_scan_width.Name = "textBox_z_scan_width";
            this.textBox_z_scan_width.Size = new System.Drawing.Size(76, 19);
            this.textBox_z_scan_width.TabIndex = 15;
            this.textBox_z_scan_width.Text = "2400";
            //
            // label_unit_um_2
            //
            this.label_unit_um_2.AutoSize = true;
            this.label_unit_um_2.Location = new System.Drawing.Point(326, 97);
            this.label_unit_um_2.Name = "label_unit_um_2";
            this.label_unit_um_2.Size = new System.Drawing.Size(20, 12);
            this.label_unit_um_2.TabIndex = 16;
            this.label_unit_um_2.Text = "um";
            //
            // button_Scan
            //
            this.button_Scan.Location = new System.Drawing.Point(356, 20);
            this.button_Scan.Name = "button_Scan";
            this.button_Scan.Size = new System.Drawing.Size(200, 93);
            this.button_Scan.TabIndex = 17;
            this.button_Scan.Text = "Scan";
            this.button_Scan.UseVisualStyleBackColor = true;
            this.button_Scan.Click += new System.EventHandler(this.button_Scan_Click);
            //
            // button_ScanAbort
            //
            this.button_ScanAbort.Location = new System.Drawing.Point(562, 20);
            this.button_ScanAbort.Name = "button_ScanAbort";
            this.button_ScanAbort.Size = new System.Drawing.Size(106, 93);
            this.button_ScanAbort.TabIndex = 18;
            this.button_ScanAbort.Text = "中断";
            this.button_ScanAbort.UseVisualStyleBackColor = true;
            this.button_ScanAbort.Click += new System.EventHandler(this.button_ScanAbort_Click);
            //
            // label_scan_progress
            //
            this.label_scan_progress.AutoSize = true;
            this.label_scan_progress.Location = new System.Drawing.Point(10, 128);
            this.label_scan_progress.Name = "label_scan_progress";
            this.label_scan_progress.Size = new System.Drawing.Size(53, 12);
            this.label_scan_progress.TabIndex = 19;
            this.label_scan_progress.Text = "進捗：－";
            //
            // label_scan_folder
            //
            this.label_scan_folder.AutoSize = true;
            this.label_scan_folder.Location = new System.Drawing.Point(10, 152);
            this.label_scan_folder.Name = "label_scan_folder";
            this.label_scan_folder.Size = new System.Drawing.Size(65, 12);
            this.label_scan_folder.TabIndex = 20;
            this.label_scan_folder.Text = "保存先：－";
            //
            // groupBox_cont
            //
            this.groupBox_cont.Controls.Add(this.label_interval);
            this.groupBox_cont.Controls.Add(this.textBox_interval);
            this.groupBox_cont.Controls.Add(this.label_interval_unit);
            this.groupBox_cont.Controls.Add(this.button_ContStart);
            this.groupBox_cont.Controls.Add(this.button_ContStop);
            this.groupBox_cont.Controls.Add(this.label_cont_count);
            this.groupBox_cont.Controls.Add(this.label_cont_next);
            this.groupBox_cont.Controls.Add(this.label_cont_folder);
            this.groupBox_cont.Location = new System.Drawing.Point(12, 324);
            this.groupBox_cont.Name = "groupBox_cont";
            this.groupBox_cont.Size = new System.Drawing.Size(676, 110);
            this.groupBox_cont.TabIndex = 6;
            this.groupBox_cont.TabStop = false;
            this.groupBox_cont.Text = "連続測定（1点）";
            //
            // label_interval
            //
            this.label_interval.AutoSize = true;
            this.label_interval.Location = new System.Drawing.Point(10, 27);
            this.label_interval.Name = "label_interval";
            this.label_interval.Size = new System.Drawing.Size(53, 12);
            this.label_interval.TabIndex = 0;
            this.label_interval.Text = "測定間隔";
            //
            // textBox_interval
            //
            this.textBox_interval.Location = new System.Drawing.Point(70, 24);
            this.textBox_interval.Name = "textBox_interval";
            this.textBox_interval.Size = new System.Drawing.Size(60, 19);
            this.textBox_interval.TabIndex = 1;
            this.textBox_interval.Text = "10";
            //
            // label_interval_unit
            //
            this.label_interval_unit.AutoSize = true;
            this.label_interval_unit.Location = new System.Drawing.Point(136, 27);
            this.label_interval_unit.Name = "label_interval_unit";
            this.label_interval_unit.Size = new System.Drawing.Size(17, 12);
            this.label_interval_unit.TabIndex = 2;
            this.label_interval_unit.Text = "秒";
            //
            // button_ContStart
            //
            this.button_ContStart.Location = new System.Drawing.Point(10, 56);
            this.button_ContStart.Name = "button_ContStart";
            this.button_ContStart.Size = new System.Drawing.Size(120, 40);
            this.button_ContStart.TabIndex = 3;
            this.button_ContStart.Text = "連続測定開始";
            this.button_ContStart.UseVisualStyleBackColor = true;
            this.button_ContStart.Click += new System.EventHandler(this.button_ContStart_Click);
            //
            // button_ContStop
            //
            this.button_ContStop.Location = new System.Drawing.Point(136, 56);
            this.button_ContStop.Name = "button_ContStop";
            this.button_ContStop.Size = new System.Drawing.Size(120, 40);
            this.button_ContStop.TabIndex = 4;
            this.button_ContStop.Text = "連続測定終了";
            this.button_ContStop.UseVisualStyleBackColor = true;
            this.button_ContStop.Click += new System.EventHandler(this.button_ContStop_Click);
            //
            // label_cont_count
            //
            this.label_cont_count.AutoSize = true;
            this.label_cont_count.Location = new System.Drawing.Point(280, 27);
            this.label_cont_count.Name = "label_cont_count";
            this.label_cont_count.Size = new System.Drawing.Size(77, 12);
            this.label_cont_count.TabIndex = 5;
            this.label_cont_count.Text = "取得回数：－";
            //
            // label_cont_next
            //
            this.label_cont_next.AutoSize = true;
            this.label_cont_next.Location = new System.Drawing.Point(280, 51);
            this.label_cont_next.Name = "label_cont_next";
            this.label_cont_next.Size = new System.Drawing.Size(101, 12);
            this.label_cont_next.TabIndex = 6;
            this.label_cont_next.Text = "次の測定まで：－";
            //
            // label_cont_folder
            //
            this.label_cont_folder.AutoSize = true;
            this.label_cont_folder.Location = new System.Drawing.Point(280, 75);
            this.label_cont_folder.Name = "label_cont_folder";
            this.label_cont_folder.Size = new System.Drawing.Size(65, 12);
            this.label_cont_folder.TabIndex = 7;
            this.label_cont_folder.Text = "保存先：－";
            //
            // button_OneData
            //
            this.button_OneData.Location = new System.Drawing.Point(12, 444);
            this.button_OneData.Name = "button_OneData";
            this.button_OneData.Size = new System.Drawing.Size(123, 45);
            this.button_OneData.TabIndex = 7;
            this.button_OneData.Text = "OneData";
            this.button_OneData.UseVisualStyleBackColor = true;
            this.button_OneData.Click += new System.EventHandler(this.button_OneData_Click);
            //
            // button_Disonnect
            //
            this.button_Disonnect.Location = new System.Drawing.Point(420, 450);
            this.button_Disonnect.Name = "button_Disonnect";
            this.button_Disonnect.Size = new System.Drawing.Size(268, 33);
            this.button_Disonnect.TabIndex = 8;
            this.button_Disonnect.Text = "Disonnect";
            this.button_Disonnect.UseVisualStyleBackColor = true;
            this.button_Disonnect.Click += new System.EventHandler(this.button_Disonnect_Click);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Controls.Add(this.button_Connect);
            this.Controls.Add(this.button_MoveOrigin);
            this.Controls.Add(this.panel_lamp);
            this.Controls.Add(this.label_status);
            this.Controls.Add(this.groupBox_manual);
            this.Controls.Add(this.groupBox_scan);
            this.Controls.Add(this.groupBox_cont);
            this.Controls.Add(this.button_OneData);
            this.Controls.Add(this.button_Disonnect);
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox_manual.ResumeLayout(false);
            this.groupBox_manual.PerformLayout();
            this.groupBox_scan.ResumeLayout(false);
            this.groupBox_scan.PerformLayout();
            this.groupBox_cont.ResumeLayout(false);
            this.groupBox_cont.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Connect;
        private System.Windows.Forms.Button button_Disonnect;
        private System.Windows.Forms.Button button_MoveOrigin;
        private System.Windows.Forms.Panel panel_lamp;
        private System.Windows.Forms.Label label_status;
        private System.Windows.Forms.GroupBox groupBox_manual;
        private System.Windows.Forms.Label label_x_manual;
        private System.Windows.Forms.Label label_y_manual;
        private System.Windows.Forms.Label label_z_manual;
        private System.Windows.Forms.Label label_manual;
        private System.Windows.Forms.TextBox textBox_Xaxis;
        private System.Windows.Forms.TextBox textBox_Yaxis;
        private System.Windows.Forms.TextBox textBox_Zaxis;
        private System.Windows.Forms.Label label_unit_um_1;
        private System.Windows.Forms.Button button_Move;
        private System.Windows.Forms.Button button_SetLogicalOrigin;
        private System.Windows.Forms.Button button_Move_to_Logical_Origin;
        private System.Windows.Forms.GroupBox groupBox_scan;
        private System.Windows.Forms.Label label_plane;
        private System.Windows.Forms.RadioButton radioButton_XY;
        private System.Windows.Forms.RadioButton radioButton_XZ;
        private System.Windows.Forms.RadioButton radioButton_YZ;
        private System.Windows.Forms.Label label_x_scan;
        private System.Windows.Forms.Label label_y_scan;
        private System.Windows.Forms.Label label_z_scan;
        private System.Windows.Forms.Label label_scan_step;
        private System.Windows.Forms.TextBox textBox_x_scan_step;
        private System.Windows.Forms.TextBox textBox_y_scan_step;
        private System.Windows.Forms.TextBox textBox_z_scan_step;
        private System.Windows.Forms.Label label_unit_um;
        private System.Windows.Forms.Label label_scan_width;
        private System.Windows.Forms.TextBox textBox_x_scan_width;
        private System.Windows.Forms.TextBox textBox_y_scan_width;
        private System.Windows.Forms.TextBox textBox_z_scan_width;
        private System.Windows.Forms.Label label_unit_um_2;
        private System.Windows.Forms.Button button_Scan;
        private System.Windows.Forms.Button button_ScanAbort;
        private System.Windows.Forms.Label label_scan_progress;
        private System.Windows.Forms.Label label_scan_folder;
        private System.Windows.Forms.GroupBox groupBox_cont;
        private System.Windows.Forms.Label label_interval;
        private System.Windows.Forms.TextBox textBox_interval;
        private System.Windows.Forms.Label label_interval_unit;
        private System.Windows.Forms.Button button_ContStart;
        private System.Windows.Forms.Button button_ContStop;
        private System.Windows.Forms.Label label_cont_count;
        private System.Windows.Forms.Label label_cont_next;
        private System.Windows.Forms.Label label_cont_folder;
        private System.Windows.Forms.Button button_OneData;
    }
}
