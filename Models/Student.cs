using System;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Course { get; set; }
        public string Branch { get; set; }
        public DateTime AdmissionDate { get; set; }
        public byte[] Photograph { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }

    public class Account
    {
        public int AccountID { get; set; }
        public int StudentID { get; set; }
        public decimal TotalFees { get; set; }
        public decimal FeesPaid { get; set; }
        public decimal PendingFees { get; set; }
        public decimal ScholarshipAmount { get; set; }
        public decimal FineAmount { get; set; }
        public string FineReason { get; set; }
    }

    public class LibraryTransaction
    {
        public int TransactionID { get; set; }
        public int StudentID { get; set; }
        public string BookName { get; set; }
        public string BookISBN { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
    }

    public class ExamResult
    {
        public int ResultID { get; set; }
        public int StudentID { get; set; }
        public int Semester { get; set; }
        public string SubjectName { get; set; }
        public decimal Marks { get; set; }
        public string Grade { get; set; }
        public decimal SGPA { get; set; }
        public decimal CGPA { get; set; }
    }

    public class PlacementApplication
    {
        public int PlacementID { get; set; }
        public int StudentID { get; set; }
        public string ResumePath { get; set; }
        public string PlacementType { get; set; }
        public string InterestedCompanies { get; set; }
        public string InterestedDomains { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string Status { get; set; }
    }
}
