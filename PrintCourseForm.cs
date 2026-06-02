using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Drawing.Printing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using System.IO;

namespace QLSV
{
    public partial class PrintCourseForm : Form
    {
        private DataTable currentCourseList;
        public PrintCourseForm()
        {
            InitializeComponent();
        }
        private void PrintCourseForm_Load(object sender, EventArgs e)
        {
            COURSE course = new COURSE();
            dataGridViewCourse.DataSource = course.getAllCourses();
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            // Create a SaveFileDialog to choose file format and location
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Word Document (*.docx)|*.docx|Excel Workbook (*.xlsx)|*.xlsx";
            saveFileDialog.Title = "Save Course List";
            saveFileDialog.FileName = "CourseList_" + DateTime.Now.ToString("yyyyMMdd");

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = saveFileDialog.FileName;
                    string fileExtension = Path.GetExtension(filePath).ToLower();

                    if (fileExtension == ".docx")
                    {
                        SaveToWord(filePath);
                    }
                    else if (fileExtension == ".xlsx")
                    {
                        SaveToExcel(filePath);
                    }

                    MessageBox.Show("File saved successfully!", "Save Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving file: " + ex.Message, "Save Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void SaveToWord(string filePath)
        {
            // Add reference to DocumentFormat.OpenXml (NuGet package)
            using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(filePath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                // Add a main document part
                MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = mainPart.Document.AppendChild(new Body());

                // Add title
                Paragraph titleParagraph = body.AppendChild(new Paragraph());
                DocumentFormat.OpenXml.Wordprocessing.Run titleRun = titleParagraph.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Run());
                titleRun.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text("Course List"));
                titleRun.RunProperties = new DocumentFormat.OpenXml.Wordprocessing.RunProperties(new DocumentFormat.OpenXml.Wordprocessing.Bold(), new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "28" });
                titleParagraph.ParagraphProperties = new ParagraphProperties(
                    new Justification() { Val = JustificationValues.Center });

                // Add creation date
                Paragraph dateParagraph = body.AppendChild(new Paragraph());
                DocumentFormat.OpenXml.Wordprocessing.Run dateRun = dateParagraph.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Run());
                dateRun.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text("Created on: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")));
                dateParagraph.ParagraphProperties = new ParagraphProperties(
                    new Justification() { Val = JustificationValues.Center });
                body.AppendChild(new Paragraph());

                // Create table
                DocumentFormat.OpenXml.Wordprocessing.Table table = new DocumentFormat.OpenXml.Wordprocessing.Table();
                TableProperties tableProperties = new TableProperties(
                    new TableBorders(
                        new DocumentFormat.OpenXml.Wordprocessing.TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new DocumentFormat.OpenXml.Wordprocessing.BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new DocumentFormat.OpenXml.Wordprocessing.LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new DocumentFormat.OpenXml.Wordprocessing.RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                        new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                    ));
                table.AppendChild(tableProperties);

                // Add table headers
                TableRow headerRow = new TableRow();
                string[] headers = { "Course ID", "Label", "Period", "Description" };
                foreach (string header in headers)
                {
                    TableCell cell = new TableCell(new Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(new DocumentFormat.OpenXml.Wordprocessing.Text(header))));
                    cell.TableCellProperties = new TableCellProperties(new TableCellWidth() { Type = TableWidthUnitValues.Auto });
                    cell.TableCellProperties.Shading = new Shading() { Fill = "D3D3D3" }; // Gray background
                    headerRow.Append(cell);
                }
                table.Append(headerRow);

                // Add student data
                foreach (DataRow row in currentCourseList.Rows)
                {
                    TableRow dataRow = new TableRow();
                    string[] values = {
                row["id"].ToString(),
                row["label"].ToString(),
                row["period"].ToString(),
                row["description"].ToString()
                };

                    foreach (string value in values)
                    {
                        TableCell cell = new TableCell(new Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(new DocumentFormat.OpenXml.Wordprocessing.Text(value))));
                        dataRow.Append(cell);
                    }
                    table.Append(dataRow);
                }

                body.Append(table);
                mainPart.Document.Save();
            }
        }

        private void SaveToExcel(string filePath)
        {
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                // Create stylesheet for formatting
                WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylesPart.Stylesheet = CreateStylesheet();
                stylesPart.Stylesheet.Save();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(new SheetData());

                Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                Sheet sheet = new Sheet()
                {
                    Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = "Course List"
                };
                sheets.Append(sheet);

                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                // Add title (using style index 1 for bold)
                Row titleRow = new Row();
                titleRow.Append(CreateCell("Course List", 1, true));
                sheetData.Append(titleRow);

                // Add creation date
                Row dateRow = new Row();
                dateRow.Append(CreateCell("Created on: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), 0, false));
                sheetData.Append(dateRow);

                // Add empty row
                sheetData.Append(new Row());

                // Add headers (using style index 1 for bold)
                Row headerRow = new Row();
                string[] headers = { "Course ID", "Label", "Period", "Description" };
                foreach (string header in headers)
                {
                    headerRow.Append(CreateCell(header, 1, true));
                }
                sheetData.Append(headerRow);

                foreach (DataRow row in currentCourseList.Rows)
                {
                    Row dataRow = new Row();
                    string[] values = {
                row["id"].ToString(),
                row["label"].ToString(),
                row["period"].ToString(),
                row["description"].ToString()
            };

                    foreach (string value in values)
                    {
                        dataRow.Append(CreateCell(value, 0, false));
                    }
                    sheetData.Append(dataRow);
                }

                // Auto fit columns
                DocumentFormat.OpenXml.Spreadsheet.Columns columns = new DocumentFormat.OpenXml.Spreadsheet.Columns();
                for (int i = 0; i < headers.Length; i++)
                {
                    columns.Append(new DocumentFormat.OpenXml.Spreadsheet.Column()
                    {
                        Min = (uint)(i + 1),
                        Max = (uint)(i + 1),
                        Width = 20,
                        CustomWidth = true
                    });
                }
                worksheetPart.Worksheet.InsertAt(columns, 0);

                worksheetPart.Worksheet.Save();
            }
        }
        private Cell CreateCell(string text, uint styleIndex, bool isBold)
        {
            Cell cell = new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text),
                StyleIndex = styleIndex
            };

            return cell;
        }
        private Stylesheet CreateStylesheet()
        {
            Stylesheet stylesheet = new Stylesheet();

            // Fonts
            DocumentFormat.OpenXml.Spreadsheet.Fonts fonts = new DocumentFormat.OpenXml.Spreadsheet.Fonts(
                new DocumentFormat.OpenXml.Spreadsheet.Font( // Index 0 - default
                    new DocumentFormat.OpenXml.Spreadsheet.FontSize() { Val = 11 },
                    new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                    new FontName() { Val = "Calibri" }),
                    new DocumentFormat.OpenXml.Spreadsheet.Font( // Index 1 - bold
                    new DocumentFormat.OpenXml.Spreadsheet.Bold(),
                    new DocumentFormat.OpenXml.Spreadsheet.FontSize() { Val = 11 },
                    new DocumentFormat.OpenXml.Spreadsheet.Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                    new FontName() { Val = "Calibri" })
            );

            // Fills
            Fills fills = new Fills(
                new Fill(new PatternFill() { PatternType = PatternValues.None }), // Index 0
                new Fill(new PatternFill() { PatternType = PatternValues.Gray125 }) // Index 1
            );

            // Borders
            Borders borders = new Borders(
                new DocumentFormat.OpenXml.Spreadsheet.Border() // Index 0
            );

            // Cell format
            CellFormats cellFormats = new CellFormats(
                new CellFormat() { FontId = 0, FillId = 0, BorderId = 0 }, // Index 0 - default
                new CellFormat() { FontId = 1, FillId = 0, BorderId = 0 }  // Index 1 - bold
            );

            stylesheet.Fonts = fonts;
            stylesheet.Fills = fills;
            stylesheet.Borders = borders;
            stylesheet.CellFormats = cellFormats;

            return stylesheet;
        }

        private void buttonToPrinter_Click(object sender, EventArgs e)
        {
            
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDocument
            };

            previewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            System.Drawing.Font font = new System.Drawing.Font("Arial", 12);
            float fontHeight = font.GetHeight();
            int startX = 50;
            int startY = 50;
            int offsetY = 0;

            // Print header
            g.DrawString("Course List", new System.Drawing.Font("Arial", 16, FontStyle.Bold), Brushes.Black, startX, startY);
            offsetY += (int)fontHeight + 20;

            // Print column headers
            string[] headers = { "Course ID", "Label", "Period", "Description" };
            int[] columnWidths = { 60, 200, 100, 200 };
            int currentX = startX;
            for (int i = 0; i < headers.Length; i++)
            {
                g.DrawString(headers[i], font, Brushes.Black, currentX, startY + offsetY);
                currentX += columnWidths[i];
            }
            offsetY += (int)fontHeight + 10;

            // Print student data
            foreach (DataRow row in currentCourseList.Rows)
            {
                currentX = startX;
                string[] values = {
                    row["id"].ToString(),
                    row["label"].ToString(),
                    row["period"].ToString(),
                    row["description"].ToString()
                };

                for (int i = 0; i < values.Length; i++)
                {
                    g.DrawString(values[i], font, Brushes.Black, currentX, startY + offsetY);
                    currentX += columnWidths[i];
                }
                offsetY += (int)fontHeight + 5;

                // Check if we need another page
                if (offsetY > e.PageBounds.Height - 100)
                {
                    e.HasMorePages = true;
                    offsetY = 0;
                    return;
                }
            }

            e.HasMorePages = false;
        }
    }
}
