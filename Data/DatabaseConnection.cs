using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem.Data
{
    public class DatabaseConnection
    {
        private string _connectionString;

        public DatabaseConnection()
        {
            _connectionString = ConfigurationManager.AppSettings["ConnectionString"] ??
                "Server=localhost;Database=StudentManagementDB;Integrated Security=true;";
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public DataTable ExecuteQuery(string query)
        {
            try
            {
                SqlConnection conn = GetConnection();
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public int ExecuteNonQuery(string query)
        {
            try
            {
                SqlConnection conn = GetConnection();
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing command: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public object ExecuteScalar(string query)
        {
            try
            {
                SqlConnection conn = GetConnection();
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing scalar query: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static void InitializeDatabase()
        {
            try
            {
                string createDatabaseQuery = @"
                    IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'StudentManagementDB')
                    BEGIN
                        CREATE DATABASE StudentManagementDB;
                    END";

                string createTablesQuery = @"
                    USE StudentManagementDB;

                    -- Students Table
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Students')
                    BEGIN
                        CREATE TABLE Students (
                            StudentID INT PRIMARY KEY IDENTITY(1,1),
                            FullName NVARCHAR(100) NOT NULL,
                            DateOfBirth DATE,
                            Gender NVARCHAR(20),
                            Address NVARCHAR(MAX),
                            ContactNumber NVARCHAR(15),
                            Email NVARCHAR(100),
                            Course NVARCHAR(100),
                            Branch NVARCHAR(100),
                            AdmissionDate DATE,
                            Photograph VARBINARY(MAX),
                            CreatedDate DATETIME DEFAULT GETDATE(),
                            UpdatedDate DATETIME DEFAULT GETDATE()
                        );
                    END

                    -- Accounts Table
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Accounts')
                    BEGIN
                        CREATE TABLE Accounts (
                            AccountID INT PRIMARY KEY IDENTITY(1,1),
                            StudentID INT NOT NULL,
                            TotalFees DECIMAL(10,2),
                            FeesPaid DECIMAL(10,2),
                            PendingFees DECIMAL(10,2),
                            ScholarshipAmount DECIMAL(10,2),
                            FineAmount DECIMAL(10,2),
                            FineReason NVARCHAR(MAX),
                            UpdatedDate DATETIME DEFAULT GETDATE(),
                            FOREIGN KEY (StudentID) REFERENCES Students(StudentID)
                        );
                    END

                    -- Library Transactions Table
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LibraryTransactions')
                    BEGIN
                        CREATE TABLE LibraryTransactions (
                            TransactionID INT PRIMARY KEY IDENTITY(1,1),
                            StudentID INT NOT NULL,
                            BookName NVARCHAR(255) NOT NULL,
                            BookISBN NVARCHAR(20),
                            IssueDate DATE NOT NULL,
                            ReturnDate DATE,
                            Status NVARCHAR(20) DEFAULT 'Issued',
                            CreatedDate DATETIME DEFAULT GETDATE(),
                            FOREIGN KEY (StudentID) REFERENCES Students(StudentID)
                        );
                    END

                    -- Exam Results Table
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ExamResults')
                    BEGIN
                        CREATE TABLE ExamResults (
                            ResultID INT PRIMARY KEY IDENTITY(1,1),
                            StudentID INT NOT NULL,
                            Semester INT NOT NULL,
                            SubjectName NVARCHAR(100) NOT NULL,
                            Marks DECIMAL(5,2),
                            Grade NVARCHAR(5),
                            SGPA DECIMAL(5,2),
                            CGPA DECIMAL(5,2),
                            CreatedDate DATETIME DEFAULT GETDATE(),
                            FOREIGN KEY (StudentID) REFERENCES Students(StudentID)
                        );
                    END

                    -- Placement Applications Table
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PlacementApplications')
                    BEGIN
                        CREATE TABLE PlacementApplications (
                            PlacementID INT PRIMARY KEY IDENTITY(1,1),
                            StudentID INT NOT NULL,
                            ResumePath NVARCHAR(MAX),
                            PlacementType NVARCHAR(50),
                            InterestedCompanies NVARCHAR(MAX),
                            InterestedDomains NVARCHAR(MAX),
                            ApplicationDate DATETIME DEFAULT GETDATE(),
                            Status NVARCHAR(20),
                            FOREIGN KEY (StudentID) REFERENCES Students(StudentID)
                        );
                    END";

                SqlConnection conn = new SqlConnection("Server=localhost;Integrated Security=true;");
                conn.Open();

                SqlCommand cmd = new SqlCommand(createDatabaseQuery, conn);
                cmd.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand(createTablesQuery, conn);
                cmd2.ExecuteNonQuery();

                conn.Close();
                MessageBox.Show("Database initialized successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
