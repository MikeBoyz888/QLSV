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
    public partial class Statistic: Form
    {
        public Statistic()
        {
            InitializeComponent();
            LoadPieChart();
        }
        private void LoadPieChart()
        {
            // Kết nối database và lấy dữ liệu
            var (maleCount, femaleCount) = GetStudentGenderCounts();
            int total = maleCount + femaleCount;

            // Tạo biểu đồ pie với 2 phần riêng biệt
            var seriesCollection = new ISeries[]
            {
                new PieSeries<int>
                {
                    Values = new[] { maleCount },
                    Name = "Nam",
                    Fill = new SolidColorPaint(SKColors.Blue),
                    DataLabelsFormatter = point => $"{maleCount} ({(double)maleCount/total:P1})"
                },
                new PieSeries<int>
                {
                    Values = new[] { femaleCount },
                    Name = "Nữ",
                    Fill = new SolidColorPaint(SKColors.Pink),
                    DataLabelsFormatter = point => $"{femaleCount} ({(double)femaleCount/total:P1})"
                }
            };

            // Tạo chart
            var pieChart = new PieChart
            {
                Series = seriesCollection,
                Title = new LabelVisual
                {
                    Text = "STUDENT STATISTIC",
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

        private (int maleCount, int femaleCount) GetStudentGenderCounts()
        {
            int maleCount = 0;
            int femaleCount = 0;

            string connectionString = "Data Source=DESKTOP-8DHGBKH;Initial Catalog=QLSVDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM student WHERE Gender = 'Nam' OR Gender = 'Male'; " +
                              "SELECT COUNT(*) FROM student WHERE Gender = 'Nữ' OR Gender = 'Female';";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        maleCount = reader.GetInt32(0);
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        femaleCount = reader.GetInt32(0);
                    }
                }
            }

            return (maleCount, femaleCount);
        }
    }
}
