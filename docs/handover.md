# KodePet 引継ぎコンテキスト

## 現在の状況

このリポジトリは空の `logurick/kodepet` から初期 MVP 実装を開始した状態です。別 PC では GitHub から clone して、.NET 8 SDK があればビルドと実行ができます。

## このPCでの検証状況

- `dotnet build KodePet.sln --no-restore /m:1` は成功済みです。
- この PC には .NET 8 ランタイムが入っていないため、`dotnet run --project tests/KodePet.Tests/KodePet.Tests.csproj --no-build` は起動前に停止しました。
- 参考確認として `DOTNET_ROLL_FORWARD=Major` を指定し .NET 10 ランタイムへロールフォワードした場合、`KodePet.Tests` は全件 PASS しました。
- 引継ぎ先では .NET 8 SDK を入れた状態で、下記のテストコマンドを再実行してください。

## 引継ぎ先で最初に実行するコマンド

```powershell
git clone https://github.com/logurick/kodepet.git
cd kodepet
git status
dotnet restore
dotnet build KodePet.sln
dotnet run --project tests/KodePet.Tests/KodePet.Tests.csproj
dotnet run --project src/KodePet.Desktop/KodePet.Desktop.csproj
```

## 実装済み

- WPF の透明・枠なしペットウィンドウ
- ドラッグ移動、位置保存、タスクトレイ、表示切替、終了
- Always On Top とクリック透過の切替
- Win32 API によるアクティブウィンドウ取得
- `GetLastInputInfo` によるアイドル時間取得
- 作業継続時間とウィンドウ切替回数の追跡
- ルールベース分類、助言、クールダウン
- Ollama 接続確認と JSON 形式助言の受け取り
- 機密タイトルと denylist によるプライバシーフィルター
- README、AGENTS、設計・セキュリティ・ロードマップ文書

## 重要な設計判断

- MVP では WebView2 + Vue は後回しにし、WPF 単体で実機能を優先しています。
- 正式キャラクター画像は未導入のため、WPF 図形でプレースホルダーを表示しています。
- 履歴は依存追加を避けるため JSON Lines です。要件上の SQLite 化は次の良い区切りで実装してください。
- Ollama の `model` は空がデフォルトです。空の場合は AI 呼び出しをスキップしてルールベース助言のみ行います。

## 次に推奨する作業

1. 正式な xUnit などのテスト基盤へ移行する。
2. 履歴保存を SQLite に差し替える。
3. 設定画面を専用 Window として実装する。
4. `assets/pet/*.png` を読み込む Avatar Provider を追加する。
5. GitHub Actions で Windows ビルドとテストを実行する。
6. WebView2 + Vue 3 UI の導入方針を決める。

## 注意事項

- `git push --force` は使わないでください。
- 日本語テキストは UTF-8 を維持してください。
- 機密情報や個人情報を履歴、ログ、AI 入力に含めないでください。
- 現在の認証では GitHub Actions workflow を push できなかったため、workflow 案は `docs/github-actions-build.yml.example` に退避しています。権限のある環境で `.github/workflows/build.yml` として配置してください。
