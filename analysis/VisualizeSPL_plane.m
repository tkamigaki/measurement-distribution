%% =========================================================
%  VisualizeSPL_plane
%
%  XY / XZ / YZ 平面スキャンの RMS 音圧分布と断面図を描く
%
%  使い方：
%    実行するとフォルダを選ぶ画面が出るので，測定フォルダ
%    （scan_xy_... / scan_xz_... / scan_yz_...）を選ぶ
%    ・スキャン面はファイル名の先頭（xy_ / xz_ / yz_）から自動判定
%    ・座標の範囲と刻みもファイル名から自動で読む（幅や刻みの入力は不要）
%    ・結果は 測定フォルダ/result/ に保存
%% =========================================================

clear;
close all;

%% ===== 設定 =====

% マイクアンプ感度の逆数 [Pa/mV]（例: 3.16 mV/Pa → 1/3.16）※アンプ設定と要確認
coeff_mV2Pa = 1/3.16;

% PicoScope
ADC_MAX = 32764;
rangeA_V_manual = [];   % 空ならレンジを自動判定。値を入れるとそれを使う（例: 0.1）

% 図の向き：ステージ座標に掛ける符号（-1 で反転）
% XY の図と同じく，x はステージの +x が左になるよう反転している
axis_sign = struct('x', -1, 'y', 1, 'z', 1);

% 見た目
cmap_name = 'inferno';   % 'inferno'（黒→紫→赤→黄）/ 'parula' / 'turbo' / 'hot' / 'jet'
show_max  = false;       % 最大点に + 印を付ける

% 断面図の位置
%   'ask'   → 分布図が出たあと，入力画面で座標を入れる（最初は最大点の座標が入っている）
%   'click' → 分布図の上をクリックして選ぶ（Enter で最大点）
%   []      → 最大音圧の点を通る断面
%   [0 0]   → 図の座標で [横軸 縦軸] を指定（例: XZ なら [x z]）
%   測定点からずれた位置は，いちばん近い測定点を使う
section_at = 'ask';

fontName  = 'Times New Roman';
fontSize  = 20;

%% ===== データフォルダ =====

data_folder = uigetdir(pwd, '測定フォルダ（scan_xy_... など）を選んでください');
if isequal(data_folder, 0)
    error('フォルダが選ばれませんでした。');
end
fprintf('データフォルダ: %s\n', data_folder);

% 結果の保存先：測定フォルダ/result/
result_folder = fullfile(data_folder, 'result');
if ~exist(result_folder, 'dir')
    mkdir(result_folder);
end
fprintf('保存先      : %s\n', result_folder);

[~, script_name] = fileparts(mfilename('fullpath'));
if isempty(script_name)
    script_name = 'VisualizeSPL_plane';
end

%% ===== ファイル名からスキャン面と座標を読む =====
% 例: xz_x_-1200um_z_300um.csv

files = dir(fullfile(data_folder, '*.csv'));
pat = '^(xy|xz|yz)_([xyz])_(-?\d+)um_([xyz])_(-?\d+)um\.csv$';

plane   = '';
a1_list = [];
a2_list = [];
names   = {};

for k = 1:numel(files)
    tok = regexp(files(k).name, pat, 'tokens', 'once');
    if isempty(tok)
        continue;
    end
    if isempty(plane)
        plane = tok{1};
    elseif ~strcmp(plane, tok{1})
        error('複数の面のファイルが混ざっています（%s と %s）。', plane, tok{1});
    end
    a1_list(end+1) = str2double(tok{3}); %#ok<SAGROW>
    a2_list(end+1) = str2double(tok{5}); %#ok<SAGROW>
    names{end+1}   = files(k).name;      %#ok<SAGROW>
end

if isempty(plane)
    error('xy_ / xz_ / yz_ で始まる CSV が見つかりません。');
end

ax1 = plane(1);   % 横軸
ax2 = plane(2);   % 縦軸

% 測定格子（um）：欠けた列や行があっても等間隔の格子に戻す
u1 = unique(a1_list);
u2 = unique(a2_list);
step1 = gridStep(u1);
step2 = gridStep(u2);
g1 = min(u1):step1:max(u1);
g2 = min(u2):step2:max(u2);

fprintf('スキャン面 : %s（横軸 %s, 縦軸 %s）\n', upper(plane), ax1, ax2);
fprintf('%s : %.2f ～ %.2f mm, 刻み %.3f mm, %d 点\n', ax1, min(g1)/1000, max(g1)/1000, step1/1000, numel(g1));
fprintf('%s : %.2f ～ %.2f mm, 刻み %.3f mm, %d 点\n', ax2, min(g2)/1000, max(g2)/1000, step2/1000, numel(g2));
fprintf('ファイル数 : %d / %d\n', numel(names), numel(g1)*numel(g2));

%% ===== Pico のレンジ =====
% 優先順：手入力 → measurement_settings.txt → CSV の 1列目(ADC) と 3列目(V) の比

rangeA_V = rangeA_V_manual;
range_src = '手入力';

if isempty(rangeA_V)
    sf = fullfile(data_folder, 'measurement_settings.txt');
    if exist(sf, 'file')
        tok = regexp(fileread(sf), 'ChannelA range = \S+ \(([\d\.]+) V\)', 'tokens', 'once');
        if ~isempty(tok)
            rangeA_V = str2double(tok{1});
            range_src = 'measurement_settings.txt';
        end
    end
end

if isempty(rangeA_V)
    M0 = readmatrix(fullfile(data_folder, names{1}));
    ok = M0(:,1) ~= 0 & isfinite(M0(:,1)) & isfinite(M0(:,3));
    rangeA_V = round(median(M0(ok,3) ./ M0(ok,1)) * ADC_MAX, 3);
    range_src = 'CSV から判定';
end

fprintf('Ch A レンジ : ±%g V（%s）\n', rangeA_V, range_src);

%% ===== 読み込み =====
% 行 = 縦軸, 列 = 横軸。ファイルのない点は NaN

P = nan(numel(g2), numel(g1));

for k = 1:numel(names)
    [~, i1] = min(abs(g1 - a1_list(k)));
    [~, i2] = min(abs(g2 - a2_list(k)));

    M = readmatrix(fullfile(data_folder, names{k}));

    % 1列目（Ch A の ADC 値）→ 電圧 [V]、DC 成分を除去
    v = M(:,1) / ADC_MAX * rangeA_V;
    v = v(isfinite(v));
    v = v - mean(v);

    % V → mV → Pa
    P(i2, i1) = sqrt(mean(v.^2)) * 1000 * coeff_mV2Pa;

    if mod(k, 200) == 0 || k == numel(names)
        fprintf('読み込み %d / %d\n', k, numel(names));
    end
end

fprintf('読み込めた点 : %d / %d（欠けている点は空白で表示）\n', nnz(isfinite(P)), numel(P));

%% ===== 図の座標に変換 =====

s1 = axis_sign.(ax1);
s2 = axis_sign.(ax2);

[h_plot, o1] = sort(s1 * g1 / 1000);   % 横軸 [mm]
[v_plot, o2] = sort(s2 * g2 / 1000);   % 縦軸 [mm]
% 符号反転で生じる -0 を 0 にする（表示が -0.0 にならないように）
h_plot = h_plot + 0;
v_plot = v_plot + 0;
P_plot = P(o2, o1);

%% ===== 最大値 =====

[maxVal, idx] = max(P_plot(:), [], 'omitnan');
[iv, ih] = ind2sub(size(P_plot), idx);
h_max = h_plot(ih);
v_max = v_plot(iv);

p_ref = 20e-6;
fprintf('\nMax Prms = %.3f Pa（%.1f dB）\n', maxVal, 20*log10(maxVal/p_ref));
fprintf('  図の座標    : %s = %.2f mm, %s = %.2f mm\n', ax1, h_max, ax2, v_max);
fprintf('  ステージ座標: %s = %.2f mm, %s = %.2f mm\n', ax1, s1*h_max + 0, ax2, s2*v_max + 0);

lab = @(a) sprintf('\\it{%s}\\rm{ [mm]}', a);

%% ===== 分布図 =====

fig = figure('Color', 'w');
axm = axes(fig);

hI = imagesc(axm, h_plot, v_plot, P_plot);
set(hI, 'AlphaData', isfinite(P_plot));   % データのない点は空白
hold(axm, 'on');

set(axm, 'Color', [0.85 0.85 0.85], ...  % 空白は薄い灰色
    'YDir', 'normal', 'XDir', 'normal', ...
    'FontName', fontName, 'FontSize', fontSize, ...
    'TickDir', 'out', 'Layer', 'top');
axis(axm, 'image');   % 縦横の縮尺をそろえる
box(axm, 'on');

if show_max
    plot(axm, h_max, v_max, '+', 'Color', 'c', 'MarkerSize', 14, 'LineWidth', 2);
end

xlabel(axm, lab(ax1));
ylabel(axm, lab(ax2));

colormap(axm, getCmap(cmap_name, 256));
c = colorbar(axm);
c.Label.String = 'RMS sound pressure [Pa]';
c.Label.FontSize = 18;
if maxVal > 0
    clim(axm, [0 maxVal]);
end

fn = fullfile(result_folder, sprintf('%s_%smap.png', script_name, upper(plane)));
exportgraphics(axm, fn, 'Resolution', 300);
fprintf('\n図を保存しました: %s\n', fn);

%% ===== 断面図 =====

% 入力画面で座標を入れる場合
if ischar(section_at) && strcmpi(section_at, 'ask')
    figure(fig);
    drawnow;
    answer = inputdlg( ...
        {sprintf('断面の位置 %s [mm]（図の座標）', ax1), ...
         sprintf('断面の位置 %s [mm]（図の座標）', ax2)}, ...
        '断面の位置', [1 40], ...
        {num2str(h_max), num2str(v_max)});
    if isempty(answer)
        % キャンセル → 最大点
        section_at = [];
    else
        section_at = [str2double(answer{1}) str2double(answer{2})];
        if any(isnan(section_at))
            warning('数値として読めなかったため，最大点を使います。');
            section_at = [];
        end
    end
end

% クリックで選ぶ場合
if ischar(section_at) && strcmpi(section_at, 'click')
    figure(fig);
    % 図のフォントは日本語に対応していないことがあるので英語で表示
    title(axm, 'Click a point for cross-sections (Enter: max point)', ...
        'FontSize', 14, 'FontWeight', 'normal');
    fprintf('\n分布図で断面を取りたい点をクリックしてください（Enter で最大点）\n');
    [hc, vc] = ginput(1);
    title(axm, '');
    if isempty(hc)
        section_at = [];
    else
        section_at = [hc vc];
    end
end

if isempty(section_at)
    % 最大音圧の点を通る
    ih_sec = ih;
    iv_sec = iv;
    fprintf('\n断面の位置: 最大音圧の点\n');
else
    % 指定（クリック）した位置にいちばん近い測定点を通る
    [~, ih_sec] = min(abs(h_plot - section_at(1)));
    [~, iv_sec] = min(abs(v_plot - section_at(2)));
end
h_sec = h_plot(ih_sec);
v_sec = v_plot(iv_sec);
fprintf('断面の位置: %s = %g mm, %s = %g mm（音圧 %.2f Pa）\n', ...
    ax1, h_sec, ax2, v_sec, P_plot(iv_sec, ih_sec));

% 横軸方向の断面
plotSection(h_plot, P_plot(iv_sec, :), lab(ax1), ...
    sprintf('Cross-section at %s = %.1f mm', ax2, v_sec), fontName, ...
    fullfile(result_folder, sprintf('%s_%s_CrossSection_along_%s-axis.png', script_name, upper(plane), ax1)));

% 縦軸方向の断面
plotSection(v_plot, P_plot(:, ih_sec), lab(ax2), ...
    sprintf('Cross-section at %s = %.1f mm', ax1, h_sec), fontName, ...
    fullfile(result_folder, sprintf('%s_%s_CrossSection_along_%s-axis.png', script_name, upper(plane), ax2)));

%% ===== 処理結果の保存 =====

save(fullfile(result_folder, sprintf('%s_%s_data.mat', script_name, upper(plane))), ...
    'plane', 'ax1', 'ax2', 'g1', 'g2', 'P', 'h_plot', 'v_plot', 'P_plot', ...
    'maxVal', 'h_max', 'v_max', 'h_sec', 'v_sec', 'axis_sign', 'rangeA_V', 'coeff_mV2Pa');


%% ===== ローカル関数 =====

% 断面図を描いて保存（データのない点では線が途切れる）
function plotSection(pos, p, xLabelText, titleText, fontName, savePath)
    figure('Color', 'w');
    ax = gca;
    plot(ax, pos, p, 'o-', 'LineWidth', 1.8);
    grid(ax, 'on');
    box(ax, 'on');
    set(ax, 'FontName', fontName, 'FontSize', 16, 'XDir', 'normal');
    xlabel(ax, xLabelText);
    ylabel(ax, 'RMS sound pressure [Pa]');
    title(ax, titleText, 'FontWeight', 'normal');
    exportgraphics(ax, savePath, 'Resolution', 300);
    fprintf('図を保存しました: %s\n', savePath);
end

% 座標の刻み（um）：差の最大公約数
function step = gridStep(u)
    d = round(diff(u));
    d = d(d > 0);
    if isempty(d)
        step = 1;
        return;
    end
    step = d(1);
    for k = 2:numel(d)
        step = gcd(step, d(k));
    end
end

% カラーマップ（inferno は MATLAB にないので近似して作る）
function cmap = getCmap(name, n)
    if strcmpi(name, 'inferno')
        anchors = [
            0.0015 0.0005 0.0139
            0.0423 0.0281 0.1411
            0.1293 0.0473 0.2908
            0.2383 0.0366 0.3964
            0.3415 0.0623 0.4294
            0.4412 0.0993 0.4316
            0.5409 0.1347 0.4151
            0.6401 0.1714 0.3811
            0.7357 0.2159 0.3302
            0.8224 0.2752 0.2661
            0.8943 0.3534 0.1936
            0.9470 0.4492 0.1153
            0.9784 0.5579 0.0349
            0.9879 0.6753 0.0653
            0.9746 0.7977 0.2063
            0.9476 0.9174 0.4107
            0.9884 0.9984 0.6449];
        xa = linspace(0, 1, size(anchors, 1));
        cmap = interp1(xa, anchors, linspace(0, 1, n), 'pchip');
        cmap = min(max(cmap, 0), 1);
    else
        cmap = feval(name, n);
    end
end
