using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.Data;

namespace StudentManagementSystem
{
    public partial class MainForm : Form
    {
        private TabControl mainTabControl;
        private TabPage studentTabPage;
        private TabPage accountTabPage;
        private TabPage libraryTabPage;
        private TabPage examCellTabPage;
        private TabPage placementCellTabPage;

        public MainForm()
        {
            InitializeComponent();
            this.Text = "Student Registration and Management System";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Initialize database on first load
            DatabaseConnection.InitializeDatabase();

            CreateMainUI();
        }

        private void CreateMainUI()
        {
            // Create main TabControl
            mainTabControl = new TabControl();
            mainTabControl.Dock = DockStyle.Fill;
            mainTabControl.Font = new Font("Segoe UI", 10);

            // Create Tab Pages
            studentTabPage = new TabPage("Student");
            accountTabPage = new TabPage("Account");
            libraryTabPage = new TabPage("Library");
            examCellTabPage = new TabPage("Exam Cell");
            placementCellTabPage = new TabPage("Placement Cell");

            // Add tabs to TabControl
            mainTabControl.TabPages.Add(studentTabPage);
            mainTabControl.TabPages.Add(accountTabPage);
            mainTabControl.TabPages.Add(libraryTabPage);
            mainTabControl.TabPages.Add(examCellTabPage);
            mainTabControl.TabPages.Add(placementCellTabPage);

            // Create UI for each tab
            CreateStudentTab();
            CreateAccountTab();
            CreateLibraryTab();
            CreateExamCellTab();
            CreatePlacementCellTab();

            // Add TabControl to form
            this.Controls.Add(mainTabControl);

            // Add menu bar
            CreateMenuBar();
        }

        private void CreateMenuBar()
        {
            MenuStrip menuStrip = new MenuStrip();

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
            ToolStripMenuItem exitMenu = new ToolStripMenuItem("Exit");
            exitMenu.Click += (s, e) => this.Close();
            fileMenu.DropDownItems.Add(exitMenu);

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Help");
            ToolStripMenuItem aboutMenu = new ToolStripMenuItem("About");
            aboutMenu.Click += (s, e) =>
                MessageBox.Show("Student Registration and Management System v1.0\n\nA complete solution for managing student records, accounts, library transactions, exam results, and placement applications.", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            helpMenu.DropDownItems.Add(aboutMenu);

            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(helpMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        private void CreateStudentTab()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };
            StudentUI.CreateStudentUI(panel);
            studentTabPage.Controls.Add(panel);
        }

        private void CreateAccountTab()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };
            AccountUI.CreateAccountUI(panel);
            accountTabPage.Controls.Add(panel);
        }

        private void CreateLibraryTab()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };
            LibraryUI.CreateLibraryUI(panel);
            libraryTabPage.Controls.Add(panel);
        }

        private void CreateExamCellTab()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };
            ExamCellUI.CreateExamCellUI(panel);
            examCellTabPage.Controls.Add(panel);
        }

        private void CreatePlacementCellTab()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };
            PlacementCellUI.CreatePlacementCellUI(panel);
            placementCellTabPage.Controls.Add(panel);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}
