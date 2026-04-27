namespace SimpleExcelExporterExample
{
  using SimpleExcelExporter;
  using SimpleExcelExporter.Definitions;

  internal static class WorkbookDfnExample
  {
    public static void Run(DirectoryInfo tempDi)
    {
      var workbook = new WorkbookDfn();
      var sheet = new WorksheetDfn("Players");
      workbook.Worksheets.Add(sheet);

      sheet.ColumnHeadings.Cells.Add(new CellDfn("Name"));
      sheet.ColumnHeadings.Cells.Add(new CellDfn("Date of birth"));

      var row = new RowDfn();
      row.Cells.Add(new CellDfn("Alexandre", cellDataType: CellDataType.String));
      row.Cells.Add(new CellDfn(new DateTime(1974, 2, 1), cellDataType: CellDataType.Date));
      sheet.Rows.Add(row);

      using var stream = new FileStream(Path.Combine(tempDi.FullName, "PlayersExplicit.xlsx"), FileMode.Create, FileAccess.Write);
      new SpreadsheetWriter(stream, workbook).Write();
    }
  }
}
