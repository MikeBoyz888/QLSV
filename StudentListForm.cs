using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Drawing;
using System.Drawing.Imaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Word = DocumentFormat.OpenXml.Wordprocessing;
using Excel = DocumentFormat.OpenXml.Spreadsheet;
using OpenXml = DocumentFormat.OpenXml;

namespace QLSV
{
    public partial class StudentListForm : Form
    {
        public StudentListForm()
        {
            InitializeComponent();
        }

        STUDENT student = new STUDENT();

        private void studentListForm_Load(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("SELECT * FROM student");
            dataGridViewStudent.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();

            dataGridViewStudent.RowTemplate.Height = 80;
            dataGridViewStudent.DataSource = student.getStudents(command);

            picCol = (DataGridViewImageColumn)dataGridViewStudent.Columns[8];
            picCol.ImageLayout = DataGridViewImageCellLayout.Stretch;

            dataGridViewStudent.AllowUserToAddRows = false;
            dataGridViewStudent.Columns["student_id"].HeaderText = "Mã SV";
            dataGridViewStudent.Columns["fname"].HeaderText = "Họ";
            dataGridViewStudent.Columns["lname"].HeaderText = "Tên";
            dataGridViewStudent.Columns["bdate"].HeaderText = "Ngày Sinh";
            dataGridViewStudent.Columns["gender"].HeaderText = "Giới Tính";
            dataGridViewStudent.Columns["phone"].HeaderText = "Số Điện Thoại";
            dataGridViewStudent.Columns["address"].HeaderText = "Địa Chỉ";
            dataGridViewStudent.Columns["picture"].HeaderText = "Hình Ảnh";
        }

        private void StudentDataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            UpdateNDeleteStudent updateNDeleteStudent = new UpdateNDeleteStudent();
            updateNDeleteStudent.textBoxID.Text = dataGridViewStudent.CurrentRow.Cells[0].Value.ToString();
            updateNDeleteStudent.textBoxFName.Text = dataGridViewStudent.CurrentRow.Cells[1].Value.ToString();
            updateNDeleteStudent.textBoxLName.Text = dataGridViewStudent.CurrentRow.Cells[2].Value.ToString();
            updateNDeleteStudent.dateTimePicker1.Value = (DateTime)dataGridViewStudent.CurrentRow.Cells[3].Value;

            if ((dataGridViewStudent.CurrentRow.Cells[4].Value.ToString().Trim() == "Female"))
            {
                updateNDeleteStudent.checkBoxFemale.Checked = true;
            }
            else
            {
                updateNDeleteStudent.checkBoxMale.Checked = true;
            }
            updateNDeleteStudent.textBoxPhone.Text = dataGridViewStudent.CurrentRow.Cells[5].Value.ToString();
            updateNDeleteStudent.textBoxAddress.Text = dataGridViewStudent.CurrentRow.Cells[6].Value.ToString();

            byte[] pic;
            pic = (byte[])dataGridViewStudent.CurrentRow.Cells[8].Value;
            MemoryStream picture = new MemoryStream(pic);
            updateNDeleteStudent.pictureBoxStudentImg.Image = Image.FromStream(picture);
            updateNDeleteStudent.Show(this);
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            studentListForm_Load(sender, e);
        }

        private void buttonSaveText_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Export Student List";
                saveDialog.Filter = "Word Document (*.docx)|*.docx|Excel File (*.xlsx)|*.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (Path.GetExtension(saveDialog.FileName).ToLower() == ".docx")
                        {
                            StudentListForm.ExportToWord(dataGridViewStudent, saveDialog.FileName);
                        }
                        else
                        {
                            StudentListForm.ExportToExcel(dataGridViewStudent, saveDialog.FileName);
                        }
                        MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        public static void ExportToWord(DataGridView dataGridView, string filePath)
        {
            using (WordprocessingDocument doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
            {
                // Tạo phần chính của tài liệu
                MainDocumentPart mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                Body body = mainPart.Document.AppendChild(new Body());

                // Tiêu đề
                Paragraph titlePara = body.AppendChild(new Paragraph());
                DocumentFormat.OpenXml.Wordprocessing.Run titleRun = titlePara.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Run());
                titleRun.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text("DANH SÁCH SINH VIÊN"));

                // Định dạng tiêu đề
                titleRun.RunProperties = new DocumentFormat.OpenXml.Wordprocessing.RunProperties(
                    new DocumentFormat.OpenXml.Wordprocessing.Bold(),
                    new DocumentFormat.OpenXml.Wordprocessing.FontSize() { Val = "28" },
                    new Justification() { Val = JustificationValues.Center });

                // Tạo bảng
                DocumentFormat.OpenXml.Wordprocessing.Table table = new DocumentFormat.OpenXml.Wordprocessing.Table();

                // Định dạng bảng
                TableProperties tableProps = new TableProperties(
                    new TableBorders(
                        new DocumentFormat.OpenXml.Wordprocessing.TopBorder() { Val = BorderValues.Single, Size = 4 },
                        new DocumentFormat.OpenXml.Wordprocessing.BottomBorder() { Val = BorderValues.Single, Size = 4 },
                        new DocumentFormat.OpenXml.Wordprocessing.LeftBorder() { Val = BorderValues.Single, Size = 4 },
                        new DocumentFormat.OpenXml.Wordprocessing.RightBorder() { Val = BorderValues.Single, Size = 4 }
                    )
                );
                table.AppendChild(tableProps);

                // Thêm header
                TableRow headerRow = new TableRow();
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    TableCell cell = new TableCell(new Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(new DocumentFormat.OpenXml.Wordprocessing.Text(column.HeaderText))));
                    cell.TableCellProperties = new TableCellProperties(new Shading() { Fill = "DDDDDD" });
                    headerRow.Append(cell);
                }
                table.Append(headerRow);

                // Thêm dữ liệu
                foreach (DataGridViewRow dataRow in dataGridView.Rows)
                {
                    if (!dataRow.IsNewRow)
                    {
                        TableRow tableRow = new TableRow();

                        foreach (DataGridViewCell cell in dataRow.Cells)
                        {
                            TableCell tableCell = new TableCell();

                            if (cell.OwningColumn.Name == "picture" && cell.Value is Image)
                            {
                                try
                                {
                                    Image img = (Image)cell.Value;
                                    using (MemoryStream ms = new MemoryStream())
                                    {
                                        img.Save(ms, ImageFormat.Jpeg);
                                        ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Jpeg);
                                        ms.Position = 0;
                                        imagePart.FeedData(ms);

                                        var drawing = CreateImageDrawing(mainPart.GetIdOfPart(imagePart), img.Width, img.Height);
                                        tableCell.Append(new Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(drawing)));
                                    }
                                }
                                catch
                                {
                                    tableCell.Append(new Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(new DocumentFormat.OpenXml.Wordprocessing.Text("[Hình ảnh]"))));
                                }
                            }
                            else
                            {
                                tableCell.Append(new Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(new DocumentFormat.OpenXml.Wordprocessing.Text(cell.Value?.ToString() ?? ""))));
                            }

                            tableRow.Append(tableCell);
                        }

                        table.Append(tableRow);
                    }
                }

                body.AppendChild(table);
            }
        }

        private static DocumentFormat.OpenXml.Wordprocessing.Drawing CreateImageDrawing(string relationshipId, int width, int height)
        {
            // Convert pixel to EMU (English Metric Unit)
            long emuWidth = (long)(width * 9525);
            long emuHeight = (long)(height * 9525);

            return new DocumentFormat.OpenXml.Wordprocessing.Drawing(
                new DocumentFormat.OpenXml.Drawing.Wordprocessing.Inline(
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.Extent() { Cx = emuWidth, Cy = emuHeight },
                    new DocumentFormat.OpenXml.Drawing.Wordprocessing.DocProperties() { Id = 1U, Name = "Picture" },
                    new DocumentFormat.OpenXml.Drawing.Graphic(
                        new DocumentFormat.OpenXml.Drawing.GraphicData(
                            new DocumentFormat.OpenXml.Drawing.Pictures.Picture(
                                new DocumentFormat.OpenXml.Drawing.Pictures.BlipFill(
                                    new DocumentFormat.OpenXml.Drawing.Blip() { Embed = relationshipId },
                                    new DocumentFormat.OpenXml.Drawing.Stretch(
                                        new DocumentFormat.OpenXml.Drawing.FillRectangle())),
                                new DocumentFormat.OpenXml.Drawing.Pictures.ShapeProperties(
                                    new DocumentFormat.OpenXml.Drawing.Transform2D(
                                        new DocumentFormat.OpenXml.Drawing.Offset() { X = 0L, Y = 0L },
                                        new DocumentFormat.OpenXml.Drawing.Extents() { Cx = emuWidth, Cy = emuHeight }),
                                    new DocumentFormat.OpenXml.Drawing.PresetGeometry(
                                        new DocumentFormat.OpenXml.Drawing.AdjustValueList())
                                    { Preset = DocumentFormat.OpenXml.Drawing.ShapeTypeValues.Rectangle }))
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" })
                ));
        }

        public static void ExportToExcel(DataGridView dataGridView, string filePath)
        {
            using (SpreadsheetDocument spreadsheet = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = spreadsheet.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(new SheetData());

                Sheets sheets = spreadsheet.WorkbookPart.Workbook.AppendChild(new Sheets());
                Sheet sheet = new Sheet()
                {
                    Id = spreadsheet.WorkbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = "Students"
                };
                sheets.Append(sheet);

                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                // Header
                Row headerRow = new Row();
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    Cell cell = new Cell()
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(column.HeaderText)
                    };
                    headerRow.Append(cell);
                }
                sheetData.Append(headerRow);

                // Data
                foreach (DataGridViewRow dataRow in dataGridView.Rows)
                {
                    if (!dataRow.IsNewRow)
                    {
                        Row row = new Row();
                        foreach (DataGridViewCell cell in dataRow.Cells)
                        {
                            Cell excelCell = new Cell()
                            {
                                DataType = CellValues.String,
                                CellValue = new CellValue(cell.Value?.ToString() ?? "")
                            };
                            row.Append(excelCell);
                        }
                        sheetData.Append(row);
                    }
                }
            }
        }

        private void buttonImportStudent_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Title = "Import Student List";
                openDialog.Filter = "Excel Files (*.xlsx)|*.xlsx";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataTable dtStudents = ReadExcelFile(openDialog.FileName);

                        if (dtStudents != null && dtStudents.Rows.Count > 0)
                        {
                            int successCount = 0;
                            int failCount = 0;

                            using (SqlConnection connection = new SqlConnection("Data Source=DESKTOP-8DHGBKH;Initial Catalog=QLSVDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False"))
                            {
                                connection.Open();

                                foreach (DataRow row in dtStudents.Rows)
                                {
                                    try
                                    {
                                        // Chuẩn bị câu lệnh SQL
                                        string query = @"INSERT INTO student 
                                                (student_id, fname, lname, bdate, gender, phone, address, picture) 
                                                VALUES 
                                                (@id, @fname, @lname, @bdate, @gender, @phone, @address, @picture)";

                                        using (SqlCommand command = new SqlCommand(query, connection))
                                        {
                                            // Xử lý từng trường dữ liệu, nếu null thì để giá trị rỗng hoặc mặc định
                                            command.Parameters.AddWithValue("@id", row["Mã SV"] != DBNull.Value ? row["Mã SV"] : "");
                                            command.Parameters.AddWithValue("@fname", row["Họ"] != DBNull.Value ? row["Họ"] : "");
                                            command.Parameters.AddWithValue("@lname", row["Tên"] != DBNull.Value ? row["Tên"] : "");

                                            // Xử lý ngày sinh
                                            if (row["Ngày Sinh"] != DBNull.Value && DateTime.TryParse(row["Ngày Sinh"].ToString(), out DateTime bdate))
                                            {
                                                command.Parameters.AddWithValue("@bdate", bdate);
                                            }
                                            else
                                            {
                                                command.Parameters.AddWithValue("@bdate", DBNull.Value);
                                            }

                                            // Xử lý giới tính
                                            string gender = row["Giới Tính"] != DBNull.Value ? row["Giới Tính"].ToString() : "";
                                            command.Parameters.AddWithValue("@gender", gender.Contains("Nam") || gender.Contains("Male") ? "Male" :
                                                                         gender.Contains("Nữ") || gender.Contains("Female") ? "Female" : "");

                                            command.Parameters.AddWithValue("@phone", row["Số Điện Thoại"] != DBNull.Value ? row["Số Điện Thoại"] : "");
                                            command.Parameters.AddWithValue("@address", row["Địa Chỉ"] != DBNull.Value ? row["Địa Chỉ"] : "");

                                            // Xử lý hình ảnh (nếu có)
                                            if (row["Hình Ảnh"] != DBNull.Value && !string.IsNullOrEmpty(row["Hình Ảnh"].ToString()))
                                            {
                                                string imagePath = row["Hình Ảnh"].ToString();
                                                if (File.Exists(imagePath))
                                                {
                                                    byte[] imageData = File.ReadAllBytes(imagePath);
                                                    command.Parameters.AddWithValue("@picture", imageData);
                                                }
                                                else
                                                {
                                                    command.Parameters.AddWithValue("@picture", DBNull.Value);
                                                }
                                            }
                                            else
                                            {
                                                command.Parameters.AddWithValue("@picture", DBNull.Value);
                                            }

                                            command.ExecuteNonQuery();
                                            successCount++;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        failCount++;
                                        // Có thể log lỗi ở đây nếu cần
                                        Console.WriteLine($"Lỗi khi import sinh viên: {ex.Message}");
                                    }
                                }
                            }

                            MessageBox.Show($"Import hoàn tất!\nThành công: {successCount}\nThất bại: {failCount}",
                                          "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh lại danh sách sinh viên sau khi import
                            studentListForm_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Không có dữ liệu sinh viên nào để import", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi import file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private DataTable ReadExcelFile(string filePath)
        {
            DataTable dt = new DataTable();

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(filePath, false))
            {
                WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
                WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();
                SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();

                // Đọc header để tạo cột
                Row headerRow = sheetData.Elements<Row>().First();
                foreach (Cell cell in headerRow.Elements<Cell>())
                {
                    string columnName = GetCellValue(cell, workbookPart);
                    dt.Columns.Add(columnName);
                }

                // Đọc dữ liệu
                foreach (Row row in sheetData.Elements<Row>().Skip(1))
                {
                    DataRow dataRow = dt.NewRow();
                    int columnIndex = 0;

                    foreach (Cell cell in row.Elements<Cell>())
                    {
                        string cellValue = GetCellValue(cell, workbookPart);
                        if (columnIndex < dt.Columns.Count)
                        {
                            dataRow[columnIndex] = cellValue;
                        }
                        columnIndex++;
                    }

                    dt.Rows.Add(dataRow);
                }
            }

            return dt;
        }

        private string GetCellValue(Cell cell, WorkbookPart workbookPart)
        {
            string value = cell.CellValue?.InnerText;

            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                SharedStringTablePart stringTable = workbookPart.GetPartsOfType<SharedStringTablePart>().First();
                if (int.TryParse(value, out int index))
                {
                    value = stringTable.SharedStringTable.ElementAt(index).InnerText;
                }
            }

            return value ?? string.Empty;
        }
    }
}
