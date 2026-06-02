using DocumentFormat.OpenXml.Wordprocessing;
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
using System.Drawing.Imaging;

namespace QLSV
{
    public partial class EditContact : Form
    {
        public EditContact()
        {
            InitializeComponent();
        }
        private void LoadGroupList()
        {
            MY_DB db = new MY_DB();
            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT id, name FROM mygroups", db.getConnection))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                comboBoxGroup.DataSource = table;
                comboBoxGroup.DisplayMember = "name";
                comboBoxGroup.ValueMember = "id";
            }
        }
        private void EditContact_Load(object sender, EventArgs e)
        {
            LoadGroupList();
        }

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            using (var selectForm = new SelectContact())
            {
                // Subscribe to the selection event
                selectForm.OnContactSelected += row =>
                {
                    textBoxID.Text = row["id"].ToString();
                    textBoxFname.Text = row["fname"].ToString();
                    textBoxLname.Text = row["lname"].ToString();

                    if (row["group_id"] != DBNull.Value)
                        comboBoxGroup.SelectedValue = Convert.ToInt32(row["group_id"]);

                    textBoxPhone.Text = row["phone"].ToString();
                    textBoxEmail.Text = row["email"].ToString();
                    textBoxAddress.Text = row["address"].ToString();

                    if (row["pic"] != DBNull.Value)
                    {
                        byte[] picBytes = (byte[])row["pic"];
                        using (var ms = new MemoryStream(picBytes))
                            pictureBoxImage.Image = Image.FromStream(ms);
                    }
                };

                // Show as modal dialog to wait for selection
                selectForm.ShowDialog(this);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxID.Text, out int contactId))
            {
                MessageBox.Show("Vui lòng chọn một contact hợp lệ.", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fName = textBoxFname.Text.Trim();
            string lName = textBoxLname.Text.Trim();
            int groupId = Convert.ToInt32(comboBoxGroup.SelectedValue);
            string phone = textBoxPhone.Text.Trim();
            string email = textBoxEmail.Text.Trim();
            string address = textBoxAddress.Text.Trim();

            byte[] picBytes = null;
            if (pictureBoxImage.Image != null)
            {
                try
                {
                    using (var ms = new MemoryStream())
                    {
                        // Tạo bản sao mới của ảnh để tránh lock
                        using (Bitmap bmp = new Bitmap(pictureBoxImage.Image))
                        {
                            // Xác định định dạng ảnh (mặc định là JPEG nếu không xác định được)
                            ImageFormat format = ImageFormat.Jpeg;

                            // Kiểm tra định dạng gốc nếu có
                            if (pictureBoxImage.Image.RawFormat != null &&
                                pictureBoxImage.Image.RawFormat.Guid != ImageFormat.MemoryBmp.Guid)
                            {
                                format = pictureBoxImage.Image.RawFormat;
                            }

                            // Lưu ảnh với định dạng đã xác định
                            bmp.Save(ms, format);
                            picBytes = ms.ToArray();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error processing image: " + ex.Message,
                                  "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    picBytes = null;
                }
            }

            string query = @"
                UPDATE mycontact
                   SET fname    = @fn,
                       lname    = @ln,
                       group_id = @gid,
                       phone    = @ph,
                       email    = @em,
                       address  = @ad,
                       pic      = @pic
                 WHERE id = @id";

            MY_DB db = new MY_DB();
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@fn", (object)fName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ln", (object)lName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@gid", groupId);
                cmd.Parameters.AddWithValue("@ph", (object)phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@em", (object)email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ad", (object)address ?? DBNull.Value);
                cmd.Parameters.Add("@pic", SqlDbType.Image).Value = picBytes ?? (object)DBNull.Value;
                cmd.Parameters.AddWithValue("@id", contactId);

                try
                {
                    db.openConnection();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Update Successfully." : "Contact not available",
                                    "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error when update:\n" + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    db.closeConnection();
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonUploadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBoxImage.Image = Image.FromFile(ofd.FileName);
            }
        }
    }
}
