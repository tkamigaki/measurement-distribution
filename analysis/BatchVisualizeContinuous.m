function G = BatchVisualizeContinuous(root)
%% =========================================================
%  BatchVisualizeContinuous
%
%  フォルダの中にある continuous_... フォルダを全部探して，
%  VisualizeContinuous で 1 つずつ処理し，結果を 1 つの表にまとめる
%
%  想定しているフォルダ構成（例）：
%    18V/
%      T4010A1/No.1/continuous_20261215_165436/
%      T4010A1/No.2/continuous_.../
%      UT1007-Z583R/No.1/continuous_.../
%    → 「No.〇」の 1 つ上のフォルダ名を素子の種類（Type），〇を番号（No）として扱う
%
%  使い方：
%    BatchVisualizeContinuous         … フォルダを選ぶ画面が出るので，いちばん上のフォルダ（例：18V-driven）を選ぶ
%    BatchVisualizeContinuous(root)   … フォルダを直接指定
%    戻り値 G：種類ごとの集計表
%    各 continuous_.../result/ にはこれまでと同じ図と表が保存される
%    まとめた結果は 選んだフォルダ/batch_result/ に保存
%      summary_all.csv     … 1 回の測定（continuous_...）ごとに 1 行
%      summary_by_type.csv … 素子の種類ごとの平均・標準偏差など
%      Pressure_by_type.png … 種類ごとの音圧（1 点 = 1 個の素子，横線 = 平均，
%                             エラーバー = 平均 ± 標準偏差，上に n・平均 ± 標準偏差）
%
%  VisualizeContinuous.m と同じフォルダに置くこと
%  （VisualizeContinuous で CSV のない上のフォルダを選んだときも，これが呼ばれる）
%% =========================================================

%% ===== 設定 =====

% 要約に使う区間：開始からこの時間 [min] までは捨てる（ならし運転）
skip_min = 2;

% 見た目
fontName = 'Times New Roman';
fontSize = 18;

%% ===== フォルダ =====

if nargin < 1 || isempty(root)
    root = uigetdir(pwd, 'まとめて処理するフォルダ（例：18V-driven）を選んでください');
    if isequal(root, 0)
        error('フォルダが選ばれませんでした。');
    end
end
root = char(root);
if endsWith(root, filesep)
    root = root(1:end-1);
end

d = dir(fullfile(root, '**', 'continuous_*'));
d = d([d.isdir]);
if isempty(d)
    error('continuous_... フォルダが見つかりません: %s', root);
end
fprintf('continuous_... フォルダ: %d 個\n', numel(d));

out_folder = fullfile(root, 'batch_result');
if ~exist(out_folder, 'dir')
    mkdir(out_folder);
end

%% ===== 1 つずつ処理 =====

rows = {};
failed = {};
for k = 1:numel(d)
    folder = fullfile(d(k).folder, d(k).name);
    [typeName, noNum] = parseTypeNo(root, folder);
    fprintf('\n========== [%d/%d] %s  No.%g ==========\n', k, numel(d), typeName, noNum);
    try
        S = VisualizeContinuous(folder, struct('showFigures', false, 'skip_min', skip_min));
        S.Type = string(typeName);
        S.No = noNum;
        rows{end+1, 1} = S; %#ok<SAGROW>
    catch ME
        warning('処理できませんでした: %s\n  %s', folder, ME.message);
        failed{end+1, 1} = sprintf('%s : %s', folder, ME.message); %#ok<SAGROW>
    end
end

if isempty(rows)
    error('処理できたフォルダがありません。');
end

%% ===== 1 回の測定ごとの表 =====

T = struct2table([rows{:}]', 'AsArray', true);
T = movevars(T, {'Type', 'No'}, 'Before', 1);
T = sortrows(T, {'Type', 'No', 'StartTime'});

% 同じ素子（Type と No が同じ）を 2 回以上測っていたら知らせる
[~, ~, g] = unique(strcat(T.Type, "_", string(T.No)));
dup = accumarray(g, 1) > 1;
if any(dup(g))
    warning('同じ素子を 2 回以上測ったデータがあります（summary_all.csv の Type と No を確認）。種類ごとの集計にはすべて含めています。');
end

writetable(T, fullfile(out_folder, 'summary_all.csv'));
fprintf('\n表を保存しました: %s\n', fullfile(out_folder, 'summary_all.csv'));

%% ===== 種類ごとの集計 =====

types = unique(T.Type, 'stable');
nT = numel(types);
Type = types;
n = zeros(nT, 1);
P_mean = zeros(nT, 1);  P_std = zeros(nT, 1);
P_min = zeros(nT, 1);   P_max = zeros(nT, 1);
SPL_mean = zeros(nT, 1);
V_mean = zeros(nT, 1);
PaPerV_mean = zeros(nT, 1);
for i = 1:nT
    m = T.Type == types(i);
    p = T.Pressure_40k_rms_Pa(m);
    n(i) = numel(p);
    P_mean(i) = mean(p);
    P_std(i) = std(p);
    P_min(i) = min(p);
    P_max(i) = max(p);
    SPL_mean(i) = 20*log10(P_mean(i) / 20e-6);
    V_mean(i) = mean(T.Voltage_40k_rms_V(m));
    PaPerV_mean(i) = mean(T.PaPerV_40k(m));
end
G = table(Type, n, P_mean, P_std, P_min, P_max, SPL_mean, V_mean, PaPerV_mean, ...
    'VariableNames', {'Type', 'n', 'Pressure_40k_rms_mean_Pa', 'Pressure_40k_rms_std_Pa', ...
                      'Pressure_40k_rms_min_Pa', 'Pressure_40k_rms_max_Pa', ...
                      'SPL_of_mean_dB', 'Voltage_40k_rms_mean_V', 'PaPerV_40k_mean'});
writetable(G, fullfile(out_folder, 'summary_by_type.csv'));
fprintf('表を保存しました: %s\n', fullfile(out_folder, 'summary_by_type.csv'));

fprintf('\n===== 種類ごと（開始 %g 分以降の平均）=====\n', skip_min);
for i = 1:nT
    fprintf('  %-15s n=%2d  音圧 %.2f ± %.2f Pa（%.2f ～ %.2f Pa，%.1f dB）  印加電圧 %.3g Vrms\n', ...
        G.Type(i), G.n(i), G.Pressure_40k_rms_mean_Pa(i), G.Pressure_40k_rms_std_Pa(i), ...
        G.Pressure_40k_rms_min_Pa(i), G.Pressure_40k_rms_max_Pa(i), G.SPL_of_mean_dB(i), G.Voltage_40k_rms_mean_V(i));
end

%% ===== 図：種類ごとの音圧 =====

% 1 点 = 1 個の素子（開始 skip_min 分以降の平均）
% 横線 = 平均（右に値），エラーバー = 平均 ± 標準偏差，上の数字 = n・平均・標準偏差
fig = figure('Color', 'w');
ax = axes(fig);
hold(ax, 'on');
cols = lines(nT);
rng(0);   % 点の左右のずらし方を毎回同じにする
yTop = 0;
for i = 1:nT
    m = T.Type == types(i);
    p = T.Pressure_40k_rms_Pa(m);
    pm = mean(p);
    ps = 0;
    if numel(p) > 1
        ps = std(p);
    end

    % 各素子の値（左右に少しずらす）
    jitter = (rand(numel(p), 1) - 0.5) * 0.24;
    scatter(ax, i + jitter, p, 40, cols(i, :), 'filled', 'MarkerFaceAlpha', 0.6);

    % 平均（横線）と 平均 ± 標準偏差（エラーバー）
    plot(ax, i + [-0.25 0.25], [1 1] * pm, '-', 'Color', cols(i, :), 'LineWidth', 2.5);
    errorbar(ax, i, pm, ps, 'Color', 'k', 'LineWidth', 1.5, 'CapSize', 14);

    % 平均の横線の右に平均値を書く
    text(ax, i + 0.27, pm, sprintf('%.1f Pa', pm), ...
        'HorizontalAlignment', 'left', 'VerticalAlignment', 'middle', ...
        'Color', cols(i, :), 'FontName', fontName, 'FontSize', fontSize - 4, 'FontWeight', 'bold');

    % 上に n・平均・標準偏差 を書く
    yText = max([p; pm + ps]);
    text(ax, i, yText, sprintf('n = %d\nMean = %.1f Pa\nSD = %.1f Pa', numel(p), pm, ps), ...
        'HorizontalAlignment', 'center', 'VerticalAlignment', 'bottom', ...
        'FontName', fontName, 'FontSize', fontSize - 4, 'Margin', 6);
    yTop = max(yTop, yText);
end
hold(ax, 'off');
grid(ax, 'on');
box(ax, 'on');
set(ax, 'FontName', fontName, 'FontSize', fontSize, 'TickDir', 'out', ...
    'XTick', 1:nT, 'XTickLabel', cellstr(types), 'TickLabelInterpreter', 'none');
xlim(ax, [0.5, nT + 0.5]);
ylim(ax, [0, yTop * 1.4]);   % 上の数字が入るように余白をとる
ylabel(ax, 'Sound pressure, 40 kHz (RMS) [Pa]');
exportgraphics(ax, fullfile(out_folder, 'Pressure_by_type.png'), 'Resolution', 300);
fprintf('図を保存しました: %s\n', fullfile(out_folder, 'Pressure_by_type.png'));

%% ===== 処理できなかったフォルダ =====

if ~isempty(failed)
    fprintf('\n処理できなかったフォルダ: %d 個\n', numel(failed));
    fprintf('  %s\n', failed{:});
    fid = fopen(fullfile(out_folder, 'failed.txt'), 'w');
    fprintf(fid, '%s\n', failed{:});
    fclose(fid);
end

end


%% ===== ローカル関数 =====

% フォルダのパスから素子の種類と番号を取り出す
%   .../<Type>/No.<n>/continuous_... → Type, n
function [typeName, noNum] = parseTypeNo(root, folder)
    rel = strrep(folder, [root filesep], '');
    parts = strsplit(rel, filesep);
    idx = find(startsWith(parts, 'No.'), 1, 'last');
    if isempty(idx)
        typeName = '(unknown)';
        noNum = NaN;
        return;
    end
    noNum = str2double(extractAfter(parts{idx}, 'No.'));
    if idx > 1
        typeName = parts{idx - 1};
    else
        [~, typeName] = fileparts(root);
    end
end
