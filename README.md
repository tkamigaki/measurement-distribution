# measurement-distribution

XYZ ステージとPicoScope を使用して、以下の分布を測定し，MATLAB で分布図・断面図を作るためのプログラム。
音圧分布（マイクを使用した場合）
速度の振動分布（レーザドップラ計の場合）

- `measurement/`：測定プログラム（C# / Windows Forms）
- `analysis/`：解析プログラム（MATLAB）

```
measurement-distribution/
├─ measurement/
│   ├─ 3axis_laser_V1.sln        ← Visual Studio で開く
│   ├─ lib/                       ← ビルドに必要な DLL
│   │   ├─ PS4000Lib.dll          （PicoScope 4000 シリーズ）
│   │   └─ SHOT304GSLib.dll       （シグマ光機 SHOT-304GS ステージ）
│   └─ 3axis_laser_V1/            ← ソースコード
└─ analysis/
    └─ VisualizeSPL_plane.m       ← 分布図・断面図の作成
```

測定データ（`scan_*/`，`continuous_*/`，`onedata_*/`）と解析結果（`result/`）は Git の管理に入れない（`.gitignore` で除外）。

---

## 測定プログラム（measurement/）

### 必要なもの

- Windows + Visual Studio（.NET デスクトップ開発，.NET Framework 4.8）
- PicoSDK（PicoScope のドライバ。`ps4000.dll` が入る）
- ステージ（SHOT-304GS）の USB シリアルドライバ

### 初めて使う PC での準備

1. **COM ポート番号を合わせる**
   ステージの COM ポートは `Form1.cs` の `button_Connect_Click` で決め打ちになっている。
   変更が必要な場合は、デバイスマネージャーの「ポート (COM と LPT)」で番号を確認して、書き換えること。
   ```csharp
   cnt.Open("COM19");
   ```
2. `3axis_laser_V1.sln` を開き，**Release / Any CPU** でリビルドする。

### 画面の使い方

| ボタン・欄 | 内容 |
|---|---|
| Connect | ステージと PicoScope に接続（ランプが緑になる） |
| ステージ手動移動 | MoveOrigin（機械原点），Move（um 単位で移動），Set Logical Origin（現在位置を論理原点に），Move to Logical Origin |
| スキャン | スキャン面（XY / XZ / YZ），ScanStep・ScanWidth（um）を指定して Scan。中断ボタンで途中停止 |
| 連続測定（1点） | 測定間隔（分）を指定して開始。終了ボタンで停止 |
| OneData | その場で 1 回だけ取得 |

**ランプ**：灰＝未接続，緑＝待機中（測定可能），赤＝測定中。
トリガー待ちが 5 秒以上続くと，ランプ横に「トリガー待ち ○秒」と表示される。

- **ScanWidth は全体の幅**。論理原点を中心に −Width/2 〜 +Width/2 を Step 刻みで測定（例：Width 40000，Step 1000 → −20〜+20 mm を 41 点）。Width は Step の偶数倍にすること。
- スキャンしない軸は動かさない（スキャン開始時の位置のまま）。
- 測定中はスリープしないようにしている（手動スリープ・Windows Update の再起動は防げない）。

### PicoScope のレンジ

`Form1.cs` の先頭で変更。この値を変えると，PicoScope の設定と CSV の電圧換算の両方に反映される。

```csharp
readonly PS4000Lib.Range rangeA = PS4000Lib.Range.Range_100MV;   // Ch A（マイク）
readonly PS4000Lib.Range rangeB = PS4000Lib.Range.Range_1V;      // Ch B
```

レンジを大きく変えたときは，トリガー（`AddTriggerProperties(Channel.ChannelA, 20)`）がかかるかは確認すること。

### 出力

exe と同じフォルダ（通常 `bin/Release/`）に保存される。

| 種類 | フォルダ名 | ファイル名 |
|---|---|---|
| スキャン | `scan_xy_20261210_143005/`（面 + 開始日時） | `xy_x_-1200um_y_300um.csv` |
| 連続測定 | `continuous_20261210_150000/`（開始日時） | `20261210_150000.csv`（取得日時） |
| 1点取得 | `onedata_20261210/`（日ごと） | `20261210_150000.csv` |

各フォルダには `measurement_settings.txt`（レンジ，スキャン条件，測定間隔など）が保存される。

**CSV の列**：`chA[ADC], chB[ADC], chA[V], chB[V]`
（電圧 = ADC 値 / 32764 × レンジ。マイクは BNC 直結を想定しているので、プローブ倍率は掛けていない）

---

## 解析プログラム（analysis/）

### VisualizeSPL_plane.m

XY / XZ / YZ どのスキャンにも利用可能。

1. MATLAB で実行
2. フォルダ選択画面で測定フォルダ（`scan_xz_...` など）を選択
3. 分布図が表示されたあと，断面の位置を入力する画面が出る（最初は最大点の座標が入っている。そのまま OK で最大点。変更する場合は、数値を入力）。
4. 結果は **測定フォルダ内の `result/`** に保存される。

```
scan_xz_20261210_193933/
└─ result/
    ├─ VisualizeSPL_plane_XZmap.png
    ├─ VisualizeSPL_plane_XZ_CrossSection_along_x-axis.png
    ├─ VisualizeSPL_plane_XZ_CrossSection_along_z-axis.png
    └─ VisualizeSPL_plane_XZ_data.mat
```

- スキャン面・座標の範囲・刻みはファイル名から自動で読み込む。
- PicoScope のレンジは `measurement_settings.txt` から読見込む（ない場合は CSV の 1 列目と 3 列目の比から判定）。
- 音圧は CSV の 1 列目（ADC 値）から計算し，DC 成分を除いて RMS を求めている。
- ファイルがない点は空白（灰色）で表示する。