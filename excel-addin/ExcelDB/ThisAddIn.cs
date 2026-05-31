using System;
using Excel = Microsoft.Office.Interop.Excel;

namespace ExcelDB
{
    public partial class ThisAddIn
    {
        private void ThisAddIn_Startup(object sender, EventArgs e)
        {
            this.Application.WorkbookOpen += Application_WorkbookOpen;
            WriteHello();
        }

        private void Application_WorkbookOpen(Excel.Workbook Wb)
        {
            WriteHello();
        }

        private void Application_WorkbookNewSheet(object Sh)
        {
            WriteHello();
        }

        private void WriteHello()
        {
            Excel.Worksheet sheet = this.Application.ActiveSheet as Excel.Worksheet;

            if (sheet == null)
                return;

            sheet.Range["A1"].Value2 = "Hello ExcelDB";
        }

        private void ThisAddIn_Shutdown(object sender, EventArgs e)
        {
        }

        #region VSTO generated code

        private void InternalStartup()
        {
            this.Startup += new EventHandler(ThisAddIn_Startup);
            this.Shutdown += new EventHandler(ThisAddIn_Shutdown);
        }

        #endregion
    }
}