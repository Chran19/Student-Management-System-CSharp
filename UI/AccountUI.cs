using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.Data;

namespace StudentManagementSystem
{
    public static class AccountUI
    {
        private static ComboBox cmbStudentSelect;
        private static TextBox txtTotalFees;
        private static TextBox txtFeesPaid;
        private static Label lblPendingFees;
        private static TextBox txtScholarship;
        private static TextBox txtFineAmount;
        private static TextBox txtFineReason;
        private static DataGridView dgvAccounts;
        private static int currentStudentID = 0;

        public static void CreateAccountUI(Panel parentPanel)
        {
            parentPanel.Controls.Clear();

            // Title
            Label lblTitle = new Label
            {
                Text = "Account Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            parentPanel.Controls.Add(lblTitle);

            // Panel for account details
            Panel accountPanel = new Panel { Location = new Point(20, 60), Size = new Size(500, 350), BorderStyle = BorderStyle.FixedSingle };

            int y = 15;

            // Student Selection
            Label lblStudentSelect = new Label { Text = "Select Student:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblStudentSelect);
            cmbStudentSelect = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStudentSelect.SelectedIndexChanged += (s, e) => LoadAccountDetails();
            accountPanel.Controls.Add(cmbStudentSelect);
            y += 40;

            // Total Fees
            Label lblTotalFees = new Label { Text = "Total Fees:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblTotalFees);
            txtTotalFees = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            accountPanel.Controls.Add(txtTotalFees);
            y += 35;

            // Fees Paid
            Label lblFeesPaid = new Label { Text = "Fees Paid:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblFeesPaid);
            txtFeesPaid = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            txtFeesPaid.TextChanged += (s, e) => UpdatePendingFees();
            accountPanel.Controls.Add(txtFeesPaid);
            y += 35;

            // Pending Fees
            Label lblPendingFeesLabel = new Label { Text = "Pending Fees:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblPendingFeesLabel);
            lblPendingFees = new Label { Text = "0.00", Location = new Point(200, y), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Red };
            accountPanel.Controls.Add(lblPendingFees);
            y += 35;

            // Scholarship
            Label lblScholarship = new Label { Text = "Scholarship:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblScholarship);
            txtScholarship = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            accountPanel.Controls.Add(txtScholarship);
            y += 35;

            // Fine Amount
            Label lblFineAmount = new Label { Text = "Fine Amount:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblFineAmount);
            txtFineAmount = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            accountPanel.Controls.Add(txtFineAmount);
            y += 35;

            // Fine Reason
            Label lblFineReason = new Label { Text = "Fine Reason:", Location = new Point(20, y), AutoSize = true };
            accountPanel.Controls.Add(lblFineReason);
            txtFineReason = new TextBox { Location = new Point(200, y), Size = new Size(280, 70), Multiline = true };
            accountPanel.Controls.Add(txtFineReason);

            parentPanel.Controls.Add(accountPanel);

            // Buttons
            Button btnSave = new Button { Text = "Save", Location = new Point(20, 420), Size = new Size(100, 35) };
            btnSave.Click += (s, e) => SaveAccount();
            parentPanel.Controls.Add(btnSave);

            Button btnClear = new Button { Text = "Clear", Location = new Point(130, 420), Size = new Size(100, 35) };
            btnClear.Click += (s, e) => ClearFields();
            parentPanel.Controls.Add(btnClear);

            // DataGridView
            Label lblAccountList = new Label { Text = "Account Records", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 470), AutoSize = true };
            parentPanel.Controls.Add(lblAccountList);

            dgvAccounts = new DataGridView { Location = new Point(20, 500), Size = new Size(750, 200), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells };
            parentPanel.Controls.Add(dgvAccounts);

            LoadStudentComboBox();
            LoadAccounts();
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

        private static void LoadAccountDetails()
        {
            if (cmbStudentSelect.SelectedIndex == -1)
                return;

            currentStudentID = (int)cmbStudentSelect.SelectedValue;

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery($"SELECT * FROM Accounts WHERE StudentID={currentStudentID}");

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtTotalFees.Text = row["TotalFees"].ToString();
                    txtFeesPaid.Text = row["FeesPaid"].ToString();
                    txtScholarship.Text = row["ScholarshipAmount"].ToString();
                    txtFineAmount.Text = row["FineAmount"].ToString();
                    txtFineReason.Text = row["FineReason"].ToString();
                    UpdatePendingFees();
                }
                else
                {
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading account details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void UpdatePendingFees()
        {
            try
            {
                decimal total = decimal.Parse(txtTotalFees.Text == "" ? "0" : txtTotalFees.Text);
                decimal paid = decimal.Parse(txtFeesPaid.Text == "" ? "0" : txtFeesPaid.Text);
                decimal pending = total - paid;
                lblPendingFees.Text = pending.ToString("F2");
            }
            catch
            {
                lblPendingFees.Text = "0.00";
            }
        }

        private static void SaveAccount()
        {
            if (currentStudentID == 0)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                decimal total = decimal.Parse(txtTotalFees.Text == "" ? "0" : txtTotalFees.Text);
                decimal paid = decimal.Parse(txtFeesPaid.Text == "" ? "0" : txtFeesPaid.Text);
                decimal pending = total - paid;
                decimal scholarship = decimal.Parse(txtScholarship.Text == "" ? "0" : txtScholarship.Text);
                decimal fine = decimal.Parse(txtFineAmount.Text == "" ? "0" : txtFineAmount.Text);

                // Check if account exists
                var dt = db.ExecuteQuery($"SELECT * FROM Accounts WHERE StudentID={currentStudentID}");

                if (dt.Rows.Count > 0)
                {
                    // Update
                    string query = $@"UPDATE Accounts SET TotalFees={total}, FeesPaid={paid}, PendingFees={pending}, 
                        ScholarshipAmount={scholarship}, FineAmount={fine}, FineReason='{txtFineReason.Text}', UpdatedDate=GETDATE() 
                        WHERE StudentID={currentStudentID}";
                    db.ExecuteNonQuery(query);
                }
                else
                {
                    // Insert
                    string query = $@"INSERT INTO Accounts (StudentID, TotalFees, FeesPaid, PendingFees, ScholarshipAmount, FineAmount, FineReason)
                        VALUES ({currentStudentID}, {total}, {paid}, {pending}, {scholarship}, {fine}, '{txtFineReason.Text}')";
                    db.ExecuteNonQuery(query);
                }

                MessageBox.Show("Account saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void LoadAccounts()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery(@"SELECT a.AccountID, s.StudentID, s.FullName, a.TotalFees, a.FeesPaid, a.PendingFees, 
                    a.ScholarshipAmount, a.FineAmount FROM Accounts a JOIN Students s ON a.StudentID = s.StudentID ORDER BY a.AccountID DESC");
                dgvAccounts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading accounts: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ClearFields()
        {
            txtTotalFees.Clear();
            txtFeesPaid.Clear();
            txtScholarship.Clear();
            txtFineAmount.Clear();
            txtFineReason.Clear();
            lblPendingFees.Text = "0.00";
            currentStudentID = 0;
        }
    }
}
