# 開発方法

## 必要環境

- Windows 11
- .NET 8 SDK

## ビルド

```powershell
dotnet build KodePet.sln
```

## テスト

```powershell
dotnet run --project tests/KodePet.Tests/KodePet.Tests.csproj
```

## 実行

```powershell
dotnet run --project src/KodePet.Desktop/KodePet.Desktop.csproj
```

## コミットメッセージ例

```text
feat: KodePetデスクトップアプリの初期構成を追加
feat: アクティブウィンドウとアイドル監視機能を追加
feat: ルールベース助言エンジンを追加
feat: Ollamaクライアント連携を追加
feat: プライバシーフィルターとローカル履歴機能を追加
docs: アーキテクチャと開発ドキュメントを追加
```
