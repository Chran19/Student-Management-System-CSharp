using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StudentManagementSystem.Data;

namespace StudentManagementSystem
{
    public static class StudentUI
    {
        private static TextBox txtFullName;
        private static DateTimePicker dtpDateOfBirth;
        private static ComboBox cmbGender;
        private static TextBox txtAddress;
        private static TextBox txtContactNumber;
        private static TextBox txtEmail;
        private static ComboBox cmbCourse;
        private static ComboBox cmbBranch;
        private static DateTimePicker dtpAdmissionDate;
        private static PictureBox pictureBoxPhoto;
        private static DataGridView dgvStudents;
        private static int currentStudentID = 0;

        public static void CreateStudentUI(Panel parentPanel)
        {
            parentPanel.Controls.Clear();

            // Title
            Label lblTitle = new Label
            {
                Text = "Student Registration",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            parentPanel.Controls.Add(lblTitle);

            // Panel for input fields
            Panel inputPanel = new Panel { Location = new Point(20, 60), Size = new Size(450, 400), BorderStyle = BorderStyle.FixedSingle };

            int y = 15;

            // Full Name
            AddLabel(inputPanel, "Full Name:", y);
            txtFullName = new TextBox { Location = new Point(150, y), Size = new Size(280, 25) };
            inputPanel.Controls.Add(txtFullName);
            y += 35;

            // Date of Birth
            AddLabel(inputPanel, "Date of Birth:", y);
            dtpDateOfBirth = new DateTimePicker { Location = new Point(150, y), Size = new Size(280, 25), Format = DateTimePickerFormat.Short };
            inputPanel.Controls.Add(dtpDateOfBirth);
            y += 35;

            // Gender
            AddLabel(inputPanel, "Gender:", y);
            cmbGender = new ComboBox { Location = new Point(150, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new[] { "Male", "Female", "Other" });
            inputPanel.Controls.Add(cmbGender);
            y += 35;

            // Address
            AddLabel(inputPanel, "Address:", y);
            txtAddress = new TextBox { Location = new Point(150, y), Size = new Size(280, 70), Multiline = true };
            inputPanel.Controls.Add(txtAddress);
            y += 80;

            // Contact Number
            AddLabel(inputPanel, "Contact Number:", y);
            txtContactNumber = new TextBox { Location = new Point(150, y), Size = new Size(280, 25) };
            inputPanel.Controls.Add(txtContactNumber);
            y += 35;

            // Email
            AddLabel(inputPanel, "Email:", y);
            txtEmail = new TextBox { Location = new Point(150, y), Size = new Size(280, 25) };
            inputPanel.Controls.Add(txtEmail);
            y += 35;

            // Course
            AddLabel(inputPanel, "Course:", y);
            cmbCourse = new ComboBox { Location = new Point(150, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCourse.Items.AddRange(new[] { "B.Tech", "M.Tech", "B.Sc", "M.Sc", "MBA", "BCA", "MCA" });
            cmbCourse.SelectedIndexChanged += (s, e) => UpdateBranches();
            inputPanel.Controls.Add(cmbCourse);
            y += 35;

            // Branch
            AddLabel(inputPanel, "Branch:", y);
            cmbBranch = new ComboBox { Location = new Point(150, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            inputPanel.Controls.Add(cmbBranch);
            y += 35;

            // Admission Date
            AddLabel(inputPanel, "Admission Date:", y);
            dtpAdmissionDate = new DateTimePicker { Location = new Point(150, y), Size = new Size(280, 25), Format = DateTimePickerFormat.Short };
            inputPanel.Controls.Add(dtpAdmissionDate);

            parentPanel.Controls.Add(inputPanel);

            // Panel for photo
            Panel photoPanel = new Panel { Location = new Point(500, 60), Size = new Size(200, 220), BorderStyle = BorderStyle.FixedSingle };
            Label lblPhoto = new Label { Text = "Passport Photo", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(50, 10), AutoSize = true };
            photoPanel.Controls.Add(lblPhoto);

            pictureBoxPhoto = new PictureBox { Location = new Point(10, 35), Size = new Size(180, 170), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
            photoPanel.Controls.Add(pictureBoxPhoto);

            Button btnUploadPhoto = new Button { Text = "Upload Photo", Location = new Point(10, 210), Size = new Size(180, 25) };
            btnUploadPhoto.Click += BtnUploadPhoto_Click;
            photoPanel.Controls.Add(btnUploadPhoto);

            parentPanel.Controls.Add(photoPanel);

            // Buttons
            Button btnSave = new Button { Text = "Save", Location = new Point(20, 470), Size = new Size(100, 35) };
            btnSave.Click += (s, e) => SaveStudent();
            parentPanel.Controls.Add(btnSave);

            Button btnUpdate = new Button { Text = "Update", Location = new Point(130, 470), Size = new Size(100, 35) };
            btnUpdate.Click += (s, e) => UpdateStudent();
            parentPanel.Controls.Add(btnUpdate);

            Button btnDelete = new Button { Text = "Delete", Location = new Point(240, 470), Size = new Size(100, 35) };
            btnDelete.Click += (s, e) => DeleteStudent();
            parentPanel.Controls.Add(btnDelete);

            Button btnClear = new Button { Text = "Clear", Location = new Point(350, 470), Size = new Size(100, 35) };
            btnClear.Click += (s, e) => ClearFields();
            parentPanel.Controls.Add(btnClear);

            // DataGridView for all students
            Label lblStudentList = new Label { Text = "Student List", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 520), AutoSize = true };
            parentPanel.Controls.Add(lblStudentList);

            dgvStudents = new DataGridView { Location = new Point(20, 550), Size = new Size(750, 200), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells };
            dgvStudents.DoubleClick += DgvStudents_DoubleClick;
            parentPanel.Controls.Add(dgvStudents);

            LoadStudents();
        }

        private static void AddLabel(Panel parent, string text, int y)
        {
            Label label = new Label { Text = text, Location = new Point(20, y), AutoSize = true };
            parent.Controls.Add(label);
        }

        private static void BtnUploadPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBoxPhoto.Image = Image.FromFile(ofd.FileName);
            }
        }

        private static void SaveStudent()
        {
            if (!ValidateFields())
                return;

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                byte[] photoData = GetPhotoBytes();

                string query = $@"INSERT INTO Students (FullName, DateOfBirth, Gender, Address, ContactNumber, Email, Course, Branch, AdmissionDate, Photograph)
                    VALUES ('{txtFullName.Text}', '{dtpDateOfBirth.Value.ToString("yyyy-MM-dd")}', '{cmbGender.SelectedItem}', '{txtAddress.Text}', '{txtContactNumber.Text}', 
                    '{txtEmail.Text}', '{cmbCourse.SelectedItem}', '{cmbBranch.SelectedItem}', '{dtpAdmissionDate.Value.ToString("yyyy-MM-dd")}', ";

                if (photoData != null && photoData.Length > 0)
                {
                    string photoHex = "0x" + BitConverter.ToString(photoData).Replace("-", "");
                    query += photoHex + ")";
                }
                else
                {
                    query += "NULL)";
                }

                db.ExecuteNonQuery(query);
                MessageBox.Show("Student saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void UpdateStudent()
        {
            if (currentStudentID == 0)
            {
                MessageBox.Show("Please select a student to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                string query = $@"UPDATE Students SET FullName='{txtFullName.Text}', DateOfBirth='{dtpDateOfBirth.Value.ToString("yyyy-MM-dd")}', 
                    Gender='{cmbGender.SelectedItem}', Address='{txtAddress.Text}', ContactNumber='{txtContactNumber.Text}', 
                    Email='{txtEmail.Text}', Course='{cmbCourse.SelectedItem}', Branch='{cmbBranch.SelectedItem}', 
                    AdmissionDate='{dtpAdmissionDate.Value.ToString("yyyy-MM-dd")}', UpdatedDate=GETDATE() 
                    WHERE StudentID={currentStudentID}";

                db.ExecuteNonQuery(query);
                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DeleteStudent()
        {
            if (currentStudentID == 0)
            {
                MessageBox.Show("Please select a student to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DatabaseConnection db = new DatabaseConnection();
                    db.ExecuteNonQuery($"DELETE FROM Students WHERE StudentID={currentStudentID}");
                    MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void LoadStudents()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery("SELECT StudentID, FullName, Email, ContactNumber, Course, Branch FROM Students ORDER BY StudentID DESC");
                dgvStudents.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DgvStudents_DoubleClick(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                currentStudentID = (int)dgvStudents.SelectedRows[0].Cells[0].Value;
                LoadStudentDetails(currentStudentID);
            }
        }

        private static void LoadStudentDetails(int studentID)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery($"SELECT * FROM Students WHERE StudentID={studentID}");
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtFullName.Text = row["FullName"].ToString();
                    dtpDateOfBirth.Value = Convert.ToDateTime(row["DateOfBirth"]);
                    cmbGender.SelectedItem = row["Gender"].ToString();
                    txtAddress.Text = row["Address"].ToString();
                    txtContactNumber.Text = row["ContactNumber"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    cmbCourse.SelectedItem = row["Course"].ToString();
                    cmbBranch.SelectedItem = row["Branch"].ToString();
                    dtpAdmissionDate.Value = Convert.ToDateTime(row["AdmissionDate"]);

                    if (row["Photograph"] != DBNull.Value)
                    {
                        byte[] photoData = (byte[])row["Photograph"];
                        using (MemoryStream ms = new MemoryStream(photoData))
                        {
                            pictureBoxPhoto.Image = Image.FromStream(ms);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ClearFields()
        {
            txtFullName.Clear();
            cmbGender.SelectedIndex = -1;
            txtAddress.Clear();
            txtContactNumber.Clear();
            txtEmail.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbBranch.Items.Clear();
            pictureBoxPhoto.Image = null;
            currentStudentID = 0;
        }

        private static bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter Full Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Please enter Contact Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter Email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbCourse.SelectedIndex == -1 || cmbBranch.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Course and Branch.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private static void UpdateBranches()
        {
            cmbBranch.Items.Clear();
            string course = cmbCourse.SelectedItem?.ToString();
            switch (course)
            {
                case "B.Tech":
                case "M.Tech":
                    cmbBranch.Items.AddRange(new[] { "CS", "IT", "EE", "ME", "CE", "EC" });
                    break;
                case "B.Sc":
                case "M.Sc":
                    cmbBranch.Items.AddRange(new[] { "Physics", "Chemistry", "Mathematics", "Biology" });
                    break;
                case "MBA":
                    cmbBranch.Items.AddRange(new[] { "Finance", "Marketing", "HR", "Operations" });
                    break;
                case "BCA":
                case "MCA":
                    cmbBranch.Items.AddRange(new[] { "General", "AI", "Data Science", "Web Development" });
                    break;
            }
        }

        private static byte[] GetPhotoBytes()
        {
            if (pictureBoxPhoto.Image == null)
                return null;

            using (MemoryStream ms = new MemoryStream())
            {
                pictureBoxPhoto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }
    }
}
