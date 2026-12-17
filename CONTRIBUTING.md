# 貢献のしかた

**日本語で書いてください。** Issue・PR のタイトルと本文、コミットメッセージ、
コードのコメント、レビューのコメント。すべて日本語です
（[`.github/copilot-instructions.md`](.github/copilot-instructions.md)）。

## CLA へ署名する

**貢献は、マージする前に [CLA.md](CLA.md) への署名が要ります。**
デュアルライセンスを保ち、商用提供も含めて再許諾できる状態を保つためです。

### 手順

1. [CLA.md](CLA.md) を読む
2. 「CLA への署名」の Issue を作り、同意する（Issue テンプレートあり）
3. 管理者が同意と許諾権限を確認し、[.github/cla/signed.yml](.github/cla/signed.yml) へ追記する
4. PR の必須チェック `cla` で確認する

**会社の業務として貢献する場合は、法人用の署名も要ります。** 勤務先の承認を先に取ってください。

### 法人として署名する場合

会社の業務として貢献する場合は、法人用の署名も要ります。**Issue に加えて、署名者の権限を確認できるメール**を、法人のメールアドレスから
`group.development+cla@vehiclevision.jp` へ送ってください。書いていただくことは次のとおりです。

- 法人名
- 署名者の氏名と役職（法人を代表して CLA に署名する権限があること）
- 貢献者として届け出る GitHub のログイン名の一覧
- 署名の Issue の番号
- 法人用の CLA（[CLA.md](CLA.md) の 2）に同意すること

メールの内容は GitHub には載せません（社内で保管します）。確認でき次第、署名の一覧へ追記します。

### 署名済みかどうかの確認

署名一覧は管理者が変更します。貢献者自身の PR で追記しても、その PR の判定には使いません。
一覧の変更を対象 base ブランチへマージした後、PR を更新してチェックを再実行してください。
未署名ならチェックが失敗し、案内コメントが付きます。

Dependabot・GitHub Actions・`my-repo-automation-bot[bot]` の自動更新 PR は対象外です。
判定の実装は `.github/workflows/cla-check.yml` にあります。

## 作業の進め方

| 段階 | すること |
|---|---|
| 1 | **Issue を作る** — 背景・対応内容・制約を書く |
| 2 | **作業ブランチを切る** — 分岐元は `develop`。`master` ではない |
| 3 | **実装してコミット** — 変更意図が追える粒度に分ける |
| 4 | **PR を出す** — base は `develop`。本文へ `Closes #N` |

- PR は `--draft` で作り、タイトルへ `WIP:` を付ける
  （`[WIP]` ではない）
- **Draft 解除＝「レビュー可能」、`WIP:` 除去＝「マージ可能」**
- **`WIP:` が付いたままではマージできません**（チェックで止まります）

詳細は [`_documents/ブランチ運用方針.md`](_documents/ブランチ運用方針.md)。

## 開発環境

[`_documents/開発環境.md`](_documents/開発環境.md) を見てください。
**ホストに .NET SDK も node も DB クライアントも入れずに動かせます。**

```bash
docker compose --profile sqlserver up -d --wait
./scripts/smoke.sh
```

## 守っていただきたいこと

- **Pleasanter 本体（AGPL v3）のコードを取り込まないこと。**
  コピー・流用・リンク・プロジェクト参照のいずれも禁止。
  `_reference/` は事実確認のための参照専用
- **依存は寛容ライセンス（MIT / BSD 系 / Apache-2.0）に限ること。**
  追加時にライセンスを**一次情報で確認**し、[`NOTICE`](NOTICE) へ追記する
  （**フォントに限り SIL OFL 1.1 も可**。[`.github/copilot-instructions.md`](.github/copilot-instructions.md) の規約 7）
- **Pleasanter の DB 資格情報・IdP の署名鍵をブラウザへ渡さないこと**
- **コミットメッセージに `[skip ci]` を含めないこと**

理由は [`.github/copilot-instructions.md`](.github/copilot-instructions.md) にあります。
