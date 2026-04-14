using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.Data;

namespace StudentManagementSystem
{
    public static class ExamCellUI
    {
        private static ComboBox cmbStudentSelect;
        private static ComboBox cmbSemester;
        private static TextBox txtSubjectName;
        private static TextBox txtMarks;
        private static TextBox txtGrade;
        private static TextBox txtSGPA;
        private static TextBox txtCGPA;
        private static DataGridView dgvResults;
        private static int currentStudentID = 0;
        private static int currentResultID = 0;

        public static void CreateExamCellUI(Panel parentPanel)
        {
            parentPanel.Controls.Clear();

            // Title
            Label lblTitle = new Label
            {
                Text = "Exam Cell - Academic Results",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            parentPanel.Controls.Add(lblTitle);

            // Panel for result details
            Panel resultPanel = new Panel { Location = new Point(20, 60), Size = new Size(500, 290), BorderStyle = BorderStyle.FixedSingle };

            int y = 15;

            // Student Selection
            Label lblStudentSelect = new Label { Text = "Select Student:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblStudentSelect);
            cmbStudentSelect = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStudentSelect.SelectedIndexChanged += (s, e) => LoadStudentResults();
            resultPanel.Controls.Add(cmbStudentSelect);
            y += 40;

            // Semester
            Label lblSemester = new Label { Text = "Semester:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblSemester);
            cmbSemester = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            for (int i = 1; i <= 8; i++)
                cmbSemester.Items.Add($"Semester {i}");
            cmbSemester.SelectedIndex = 0;
            resultPanel.Controls.Add(cmbSemester);
            y += 35;

            // Subject Name
            Label lblSubjectName = new Label { Text = "Subject Name:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblSubjectName);
            txtSubjectName = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            resultPanel.Controls.Add(txtSubjectName);
            y += 35;

            // Marks
            Label lblMarks = new Label { Text = "Marks:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblMarks);
            txtMarks = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            txtMarks.TextChanged += (s, e) => CalculateGrade();
            resultPanel.Controls.Add(txtMarks);
            y += 35;

            // Grade
            Label lblGrade = new Label { Text = "Grade:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblGrade);
            txtGrade = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            resultPanel.Controls.Add(txtGrade);
            y += 35;

            // SGPA
            Label lblSGPA = new Label { Text = "SGPA:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblSGPA);
            txtSGPA = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            resultPanel.Controls.Add(txtSGPA);
            y += 35;

            // CGPA
            Label lblCGPA = new Label { Text = "CGPA:", Location = new Point(20, y), AutoSize = true };
            resultPanel.Controls.Add(lblCGPA);
            txtCGPA = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            resultPanel.Controls.Add(txtCGPA);

            parentPanel.Controls.Add(resultPanel);

            // Buttons
            Button btnSave = new Button { Text = "Save Result", Location = new Point(20, 360), Size = new Size(100, 35) };
            btnSave.Click += (s, e) => SaveResult();
            parentPanel.Controls.Add(btnSave);

            Button btnUpdate = new Button { Text = "Update", Location = new Point(130, 360), Size = new Size(100, 35) };
            btnUpdate.Click += (s, e) => UpdateResult();
            parentPanel.Controls.Add(btnUpdate);

            Button btnClear = new Button { Text = "Clear", Location = new Point(240, 360), Size = new Size(100, 35) };
            btnClear.Click += (s, e) => ClearFields();
            parentPanel.Controls.Add(btnClear);

            // DataGridView
            Label lblResultList = new Label { Text = "Student Results", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 410), AutoSize = true };
            parentPanel.Controls.Add(lblResultList);

            dgvResults = new DataGridView { Location = new Point(20, 440), Size = new Size(750, 250), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells };
            dgvResults.DoubleClick += DgvResults_DoubleClick;
            parentPanel.Controls.Add(dgvResults);

            LoadStudentComboBox();
            LoadAllResults();
        }

        private static void LoadStudentComboBox()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery("SELECT StudentID, FullName FROM Students ORDER BY FullName");
                cmbStudentSelect.DataSource = dt;
                cmbStudentSelect.DisplayMember = "FullName";
                cmbStudentSelect.ValueMember = "StudentID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void LoadStudentResults()
        {
            if (cmbStudentSelect.SelectedIndex == -1)
                return;

            currentStudentID = (int)cmbStudentSelect.SelectedValue;
            LoadAllResults();
        }

        private static void CalculateGrade()
        {
            try
            {
                int marks = int.Parse(txtMarks.Text == "" ? "0" : txtMarks.Text);
                string grade = marks >= 90 ? "A+" : marks >= 80 ? "A" : marks >= 70 ? "B" : marks >= 60 ? "C" : marks >= 50 ? "D" : "F";
                txtGrade.Text = grade;
            }
            catch
            {
                txtGrade.Text = "";
            }
        }

        private static void SaveResult()
        {
            if (currentStudentID == 0)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubjectName.Text))
            {
                MessageBox.Show("Please enter subject name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                int semester = int.Parse(cmbSemester.SelectedItem.ToString().Replace("Semester ", ""));
                decimal marks = decimal.Parse(txtMarks.Text == "" ? "0" : txtMarks.Text);
                decimal sgpa = decimal.Parse(txtSGPA.Text == "" ? "0" : txtSGPA.Text);
                decimal cgpa = decimal.Parse(txtCGPA.Text == "" ? "0" : txtCGPA.Text);

                string query = $@"INSERT INTO ExamResults (StudentID, Semester, SubjectName, Marks, Grade, SGPA, CGPA)
                    VALUES ({currentStudentID}, {semester}, '{txtSubjectName.Text}', {marks}, '{txtGrade.Text}', {sgpa}, {cgpa})";

                db.ExecuteNonQuery(query);
                MessageBox.Show("Result saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAllResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving result: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void UpdateResult()
        {
            if (currentResultID == 0)
            {
                MessageBox.Show("Please select a result to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                int semester = int.Parse(cmbSemester.SelectedItem.ToString().Replace("Semester ", ""));
                decimal marks = decimal.Parse(txtMarks.Text == "" ? "0" : txtMarks.Text);
                decimal sgpa = decimal.Parse(txtSGPA.Text == "" ? "0" : txtSGPA.Text);
                decimal cgpa = decimal.Parse(txtCGPA.Text == "" ? "0" : txtCGPA.Text);

                string query = $@"UPDATE ExamResults SET Semester={semester}, SubjectName='{txtSubjectName.Text}', 
                    Marks={marks}, Grade='{txtGrade.Text}', SGPA={sgpa}, CGPA={cgpa} WHERE ResultID={currentResultID}";

                db.ExecuteNonQuery(query);
                MessageBox.Show("Result updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAllResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating result: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void LoadAllResults()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery(@"SELECT er.ResultID, s.FullName, er.Semester, er.SubjectName, 
                    er.Marks, er.Grade, er.SGPA, er.CGPA FROM ExamResults er 
                    JOIN Students s ON er.StudentID = s.StudentID ORDER BY er.ResultID DESC");
                dgvResults.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading results: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DgvResults_DoubleClick(object sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count > 0)
            {
                currentResultID = (int)dgvResults.SelectedRows[0].Cells[0].Value;
                LoadResultDetails(currentResultID);
            }
        }

        private static void LoadResultDetails(int resultID)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery($"SELECT * FROM ExamResults WHERE ResultID={resultID}");

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    currentStudentID = (int)row["StudentID"];
                    cmbSemester.SelectedItem = $"Semester {row["Semester"]}";
                    txtSubjectName.Text = row["SubjectName"].ToString();
                    txtMarks.Text = row["Marks"].ToString();
                    txtGrade.Text = row["Grade"].ToString();
                    txtSGPA.Text = row["SGPA"].ToString();
                    txtCGPA.Text = row["CGPA"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading result details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ClearFields()
        {
            txtSubjectName.Clear();
            txtMarks.Clear();
            txtGrade.Clear();
            txtSGPA.Clear();
            txtCGPA.Clear();
            cmbSemester.SelectedIndex = 0;
            currentResultID = 0;
        }
    }
}
