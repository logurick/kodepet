# KodePet Codex作業ルール

## プロジェクト概要

KodePet は Windows 11 向け AI デスクトップペットです。アクティブウィンドウ、アイドル時間、作業継続時間をローカルで観察し、必要な場合だけ短い助言を表示します。

Repository URL: https://github.com/logurick/kodepet.git

## アーキテクチャ

- `KodePet.Desktop`: WPF UI、タスクトレイ、吹き出し、ペット表示
- `KodePet.Application`: ルールエンジン、分類、頻度制御、状態管理
- `KodePet.Domain`: 設定、ドメインモデル
- `KodePet.Infrastructure`: Win32 API、設定保存、履歴保存
- `KodePet.AI`: Ollama 連携

## ビルド方法

```powershell
dotnet build KodePet.sln
```

## テスト方法

```powershell
dotnet run --project tests/KodePet.Tests/KodePet.Tests.csproj
```

## コーディング規約

- ユーザー向け文書、作業報告、アプリ内表示文言は日本語を基本にする。
- クラス名、メソッド名、変数名、namespace は英語を使用する。
- Windows 依存コードは `KodePet.Infrastructure` または `KodePet.Desktop` に閉じ込める。
- UI と Core ロジックを密結合させない。

## Git運用ルール

- Never discard user changes without explicit approval.
- Never use git push --force.
- Never commit secrets.
- Check git status before and after implementation.
- Keep commits focused and understandable.
- コミットメッセージは `feat:` などの prefix は英語可、説明は日本語にする。

## セキュリティルール

- キーロガー、全キーストローク保存、クリップボード常時収集は禁止。
- スクリーンショット常時保存は禁止。
- APIキー、パスワード、トークンをコミットしない。
- アプリからシェルコマンドを勝手に実行しない。MVPでは提案まで。
- 機密コンテキストではタイトルを保存せず、AIへ送らない。

## UTF-8ルール

Always avoid mojibake when handling Japanese or other non-ASCII text.

- Prefer UTF-8 end to end.
- Do not embed Japanese text unsafely in PowerShell commands.
- Explicitly specify UTF-8 when writing files where supported.
- Verify Japanese text after automated file generation.

## AI連携方針

- Ollama を毎秒呼ばない。
- まずルールベース判定を行う。
- Ollama 停止中でもアプリ全体を継続動作させる。
- 自由文ではなく `AdviceDecision` 形式の構造化レスポンスを前提にする。
- Codex 連携は将来 Provider として追加し、ユーザー承認なしに起動しない。

## テスト要件

- Duration Tracker
- Idle State 判定
- Context Classification
- Rule Engine
- Cooldown 判定
- Sensitive Context 判定
- 設定読み込み
