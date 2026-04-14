using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StudentManagementSystem.Data;

namespace StudentManagementSystem
{
    public static class PlacementCellUI
    {
        private static ComboBox cmbStudentSelect;
        private static Label lblResumeStatus;
        private static ComboBox cmbPlacementType;
        private static TextBox txtCompanies;
        private static TextBox txtDomains;
        private static DataGridView dgvApplications;
        private static int currentStudentID = 0;
        private static int currentPlacementID = 0;
        private static string resumePath = "";

        public static void CreatePlacementCellUI(Panel parentPanel)
        {
            parentPanel.Controls.Clear();

            // Title
            Label lblTitle = new Label
            {
                Text = "Placement Cell - Application Submission",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            parentPanel.Controls.Add(lblTitle);

            // Panel for placement details
            Panel placementPanel = new Panel { Location = new Point(20, 60), Size = new Size(500, 280), BorderStyle = BorderStyle.FixedSingle };

            int y = 15;

            // Student Selection
            Label lblStudentSelect = new Label { Text = "Select Student:", Location = new Point(20, y), AutoSize = true };
            placementPanel.Controls.Add(lblStudentSelect);
            cmbStudentSelect = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStudentSelect.SelectedIndexChanged += (s, e) =>
            {
                if (cmbStudentSelect.SelectedIndex >= 0)
                    currentStudentID = (int)cmbStudentSelect.SelectedValue;
            };
            placementPanel.Controls.Add(cmbStudentSelect);
            y += 40;

            // Resume Upload
            Label lblResume = new Label { Text = "Resume (PDF):", Location = new Point(20, y), AutoSize = true };
            placementPanel.Controls.Add(lblResume);

            lblResumeStatus = new Label { Text = "No file selected", Location = new Point(200, y), AutoSize = true, ForeColor = Color.Red };
            placementPanel.Controls.Add(lblResumeStatus);
            y += 30;

            Button btnUploadResume = new Button { Text = "Upload Resume", Location = new Point(200, y), Size = new Size(120, 30) };
            btnUploadResume.Click += BtnUploadResume_Click;
            placementPanel.Controls.Add(btnUploadResume);
            y += 40;

            // Placement Type
            Label lblPlacementType = new Label { Text = "Placement Type:", Location = new Point(20, y), AutoSize = true };
            placementPanel.Controls.Add(lblPlacementType);
            cmbPlacementType = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPlacementType.Items.AddRange(new[] { "Campus Placement", "Internship", "Both" });
            cmbPlacementType.SelectedIndex = 0;
            placementPanel.Controls.Add(cmbPlacementType);
            y += 35;

            // Interested Companies
            Label lblCompanies = new Label { Text = "Interested Companies:", Location = new Point(20, y), AutoSize = true };
            placementPanel.Controls.Add(lblCompanies);
            txtCompanies = new TextBox { Location = new Point(200, y), Size = new Size(280, 50), Multiline = true };
            placementPanel.Controls.Add(txtCompanies);
            y += 60;

            // Interested Domains
            Label lblDomains = new Label { Text = "Interested Domains:", Location = new Point(20, y), AutoSize = true };
            placementPanel.Controls.Add(lblDomains);
            txtDomains = new TextBox { Location = new Point(200, y), Size = new Size(280, 70), Multiline = true };
            placementPanel.Controls.Add(txtDomains);

            parentPanel.Controls.Add(placementPanel);

            // Buttons
            Button btnSubmit = new Button { Text = "Submit Application", Location = new Point(20, 350), Size = new Size(120, 35) };
            btnSubmit.Click += (s, e) => SubmitApplication();
            parentPanel.Controls.Add(btnSubmit);

            Button btnClear = new Button { Text = "Clear", Location = new Point(150, 350), Size = new Size(100, 35) };
            btnClear.Click += (s, e) => ClearFields();
            parentPanel.Controls.Add(btnClear);

            // DataGridView
            Label lblApplications = new Label { Text = "Placement Applications", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 400), AutoSize = true };
            parentPanel.Controls.Add(lblApplications);

            dgvApplications = new DataGridView { Location = new Point(20, 430), Size = new Size(750, 270), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells };
            dgvApplications.DoubleClick += DgvApplications_DoubleClick;
            parentPanel.Controls.Add(dgvApplications);

            LoadStudentComboBox();
            LoadApplications();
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

        private static void BtnUploadResume_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Title = "Select Resume (PDF)"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                resumePath = ofd.FileName;
                lblResumeStatus.Text = Path.GetFileName(ofd.FileName);
                lblResumeStatus.ForeColor = Color.Green;
            }
        }

        private static void SubmitApplication()
        {
            if (currentStudentID == 0)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(resumePath))
            {
                MessageBox.Show("Please upload a resume.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();

                // Check if application exists
                var dt = db.ExecuteQuery($"SELECT * FROM PlacementApplications WHERE StudentID={currentStudentID}");

                string query;
                if (dt.Rows.Count > 0)
                {
                    // Update
                    query = $@"UPDATE PlacementApplications SET ResumePath='{resumePath}', 
                        PlacementType='{cmbPlacementType.SelectedItem}', InterestedCompanies='{txtCompanies.Text}', 
                        InterestedDomains='{txtDomains.Text}', Status='Submitted' WHERE StudentID={currentStudentID}";
                }
                else
                {
                    // Insert
                    query = $@"INSERT INTO PlacementApplications (StudentID, ResumePath, PlacementType, InterestedCompanies, InterestedDomains, Status)
                        VALUES ({currentStudentID}, '{resumePath}', '{cmbPlacementType.SelectedItem}', '{txtCompanies.Text}', '{txtDomains.Text}', 'Submitted')";
                }

                db.ExecuteNonQuery(query);
                MessageBox.Show("Application submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting application: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void LoadApplications()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery(@"SELECT pa.PlacementID, s.FullName, pa.PlacementType, 
                    pa.InterestedCompanies, pa.InterestedDomains, pa.ApplicationDate, pa.Status 
                    FROM PlacementApplications pa 
                    JOIN Students s ON pa.StudentID = s.StudentID ORDER BY pa.PlacementID DESC");
                dgvApplications.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading applications: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DgvApplications_DoubleClick(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count > 0)
            {
                currentPlacementID = (int)dgvApplications.SelectedRows[0].Cells[0].Value;
                LoadApplicationDetails(currentPlacementID);
            }
        }

        private static void LoadApplicationDetails(int placementID)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery($"SELECT * FROM PlacementApplications WHERE PlacementID={placementID}");

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    currentStudentID = (int)row["StudentID"];
                    resumePath = row["ResumePath"].ToString();
                    lblResumeStatus.Text = Path.GetFileName(resumePath);
                    lblResumeStatus.ForeColor = Color.Green;
                    cmbPlacementType.SelectedItem = row["PlacementType"].ToString();
                    txtCompanies.Text = row["InterestedCompanies"].ToString();
                    txtDomains.Text = row["InterestedDomains"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading application details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ClearFields()
        {
            resumePath = "";
            lblResumeStatus.Text = "No file selected";
            lblResumeStatus.ForeColor = Color.Red;
            cmbPlacementType.SelectedIndex = 0;
            txtCompanies.Clear();
            txtDomains.Clear();
            currentPlacementID = 0;
        }
    }
}
