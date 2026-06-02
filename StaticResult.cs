using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using SkiaSharp;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml.Vml;


namespace QLSV
{
    public partial class StaticResult: Form
    {
        public StaticResult()
        {
            InitializeComponent();
            LoadPieChart();
        }
        private void LoadPieChart()
        {
            // Kết nối database và lấy dữ liệu
            var (totalPass, totalFail) = GetStudentResultCounts();
            int total = totalPass + totalFail;

            // Tạo biểu đồ pie với 2 phần riêng biệt
            var seriesCollection = new ISeries[]
            {
                new PieSeries<int>
                {
                    Values = new[] { totalPass },
                    Name = "Đậu",
                    Fill = new SolidColorPaint(SKColors.LightGreen),
                    DataLabelsFormatter = point => $"{totalPass} ({(double)totalPass/total:P1})"
                },
                new PieSeries<int>
                {
                    Values = new[] { totalFail },
                    Name = "Rớt",
                    Fill = new SolidColorPaint(SKColors.PaleVioletRed),
                    DataLabelsFormatter = point => $"{totalFail} ({(double)totalFail/total:P1})"
                }
            };

            // Tạo chart
            var pieChart = new PieChart
            {
                Series = seriesCollection,
                Title = new LabelVisual
                {
                    Text = "RESULT STATISTIC",
                    TextSize = 20,
                    Padding = new LiveChartsCore.Drawing.Padding(15),
                    Paint = new SolidColorPaint(SKColors.DarkSlateGray)
                },
                LegendPosition = LiveChartsCore.Measure.LegendPosition.Right,
            };

            // Thêm chart vào form
            this.Controls.Add(pieChart);
            pieChart.Dock = DockStyle.Fill;

            var labelTotalStudent = new Label
            {
                Text = $"Total Students: {total}",
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(10, this.ClientSize.Height - 40),
                BackColor = Color.Transparent
            };
            this.Controls.Add(labelTotalStudent);
            labelTotalStudent.BringToFront();
        }
        private (int totalPass, int totalFail) GetStudentResultCounts()
        {
            SCORE scoreObj = new SCORE();
            DataTable dtPassFailCount = scoreObj.getPassCountByCourse();

            // Biến để lưu tổng số Pass và Fail
            int totalPass = 0;
            int totalFail = 0;
            int totalStudents = 0;

            for (int i = 0; i < dtPassFailCount.Rows.Count; i++)
            {
                string courseName = dtPassFailCount.Rows[i]["CourseName"].ToString();
                int passCount = Convert.ToInt32(dtPassFailCount.Rows[i]["PassCount"]);
                int studentsCount = Convert.ToInt32(dtPassFailCount.Rows[i]["TotalStudents"]); // Tổng số sinh viên tham gia môn học
                int failCount = studentsCount - passCount; // Tính số sinh viên Fail

                // Cộng dồn tổng Pass, Fail và Total Students
                totalPass += passCount;
                totalFail += failCount;
                totalStudents += studentsCount;

                // Tạo Label để hiển thị số lượng Pass và Fail cho môn học
                Label courseLabel = new Label();
                courseLabel.Text = $"{courseName}: Đậu = {passCount}, Rớt = {failCount}";
                courseLabel.Font = new Font("Times New Roman", 12, FontStyle.Regular); // Font chữ
                courseLabel.ForeColor = Color.Black; // Màu chữ trắng
                courseLabel.AutoSize = true;
                courseLabel.MaximumSize = new Size(300, 0); // Giới hạn chiều rộng của Label
                courseLabel.Location = new Point(10, 30 + i * 40); // Vị trí động theo số môn học

                // Thêm Label vào form
                this.Controls.Add(courseLabel);
            }
            Console.WriteLine($"Total Pass: {totalPass}, Total Fail: {totalFail}, Total Students: {totalStudents}");
            return (totalPass, totalFail);
        }
    }
}
