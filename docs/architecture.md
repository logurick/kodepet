# アーキテクチャ

KodePet は WPF UI と監視・助言ロジックを分離した構成です。

```text
KodePet.Desktop
  -> KodePet.Application
  -> KodePet.Domain
  -> KodePet.Infrastructure
  -> KodePet.AI
```

## Desktop

透明ウィンドウ、タスクトレイ、吹き出し、ユーザー操作を担当します。将来 WebView2 + Vue UI に置き換えやすいよう、判断ロジックは Application 層へ寄せます。

## Application

アクティビティ分類、ルールエンジン、発言頻度制御、ペット状態管理を担当します。

## Infrastructure

Win32 API、設定ファイル、履歴保存など OS とストレージに依存する処理を担当します。

## AI

Ollama HTTP API との接続確認と助言問い合わせを担当します。将来 Codex Provider を追加できるよう、Desktop からは独立した層にしています。
