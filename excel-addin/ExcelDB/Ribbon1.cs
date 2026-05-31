using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace ExcelDB
{
    public partial class Ribbon1
    {
        private void Ribbon1_Load(object sender, RibbonUIEventArgs e)
        {

        }

        private void btnHello_Click(object sender, RibbonControlEventArgs e)
        {
            Excel.Worksheet sheet =
            Globals.ThisAddIn.Application.ActiveSheet as Excel.Worksheet;

            Excel.Range range = sheet.Range["A1"];
            string value = range.Value2?.ToString();

            MessageBox.Show(value);
        }

        private void button1_Click(object sender, RibbonControlEventArgs e)
        {
            try
            {
                string json;
                using (var client = new System.Net.WebClient())
                    json = client.DownloadString("http://192.168.178.89:8000/api/key-figures");

                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                var items = serializer.Deserialize<List<Dictionary<string, object>>>(json);

                if (items == null || items.Count == 0)
                {
                    MessageBox.Show("No key figures found.");
                    return;
                }

                string name = items[0]["name"]?.ToString();
                Excel.Worksheet sheet = Globals.ThisAddIn.Application.ActiveSheet as Excel.Worksheet;
                if (sheet != null)
                    sheet.Range["A1"].Value2 = name;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnInspect_Click(object sender, RibbonControlEventArgs e)
        {
            Excel.Range selection =
    Globals.ThisAddIn.Application.Selection as Excel.Range;

            if (selection != null)
            {
                MessageBox.Show(
                    $"Rows: {selection.Rows.Count}\nCols: {selection.Columns.Count}"
                );
            }

        }
    }
}
