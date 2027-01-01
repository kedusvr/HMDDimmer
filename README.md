# HMDDimmer

Beat Saber（PC版）で、HMDの表示を暗くするmodです。HMD側の明るさを最低にしても眩しい場合に使います。

> 現在は実験段階です（0.1.1）。

## 機能

- ゲーム内で明るさを10〜100%に調整できます
- 再起動せずにオン・オフを切り替えられます
- メニュー画面とプレイ中の両方に適用されます
- 設定は保存されます

## 必要なもの

- Beat Saber 1.40.8（PC版）
- BSIPA 4.3.0以降
- BeatSaberMarkupLanguage（BSML）1.12.0以降

## インストール

1. [Releases](../../releases) から `HMDDimmer.dll` をダウンロードします。
2. Beat Saberを終了します。
3. `HMDDimmer.dll` を、Beat Saberのフォルダ内の `Plugins` フォルダに入れます。
4. Beat Saberを起動します。

## 使い方

ソロの曲選択画面で、左側パネルの **MODS** タブから **HMD Brightness** を開きます。

| 項目 | 内容 |
| --- | --- |
| Enabled | 機能のオン・オフ |
| HMD Brightness (%) | 明るさ。小さいほど暗くなります |

## 仕組み

メインカメラの描画の最後に頭を囲む立方体を描き、映像に明るさの値を掛け合わせています。

## 注意

- ゲーム標準のデスクトップミラーはHMDの映像をコピーしているため、一緒に暗くなります。
- Camera2などの別カメラの映像は、暗くならない想定です。

## ソースからビルドする場合

[.NET SDK](https://dotnet.microsoft.com/download) と、上記のmodを導入済みのBeat Saberが必要です。Beat Saberを終了し、プロジェクトのフォルダで次のコマンドを実行します。パスは自分の環境に合わせてください。

```
dotnet build -c Release -p:BeatSaberDir="C:\Program Files (x86)\Steam\steamapps\common\Beat Saber"
```

ビルドに成功すると、`HMDDimmer.dll` が `Plugins` フォルダにコピーされます。
