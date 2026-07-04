# KodePet

## 概要

KodePet は Windows 11 向けの AI デスクトップペットです。デスクトップ上に小さなキャラクターを常駐させ、アクティブウィンドウ、利用アプリケーション、作業継続時間、アイドル時間をローカルで観察し、必要な場合だけ短い助言を表示します。

Repository: https://github.com/logurick/kodepet

## 主な機能

- 透明・枠なしの WPF デスクトップペット
- ドラッグ移動と位置保存
- タスクトレイ常駐、表示切替、終了
- Always On Top とクリック透過の切替
- Win32 API によるアクティブウィンドウ取得
- 最終入力からのアイドル時間取得
- 作業継続時間、同一アプリ、同一ウィンドウ、切替回数の追跡
- ルールベース助言と発言クールダウン
- Ollama HTTP API の接続確認と構造化助言
- 機密コンテキストのタイトル除外

## 対応環境

- Windows 11
- x64
- .NET 8 SDK

## セットアップ

```powershell
git clone https://github.com/logurick/kodepet.git
cd kodepet
dotnet restore
```

## ビルド方法

```powershell
dotnet build KodePet.sln
```

## 実行方法

```powershell
dotnet run --project src/KodePet.Desktop/KodePet.Desktop.csproj
```

設定ファイルは `%LOCALAPPDATA%\KodePet\settings.json` に作成されます。

## Ollama設定

Ollama を使う場合は、Ollama を起動したうえで `%LOCALAPPDATA%\KodePet\settings.json` の `ollama.model` に利用するモデル名を設定してください。

```json
{
  "ollama": {
    "enabled": true,
    "baseUrl": "http://localhost:11434",
    "model": "llama3.1",
    "timeoutSeconds": 30
  }
}
```

モデル名が空、または Ollama が停止中でも、アプリ本体はルールベース助言で動作を継続します。

## ディレクトリ構成

```text
src/KodePet.Desktop        WPFデスクトップペットUI
src/KodePet.Application    ルール、分類、頻度制御
src/KodePet.Domain         ドメインモデルと設定
src/KodePet.Infrastructure Win32監視、設定保存、履歴保存
src/KodePet.AI             Ollama連携
tests/KodePet.Tests        依存を抑えた最小テスト
docs/                      設計、セキュリティ、引継ぎ文書
```

## プライバシーとセキュリティ

KodePet はキーロガーではありません。キー入力内容、クリップボード、ブラウザ Cookie、認証トークン、スクリーンショット常時保存は行いません。機密アプリや機密らしいタイトルを検出した場合、ウィンドウタイトルを保存せず AI にも送りません。

## テスト方法

```powershell
dotnet run --project tests/KodePet.Tests/KodePet.Tests.csproj
```

## ロードマップ

- v0.1: WPF ペット、Win32 監視、ルール助言、Ollama 接続
- v0.2: UI Automation と許可制スクリーンショット
- v0.3: Codex Provider 連携
- 将来: Zabbix、Graylog、Grafana、Mattermost 連携

## 既知の制限事項

- 正式キャラクター画像は未導入です。現在は WPF 図形のプレースホルダーを表示します。
- 履歴は MVP では JSON Lines 保存です。SQLite 永続化は次フェーズで差し替え予定です。
- WebView2 + Vue UI は未実装です。
