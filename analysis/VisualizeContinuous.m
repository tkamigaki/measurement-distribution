function S = VisualizeContinuous(data_folder, opts)
%% =========================================================
%  VisualizeContinuous
%
%  連続測定（continuous_...）の結果を時系列で表示する
%    Ch A : 印加電圧（矩形波）→ 40 kHz 成分（基本波）の実効値で表示（Vpp は表にも残す）
%    Ch B : マイク（音圧）
%
%  駆動周波数（40 kHz）の成分だけを取り出して振幅を求める
%    1. Ch A（印加電圧）のスペクトルから駆動周波数を探す
%    2. Ch A と Ch B を，その周波数の正弦波で最小二乗フィット
%       → その周波数成分の振幅（ノイズや高調波を含まない）
%    サンプリング間隔が分からなくても振幅は正しく求まる
%
%  駆動していないファイル（印加電圧の 40 kHz 成分が中央値の半分未満，
%  または min_drive_amp_V 未満）は自動で除外し，result/excluded_files.txt に残す
%
%  使い方：
%    VisualizeContinuous             … フォルダを選ぶ画面が出るので，continuous_... フォルダを選ぶ
%    VisualizeContinuous(folder)     … フォルダを直接指定
%    ※ CSV のない上のフォルダ（例：18V-driven，T4010A1）を選ぶと，
%      中の continuous_... を全部 BatchVisualizeContinuous でまとめて処理する
%    S = VisualizeContinuous(folder, struct('showFigures', false))
%                                    … 図を画面に出さずに保存だけ（まとめて処理するとき）
%    結果は 測定フォルダ/result/ に保存
%    まとめて処理するときは BatchVisualizeContinuous.m を使う
%
%  戻り値 S：このフォルダの要約（安定区間 = 開始から skip_min 分以降 の平均など）
%% =========================================================

%% ===== 設定 =====

% マイクアンプ感度の逆数 [Pa/mV]（アンプ設定 1 mV/Pa → 1）
coeff_mV2Pa = 1;

% Ch A（印加電圧）にかける倍率
% 10:1 プローブで測っているので 10（BNC 直結なら 1）
gainA = 10;

% PicoScope
ADC_MAX = 32764;
rangeA_V_manual = [];   % 空ならレンジを自動判定。値を入れるとそれを使う [V]
rangeB_V_manual = [];

% 縦軸に出す値：'amplitude'（40 kHz 成分の振幅 = ピーク値）/ 'rms'（40 kHz 成分の実効値）
plot_value = 'rms';

% サンプリング周波数 [Hz]（分かれば入れる。駆動周波数の確認表示に使うだけ）
%   空 [] のままでも振幅の計算には影響しない
fs_Hz = 10e6;         % PicoScope（timebase 0）: 10 MHz
f_drive_Hz = 40e3;   % 想定している駆動周波数（確認用）

% 駆動していないファイルの除外
%   印加電圧の 40 kHz 成分の振幅（プローブ倍率込み）がこれ未満のファイルは除外 [V]
min_drive_amp_V = 1;

% 要約（平均）に使う区間：開始からこの時間 [min] までは捨てる（ならし運転）
skip_min = 2;

% 横軸：'elapsed'（開始からの経過時間。1 時間以内なら [min]，それより長ければ [h]）/ 'datetime'（日時）
time_axis = 'elapsed';

% 見た目
fontName  = 'Times New Roman';
fontSize  = 18;
lineColor = [0 0.35 0.65];

%% ===== 引数 =====

if nargin < 2 || isempty(opts)
    opts = struct();
end
showFigures = getOpt(opts, 'showFigures', true);
if isfield(opts, 'skip_min')
    skip_min = opts.skip_min;
end

%% ===== データフォルダ =====

if nargin < 1 || isempty(data_folder)
    data_folder = uigetdir(pwd, '連続測定のフォルダ（continuous_...）を選んでください');
    if isequal(data_folder, 0)
        error('フォルダが選ばれませんでした。');
    end
end
fprintf('データフォルダ: %s\n', data_folder);

script_name = 'VisualizeContinuous';

%% ===== ファイル一覧（ファイル名 = 取得日時）=====
% 例: 20261211_175458.csv（同じ秒に複数あると 20261211_175458_2.csv）

files = dir(fullfile(data_folder, '*.csv'));
pat = '^(\d{8}_\d{6})(_\d+)?\.csv$';

names = {};
t = datetime.empty(0, 1);
for k = 1:numel(files)
    tok = regexp(files(k).name, pat, 'tokens', 'once');
    if isempty(tok)
        continue;
    end
    names{end+1, 1} = files(k).name; %#ok<AGROW>
    t(end+1, 1) = datetime(tok{1}, 'InputFormat', 'yyyyMMdd_HHmmss'); %#ok<AGROW>
end

if isempty(names)
    % CSV がなくても，中に continuous_... フォルダがあれば まとめて処理 に切り替える
    sub = dir(fullfile(data_folder, '**', 'continuous_*'));
    sub = sub([sub.isdir]);
    if ~isempty(sub)
        fprintf(['このフォルダには CSV がありませんが，中に continuous_... フォルダが %d 個あります。\n' ...
                 'BatchVisualizeContinuous でまとめて処理します。\n\n'], numel(sub));
        S = BatchVisualizeContinuous(data_folder);
        return;
    end
    error(['日時の名前の CSV（例: 20261211_175458.csv）が見つかりません。\n' ...
           'continuous_... フォルダ（CSV が直接入っているフォルダ）を選んでください。']);
end

result_folder = fullfile(data_folder, 'result');
if ~exist(result_folder, 'dir')
    mkdir(result_folder);
end
fprintf('保存先      : %s\n', result_folder);

[t, order] = sort(t);
names = names(order);
N = numel(names);
fprintf('ファイル数  : %d（%s ～ %s）\n', N, ...
    datestr(t(1), 'yyyy/mm/dd HH:MM:SS'), datestr(t(end), 'yyyy/mm/dd HH:MM:SS'));

%% ===== Pico のレンジ =====
% 優先順：手入力 → measurement_settings.txt → CSV の ADC 列と電圧列の比

[rangeA_V, srcA] = getRange(rangeA_V_manual, data_folder, 'A', fullfile(data_folder, names{1}), 1, 3, ADC_MAX);
[rangeB_V, srcB] = getRange(rangeB_V_manual, data_folder, 'B', fullfile(data_folder, names{1}), 2, 4, ADC_MAX);
fprintf('Ch A レンジ : ±%g V（%s）\n', rangeA_V, srcA);
fprintf('Ch B レンジ : ±%g V（%s）\n', rangeB_V, srcB);

%% ===== 読み込み =====

VA_pp  = nan(N, 1);   % 印加電圧：Vpp（最大値 − 最小値）[V]
VA_amp = nan(N, 1);   % 印加電圧：駆動周波数成分（基本波）の振幅 [V]
PB_amp = nan(N, 1);   % 音圧：駆動周波数成分の振幅 [Pa]
VA_rms_all = nan(N, 1);   % 参考：全成分の RMS [V]
PB_rms_all = nan(N, 1);   % 参考：全成分の RMS [Pa]
f_norm = nan(N, 1);   % 駆動周波数（1 サンプルあたりの周期数）
phase_deg = nan(N, 1);    % Ch B の Ch A に対する位相 [deg]
clipA  = false(N, 1); % レンジ飽和
clipB  = false(N, 1);
nSamples = 0;

for k = 1:N
    M = readmatrix(fullfile(data_folder, names{k}));
    nSamples = size(M, 1);

    ok = isfinite(M(:,1)) & isfinite(M(:,2));
    a = M(ok,1);
    b = M(ok,2);

    clipA(k) = any(abs(a) >= ADC_MAX * 0.99);
    clipB(k) = any(abs(b) >= ADC_MAX * 0.99);

    % ADC → V（Ch A はプローブ倍率込み），Ch B は Pa に換算
    vA = a / ADC_MAX * rangeA_V * gainA;
    pB = b / ADC_MAX * rangeB_V * 1000 * coeff_mV2Pa;   % V → mV → Pa

    % 印加電圧の Vpp（矩形波なのでそのまま最大 − 最小）
    VA_pp(k) = max(vA) - min(vA);

    % 参考：全成分の RMS（DC 除去）
    VA_rms_all(k) = sqrt(mean((vA - mean(vA)).^2));
    PB_rms_all(k) = sqrt(mean((pB - mean(pB)).^2));

    % 駆動周波数を Ch A から推定
    f_norm(k) = findPeakFreq(vA);

    % その周波数の正弦波でフィット
    [VA_amp(k), phA] = sineFitAmp(vA, f_norm(k));
    [PB_amp(k), phB] = sineFitAmp(pB, f_norm(k));
    phase_deg(k) = mod(rad2deg(phB - phA) + 180, 360) - 180;

    if mod(k, 50) == 0 || k == N
        fprintf('読み込み %d / %d\n', k, N);
    end
end

%% ===== 駆動していないファイルを除外 =====
% 印加電圧の 40 kHz 成分が出ていないファイル（駆動を止めた後，プローブ外れなど）は
% 駆動周波数を正しく推定できず，音圧の値も意味がないので除外する

thr = max(0.5 * median(VA_amp, 'omitnan'), min_drive_amp_V);
valid = isfinite(VA_amp) & VA_amp >= thr;
excluded = names(~valid);

exclPath = fullfile(result_folder, 'excluded_files.txt');
if any(~valid)
    fprintf('\n駆動電圧が出ていないファイルを %d 個除外します（40 kHz 成分の振幅 < %.3g V）:\n', ...
        nnz(~valid), thr);
    fprintf('  %s\n', excluded{:});
    fid = fopen(exclPath, 'w');
    fprintf(fid, '除外したファイル（印加電圧の 40 kHz 成分の振幅 < %.3g V）\n', thr);
    fprintf(fid, '%s\n', excluded{:});
    fclose(fid);
elseif exist(exclPath, 'file')
    delete(exclPath);   % 前回の結果が残っていれば消す
end

if ~any(valid)
    error(['駆動電圧が出ているファイルがありません（Ch A の信号を確認してください）。' ...
        '40 kHz 成分の振幅の最大値: %.3g V'], max(VA_amp));
end

t = t(valid);  names = names(valid);  N = nnz(valid);
VA_pp = VA_pp(valid);  VA_amp = VA_amp(valid);  PB_amp = PB_amp(valid);
VA_rms_all = VA_rms_all(valid);  PB_rms_all = PB_rms_all(valid);
f_norm = f_norm(valid);  phase_deg = phase_deg(valid);
clipA = clipA(valid);  clipB = clipB(valid);

if any(clipA)
    warning('Ch A がレンジいっぱい（飽和）のファイルが %d 個あります。レンジを上げてください。', nnz(clipA));
end
if any(clipB)
    warning('Ch B がレンジいっぱい（飽和）のファイルが %d 個あります。レンジを上げてください。', nnz(clipB));
end

% 駆動周波数の確認
fprintf('\n駆動周波数（1 波形あたり）: 約 %.1f 周期 / %d サンプル\n', median(f_norm) * nSamples, nSamples);
f_est = NaN;
if ~isempty(fs_Hz)
    f_est = median(f_norm) * fs_Hz;
    fprintf('駆動周波数の推定値: %.2f kHz\n', f_est / 1e3);
    if abs(f_est - f_drive_Hz) > 0.1 * f_drive_Hz
        warning('推定した周波数が %.0f kHz から離れています。fs_Hz の値を確認してください。', f_drive_Hz / 1e3);
    end
end

% 縦軸に使う値
% 印加電圧は 40 kHz 成分（基本波）の実効値
% 振動子は 40 kHz 付近しか音にしないので，音圧と同じ物差しで比べられる
VA_rms40 = VA_amp / sqrt(2);
PB_rms40 = PB_amp / sqrt(2);
VA_plot = VA_rms40;
vLabel = 'Applied voltage, 40 kHz (RMS) [V]';

if strcmpi(plot_value, 'rms')
    PB_plot = PB_rms40;
    pLabel = 'Sound pressure, 40 kHz (RMS) [Pa]';
else
    PB_plot = PB_amp;
    pLabel = 'Sound pressure, 40 kHz (amplitude) [Pa]';
end

p_ref = 20e-6;
SPL = 20*log10(PB_rms40 / p_ref);   % 音圧レベル [dB]（40 kHz 成分の実効値から）
PperV = PB_rms40 ./ VA_rms40;       % 40 kHz 成分どうしの比 [Pa/V]（実効値 / 実効値 = 振幅 / 振幅）
elapsed_h = hours(t - t(1));        % 経過時間 [h]（除外後の最初のファイルから）
elapsed_min = elapsed_h * 60;

fprintf('\n結果\n');
fprintf('  印加電圧 : 40 kHz 実効値 %.4g ～ %.4g V（Vpp %.4g ～ %.4g V）\n', ...
    min(VA_rms40), max(VA_rms40), min(VA_pp), max(VA_pp));
fprintf('  音圧     : 40 kHz 実効値 %.4g ～ %.4g Pa（振幅 %.4g ～ %.4g Pa）\n', ...
    min(PB_rms40), max(PB_rms40), min(PB_amp), max(PB_amp));
fprintf('  Pa/V     : %.4g ～ %.4g Pa/V（40 kHz 成分どうし）\n', min(PperV), max(PperV));
fprintf('  最初 → 最後: 音圧（実効値）%.4g → %.4g Pa（%+.1f %%）\n', ...
    PB_rms40(1), PB_rms40(end), (PB_amp(end)/PB_amp(1) - 1) * 100);
fprintf('参考：全成分の RMS  音圧 %.4g ～ %.4g Pa\n', min(PB_rms_all), max(PB_rms_all));

%% ===== 要約（安定区間 = 開始から skip_min 分以降）=====

steady = elapsed_min >= skip_min - 1e-9;
if ~any(steady)
    warning('開始から %g 分以降のデータがないので，全区間で平均します。', skip_min);
    steady = true(N, 1);
end

S = struct();
S.Folder            = string(data_folder);
S.StartTime         = t(1);
S.Duration_min      = elapsed_min(end);
S.nFiles            = numel(valid);
S.nExcluded         = nnz(~valid);
S.nSteady           = nnz(steady);
S.SkipMin           = skip_min;
S.Voltage_40k_rms_V = mean(VA_rms40(steady));
S.Voltage_pp_V      = mean(VA_pp(steady));
S.Pressure_40k_rms_Pa     = mean(PB_rms40(steady));
S.Pressure_40k_rms_std_Pa = std(PB_rms40(steady));
S.Pressure_40k_amp_Pa     = mean(PB_amp(steady));
S.SPL_40k_dB        = 20*log10(S.Pressure_40k_rms_Pa / p_ref);
S.PaPerV_40k        = mean(PperV(steady));
S.DriveFreq_kHz     = f_est / 1e3;
S.nClipA            = nnz(clipA);
S.nClipB            = nnz(clipB);

fprintf('\n要約（開始 %g 分以降，%d 点の平均）\n', skip_min, S.nSteady);
fprintf('  印加電圧 40 kHz 実効値: %.4g V（Vpp %.4g V）\n', S.Voltage_40k_rms_V, S.Voltage_pp_V);
fprintf('  音圧     40 kHz 実効値: %.4g Pa（標準偏差 %.3g Pa，%.1f dB）\n', ...
    S.Pressure_40k_rms_Pa, S.Pressure_40k_rms_std_Pa, S.SPL_40k_dB);

%% ===== 図 =====

if strcmpi(time_axis, 'datetime')
    x = t;
    xLabelText = 'Date and time';
    xSkip = t(1) + minutes(skip_min);
else
    % 測定時間が 1 時間以内なら分，それより長ければ時間で表示
    if max(elapsed_h) <= 1
        x = elapsed_min;
        xLabelText = 'Time [min]';
        xSkip = skip_min;
    else
        x = elapsed_h;
        xLabelText = 'Time [h]';
        xSkip = skip_min / 60;
    end
end

plotSeries(x, VA_plot, xLabelText, vLabel, ...
    fontName, fontSize, lineColor, showFigures, [], ...
    fullfile(result_folder, [script_name '_Voltage.png']));

plotSeries(x, PB_plot, xLabelText, pLabel, ...
    fontName, fontSize, lineColor, showFigures, xSkip, ...
    fullfile(result_folder, [script_name '_Pressure.png']));

plotSeries(x, PperV, xLabelText, 'Sound pressure / voltage, 40 kHz [Pa/V]', ...
    fontName, fontSize, lineColor, showFigures, [], ...
    fullfile(result_folder, [script_name '_PressurePerVoltage.png']));

%% ===== 表と .mat の保存 =====

T = table(t, elapsed_h, VA_rms40, VA_amp, VA_pp, PB_rms40, PB_amp, SPL, PperV, ...
    phase_deg, VA_rms_all, PB_rms_all, steady, clipA, clipB, names, ...
    'VariableNames', {'DateTime', 'Elapsed_h', ...
                      'Voltage_40k_rms_V', 'Voltage_40k_amp_V', 'Voltage_pp_V', ...
                      'Pressure_40k_rms_Pa', 'Pressure_40k_amp_Pa', 'SPL_40k_dB', ...
                      'Pressure_per_Voltage_40k_PaV', 'Phase_B_minus_A_deg', ...
                      'Voltage_rms_all_V', 'Pressure_rms_all_Pa', ...
                      'UsedInSummary', 'ClipA', 'ClipB', 'File'});
csvPath = fullfile(result_folder, [script_name '_summary.csv']);
writetable(T, csvPath);
fprintf('\n表を保存しました: %s\n', csvPath);

save(fullfile(result_folder, [script_name '_data.mat']), ...
    'T', 'S', 't', 'elapsed_h', 'VA_rms40', 'VA_pp', 'VA_amp', 'PB_amp', 'SPL', 'PperV', 'phase_deg', 'f_norm', ...
    'excluded', 'rangeA_V', 'rangeB_V', 'gainA', 'coeff_mV2Pa', 'skip_min');

end


%% ===== ローカル関数 =====

% opts から値を取り出す（なければ既定値）
function v = getOpt(opts, name, default)
    if isfield(opts, name)
        v = opts.(name);
    else
        v = default;
    end
end

% 時系列のグラフを描いて保存
%   showFig = false なら画面に出さずに保存して閉じる
%   xSkip が空でなければ，要約に使う区間の始まりに破線を引く
function plotSeries(x, y, xLabelText, yLabelText, fontName, fontSize, lineColor, showFig, xSkip, savePath)
    if showFig
        fig = figure('Color', 'w');
    else
        fig = figure('Color', 'w', 'Visible', 'off');
    end
    ax = axes(fig);
    plot(ax, x, y, 'o-', 'Color', lineColor, 'LineWidth', 1.5, ...
        'MarkerSize', 5, 'MarkerFaceColor', lineColor, 'MarkerEdgeColor', 'none');
    grid(ax, 'on');
    box(ax, 'on');
    set(ax, 'FontName', fontName, 'FontSize', fontSize, 'TickDir', 'out');
    xlabel(ax, xLabelText);
    ylabel(ax, yLabelText);
    ymax = max(y(isfinite(y)));
    if ~isempty(ymax) && ymax > 0
        ylim(ax, [0, ymax * 1.1]);
    end
    if ~isempty(xSkip)
        xline(ax, xSkip, '--', 'Color', [0.5 0.5 0.5], 'LineWidth', 1);
    end
    exportgraphics(ax, savePath, 'Resolution', 300);
    fprintf('図を保存しました: %s\n', savePath);
    if ~showFig
        close(fig);
    end
end

% 波形 x の中でいちばん強い周波数（DC を除く）を求める
% 戻り値は 1 サンプルあたりの周期数（サンプリング周波数を掛けると Hz）
function f = findPeakFreq(x)
    x = x(:) - mean(x);
    n = numel(x);
    w = 0.5 - 0.5*cos(2*pi*(0:n-1)'/(n-1));   % Hann 窓
    nfft = 2^nextpow2(8 * n);                  % ゼロ詰めで細かく
    X = abs(fft(x .* w, nfft));
    half = 2:floor(nfft/2);                    % DC を除く
    [~, i] = max(X(half));
    i = half(i);
    % 放物線補間でピーク位置を細かく
    if i > 2 && i < floor(nfft/2)
        y1 = log(X(i-1) + eps); y2 = log(X(i) + eps); y3 = log(X(i+1) + eps);
        d = 0.5 * (y1 - y3) / (y1 - 2*y2 + y3);
    else
        d = 0;
    end
    f = (i - 1 + d) / nfft;
end

% 周波数 f（1 サンプルあたりの周期数）の正弦波で最小二乗フィットし，振幅と位相を返す
%   x ≈ c + p*cos(2πfn) + q*sin(2πfn)
function [amp, ph] = sineFitAmp(x, f)
    x = x(:);
    n = (0:numel(x)-1)';
    A = [ones(size(n)), cos(2*pi*f*n), sin(2*pi*f*n)];
    coef = A \ x;
    amp = hypot(coef(2), coef(3));
    ph = atan2(-coef(3), coef(2));
end

% レンジ [V] を決める（手入力 → 設定ファイル → CSV の比）
function [rangeV, src] = getRange(manualV, folder, ch, firstCsv, colADC, colV, ADC_MAX)
    rangeV = manualV;
    src = '手入力';
    if ~isempty(rangeV)
        return;
    end

    sf = fullfile(folder, 'measurement_settings.txt');
    if exist(sf, 'file')
        tok = regexp(fileread(sf), ['Channel' ch ' range = \S+ \(([\d\.]+) V\)'], 'tokens', 'once');
        if ~isempty(tok)
            rangeV = str2double(tok{1});
            src = 'measurement_settings.txt';
            return;
        end
    end

    M0 = readmatrix(firstCsv);
    ok = M0(:,colADC) ~= 0 & isfinite(M0(:,colADC)) & isfinite(M0(:,colV));
    rangeV = round(median(M0(ok,colV) ./ M0(ok,colADC)) * ADC_MAX, 3);
    src = 'CSV から判定';
end
