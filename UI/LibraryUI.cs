using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.Data;

namespace StudentManagementSystem
{
    public static class LibraryUI
    {
        private static ComboBox cmbStudentSelect;
        private static TextBox txtBookName;
        private static TextBox txtBookISBN;
        private static DateTimePicker dtpIssueDate;
        private static DateTimePicker dtpReturnDate;
        private static ComboBox cmbStatus;
        private static DataGridView dgvLibraryTransactions;
        private static int currentStudentID = 0;
        private static int currentTransactionID = 0;

        public static void CreateLibraryUI(Panel parentPanel)
        {
            parentPanel.Controls.Clear();

            // Title
            Label lblTitle = new Label
            {
                Text = "Library Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            parentPanel.Controls.Add(lblTitle);

            // Panel for transaction details
            Panel transactionPanel = new Panel { Location = new Point(20, 60), Size = new Size(500, 250), BorderStyle = BorderStyle.FixedSingle };

            int y = 15;

            // Student Selection
            Label lblStudentSelect = new Label { Text = "Select Student:", Location = new Point(20, y), AutoSize = true };
            transactionPanel.Controls.Add(lblStudentSelect);
            cmbStudentSelect = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStudentSelect.SelectedIndexChanged += (s, e) => { currentStudentID = (int)cmbStudentSelect.SelectedValue; };
            transactionPanel.Controls.Add(cmbStudentSelect);
            y += 40;

            // Book Name
            Label lblBookName = new Label { Text = "Book Name:", Location = new Point(20, y), AutoSize = true };
            transactionPanel.Controls.Add(lblBookName);
            txtBookName = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            transactionPanel.Controls.Add(txtBookName);
            y += 35;

            // Book ISBN
            Label lblBookISBN = new Label { Text = "Book ISBN:", Location = new Point(20, y), AutoSize = true };
            transactionPanel.Controls.Add(lblBookISBN);
            txtBookISBN = new TextBox { Location = new Point(200, y), Size = new Size(280, 25) };
            transactionPanel.Controls.Add(txtBookISBN);
            y += 35;

            // Issue Date
            Label lblIssueDate = new Label { Text = "Issue Date:", Location = new Point(20, y), AutoSize = true };
            transactionPanel.Controls.Add(lblIssueDate);
            dtpIssueDate = new DateTimePicker { Location = new Point(200, y), Size = new Size(280, 25), Format = DateTimePickerFormat.Short };
            transactionPanel.Controls.Add(dtpIssueDate);
            y += 35;

            // Return Date
            Label lblReturnDate = new Label { Text = "Return Date:", Location = new Point(20, y), AutoSize = true };
            transactionPanel.Controls.Add(lblReturnDate);
            dtpReturnDate = new DateTimePicker { Location = new Point(200, y), Size = new Size(280, 25), Format = DateTimePickerFormat.Short };
            transactionPanel.Controls.Add(dtpReturnDate);
            y += 35;

            // Status
            Label lblStatus = new Label { Text = "Status:", Location = new Point(20, y), AutoSize = true };
            transactionPanel.Controls.Add(lblStatus);
            cmbStatus = new ComboBox { Location = new Point(200, y), Size = new Size(280, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Issued", "Returned", "Lost", "Damaged" });
            cmbStatus.SelectedIndex = 0;
            transactionPanel.Controls.Add(cmbStatus);

            parentPanel.Controls.Add(transactionPanel);

            // Buttons
            Button btnIssue = new Button { Text = "Issue Book", Location = new Point(20, 320), Size = new Size(100, 35) };
            btnIssue.Click += (s, e) => IssueBook();
            parentPanel.Controls.Add(btnIssue);

            Button btnReturn = new Button { Text = "Return Book", Location = new Point(130, 320), Size = new Size(100, 35) };
            btnReturn.Click += (s, e) => ReturnBook();
            parentPanel.Controls.Add(btnReturn);

            Button btnClear = new Button { Text = "Clear", Location = new Point(240, 320), Size = new Size(100, 35) };
            btnClear.Click += (s, e) => ClearFields();
            parentPanel.Controls.Add(btnClear);

            // DataGridView
            Label lblTransactionHistory = new Label { Text = "Library Transaction History", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(20, 370), AutoSize = true };
            parentPanel.Controls.Add(lblTransactionHistory);

            dgvLibraryTransactions = new DataGridView { Location = new Point(20, 400), Size = new Size(750, 300), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells };
            dgvLibraryTransactions.DoubleClick += DgvLibraryTransactions_DoubleClick;
            parentPanel.Controls.Add(dgvLibraryTransactions);

            LoadStudentComboBox();
            LoadTransactions();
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

        private static void IssueBook()
        {
            if (currentStudentID == 0)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBookName.Text))
            {
                MessageBox.Show("Please enter book name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                string query = $@"INSERT INTO LibraryTransactions (StudentID, BookName, BookISBN, IssueDate, Status)
                    VALUES ({currentStudentID}, '{txtBookName.Text}', '{txtBookISBN.Text}', '{dtpIssueDate.Value.ToString("yyyy-MM-dd")}', 'Issued')";

                db.ExecuteNonQuery(query);
                MessageBox.Show("Book issued successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error issuing book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ReturnBook()
        {
            if (currentTransactionID == 0)
            {
                MessageBox.Show("Please select a transaction to return.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                string query = $@"UPDATE LibraryTransactions SET ReturnDate='{dtpReturnDate.Value.ToString("yyyy-MM-dd")}', 
                    Status='{cmbStatus.SelectedItem}' WHERE TransactionID={currentTransactionID}";

                db.ExecuteNonQuery(query);
                MessageBox.Show("Book return recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recording return: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void LoadTransactions()
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery(@"SELECT lt.TransactionID, s.FullName, lt.BookName, lt.BookISBN, 
                    lt.IssueDate, lt.ReturnDate, lt.Status FROM LibraryTransactions lt 
                    JOIN Students s ON lt.StudentID = s.StudentID ORDER BY lt.TransactionID DESC");
                dgvLibraryTransactions.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DgvLibraryTransactions_DoubleClick(object sender, EventArgs e)
        {
            if (dgvLibraryTransactions.SelectedRows.Count > 0)
            {
                currentTransactionID = (int)dgvLibraryTransactions.SelectedRows[0].Cells[0].Value;
                LoadTransactionDetails(currentTransactionID);
            }
        }

        private static void LoadTransactionDetails(int transactionID)
        {
            try
            {
                DatabaseConnection db = new DatabaseConnection();
                var dt = db.ExecuteQuery($"SELECT * FROM LibraryTransactions WHERE TransactionID={transactionID}");

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtBookName.Text = row["BookName"].ToString();
                    txtBookISBN.Text = row["BookISBN"].ToString();
                    dtpIssueDate.Value = Convert.ToDateTime(row["IssueDate"]);
                    if (row["ReturnDate"] != DBNull.Value)
                        dtpReturnDate.Value = Convert.ToDateTime(row["ReturnDate"]);
                    cmbStatus.SelectedItem = row["Status"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ClearFields()
        {
            txtBookName.Clear();
            txtBookISBN.Clear();
            cmbStatus.SelectedIndex = 0;
            currentTransactionID = 0;
        }
    }
}
