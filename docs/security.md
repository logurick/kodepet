# プライバシーとセキュリティ

## MVPで行わないこと

- キーロガー
- キー入力内容の保存
- クリップボード常時収集
- スクリーンショット常時保存
- パスワード、Cookie、トークンの取得
- ユーザー承認なしのコマンド実行
- 外部クラウドへの画面送信

## 機密コンテキスト

denylist に含まれるプロセス、またはタイトルに `password`、`パスワード`、`認証`、`credential`、`secret`、`token` などが含まれる場合は機密扱いにします。

機密扱いの場合:

- Window Title を保存しない
- Ollama へ送らない
- 履歴には `sensitive_context` として扱う

## ローカル保存

設定は `%LOCALAPPDATA%\KodePet\settings.json` に保存します。履歴は MVP では `%LOCALAPPDATA%\KodePet\history.jsonl` に保存します。
