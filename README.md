# ateliers-ai-mcp-stdio

> 作成日: 2026-12-20 JST  
> 更新日: 2026-12-20 JST  
> 作成者: Codex

Claude、GitHub Copilot、Cursor向けのAteliers MCPサーバー実装です。各サーバーは標準入出力（stdio）でMCPクライアントと通信します。このRepositoryはNuGetパッケージを公開しません。

## 構成

- src/Ateliers.Ai.Mcp.Stdio: 共通のAteliers MCP情報
- src/Ateliers.Ai.Mcp.Stdio.Claude: Claude向けstdio server
- src/Ateliers.Ai.Mcp.Stdio.Copilot: GitHub Copilot向けstdio server
- src/Ateliers.Ai.Mcp.Stdio.Cursor: Cursor向けstdio server
- 各 .UnitTests project: 対応する単体テスト

## RestoreとBuild

.NET 10 SDKが必要です。Ateliersの依存パッケージは公開Cloudflare R2 feedから取得します。RepositoryのNuGet.ConfigはFEED_PUBLIC_BASE_URI環境変数を使います。

```powershell
$env:FEED_PUBLIC_BASE_URI = 'https://<public-feed-base-uri>/'
dotnet restore ateliers-ai-mcp-stdio.slnx --configfile NuGet.Config
dotnet build ateliers-ai-mcp-stdio.slnx --configuration Release --no-restore
```

他のNuGet依存はNuGet.orgから取得します。Ateliers.* package IDはR2 feedへsource mappingされています。

## MCPクライアント設定

クライアント設定はユーザー環境ごとに異なるためRepositoryには含めません。ビルドまたはpublish後に生成された実行ファイルのパスを、利用するMCPクライアントのstdio server設定へ登録してください。