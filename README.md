# SimpleExcelExporterExample

Console app demonstrating both ways to use [SimpleExcelExporter](https://www.nuget.org/packages/SimpleExcelExporter/):

1. **Annotated POCOs** — `Program.cs` builds a `Team` of `Player`s and writes `Team.xlsx`. Cell types and column headers come from attributes on the model.
2. **`WorkbookDfn` — explicit, attribute-free** — `WorkbookDfnExample.cs` builds the workbook by hand and writes `PlayersExplicit.xlsx`. Useful when annotating the domain model is not an option.

Run with `dotnet run`. Both files land in a timestamped `ExampleOutput-*` directory next to the binary.

Targets .NET 10 against `SimpleExcelExporter` 2.0.0.
