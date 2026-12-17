# UltraGridの集計計算をカスタマイズする

UltraGrid で、独自の計算ロジックによるカスタム集計を表示するサンプルです。
`ICustomSummaryCalculator` を実装したクラスを `SummaryType.Custom` の集計に渡すことで、全行の「Unit Price」列と「Quantity」列を掛けた値の合計を、集計フッターに表示しています。

詳しい解説は、KB 記事「[UltraGridの集計計算をカスタマイズする](https://kb.jp.infragistics.com/?p=8668)」を参照してください。

## ポイント

- [Form1.cs](UltraGrid_CustomSummaryCalculator/Form1.cs): `button1_Click` で `band.Summaries.Add` にカスタム集計を追加し、表示書式や見た目を設定しています。内部クラス `OrderTotalsSummary` が `ICustomSummaryCalculator` を実装し、`AggregateCustomSummary` で行ごとに単価と数量の積を加算しています。

## 実行方法

Visual Studio でソリューション `UltraGrid_CustomSummaryCalculator.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 で、Infragistics Windows Forms の 22.1 (`Infragistics4.*.v22.1`) を参照します。
このサンプルは、作成時点の版のまま保存しています。Infragistics 製品のライセンスと、該当バージョンのアセンブリが必要です。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
