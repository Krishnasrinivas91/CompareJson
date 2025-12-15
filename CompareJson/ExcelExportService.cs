using ClosedXML.Excel;
using CompareJson.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompareJson
{
    public static class ExcelExportService
    {
        public static void Export(string filePath, List<ComparisonResult> results)
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Comparison");

                // Header
                ws.Cell(1, 1).Value = "contactType";
                ws.Cell(1, 2).Value = "fieldName";
                ws.Cell(1, 3).Value = "regEx NEW";
                ws.Cell(1, 4).Value = "regEx OLD";
                ws.Cell(1, 5).Value = "Required NEW";
                ws.Cell(1, 6).Value = "Required OLD";
                ws.Cell(1, 7).Value = "maxLength NEW";
                ws.Cell(1, 8).Value = "maxLength OLD";
                ws.Cell(1, 9).Value = "validationType NEW";
                ws.Cell(1, 10).Value = "validationType OLD";
                ws.Cell(1, 11).Value = "Status";
                ws.Cell(1, 12).Value = "StatusFields";

                int row = 2;
                foreach (var r in results)
                {
                    ws.Cell(row, 1).Value = r.ContactType;
                    ws.Cell(row, 2).Value = r.FieldName;
                    ws.Cell(row, 3).Value = r.RegExNew;
                    ws.Cell(row, 4).Value = r.RegExOld;
                    ws.Cell(row, 5).Value = r.RequiredNew.HasValue ? r.RequiredNew.Value : "";
                    ws.Cell(row, 6).Value = r.RequiredOld.HasValue ? r.RequiredOld.Value : "";
                    ws.Cell(row, 7).Value = r.MaxLengthNew;
                    ws.Cell(row, 8).Value = r.MaxLengthOld;
                    ws.Cell(row, 9).Value = r.ValidationNew;
                    ws.Cell(row, 10).Value = r.ValidationOld;
                    ws.Cell(row, 11).Value = r.Status;
                    ws.Cell(row, 12).Value = r.StatusFields;
                    row++;
                }

                ws.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
        }
    }
}
