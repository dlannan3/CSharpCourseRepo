
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Module7IntroductoryLinq
{
    public partial class Form1 : Form
    {
        private List<Student> students = new List<Student>();

        public Form1()
        {
            InitializeComponent();

            nudMinimumGpa.Minimum = 0;
            nudMinimumGpa.Maximum = 4;
            nudMinimumGpa.DecimalPlaces = 2;
            nudMinimumGpa.Increment = 0.1m;

            btnShowAll.Click += btnShowAll_Click;
            btnFilterProgram.Click += btnFilterProgram_Click;
            btnFilterGpa.Click += btnFilterGpa_Click;
            btnSearch.Click += btnSearch_Click;
            btnSortName.Click += btnSortName_Click;
            btnSortGpa.Click += btnSortGpa_Click;
            btnSummary.Click += btnSummary_Click;
            btnCombinedQuery.Click += btnCombinedQuery_Click;

            LoadSampleStudents();

            LoadPrograms();

            ShowAllStudents();
        }


        private void LoadSampleStudents()
        {
            students.AddRange(new List<Student>
            {
                new Student
                {
                    StudentId = 1001,
                    FirstName = "Jerimiah",
                    LastName = "Lee",
                    ProgramName = "Software Development",
                    GPA = 3.70
                },

                new Student
                {
                    StudentId = 1002,
                    FirstName = "Taylor",
                    LastName = "Swift",
                    ProgramName = "Cybersecurity",
                    GPA = 3.90
                },

                new Student
                {
                    StudentId = 1003,
                    FirstName = "Mike",
                    LastName = "Bailey",
                    ProgramName = "Cybersecurity",
                    GPA = 3.60
                },

                new Student
                {
                    StudentId = 1004,
                    FirstName = "Casey",
                    LastName = "Haase",
                    ProgramName = "Software Development",
                    GPA = 2.35
                },

                new Student
                {
                    StudentId = 1005,
                    FirstName = "Morgan",
                    LastName = "Johnson",
                    ProgramName = "Software Development",
                    GPA = 3.95
                },

                new Student
                {
                    StudentId = 1006,
                    FirstName = "Manny",
                    LastName = "Scott",
                    ProgramName = "Information Technology",
                    GPA = 3.85
                },

                new Student
                {
                    StudentId = 1007,
                    FirstName = "Jamie",
                    LastName = "Johnson",
                    ProgramName = "Cybersecurity",
                    GPA = 3.35
                },

                new Student
                {
                    StudentId = 1008,
                    FirstName = "Cameron",
                    LastName = "Sanaa",
                    ProgramName = "Cybersecurity",
                    GPA = 3.95
                },

                new Student
                {
                    StudentId = 1009,
                    FirstName = "Ashley",
                    LastName = "Rullman",
                    ProgramName = "Software Development",
                    GPA = 2.45
                },

                new Student
                {
                    StudentId = 1010,
                    FirstName = "Daniel",
                    LastName = "Martinez",
                    ProgramName = "Cybersecurity",
                    GPA = 3.95
                }
            });
        }

        private void LoadPrograms()
        {
            cboProgram.Items.Clear();

            var programs = students
                .Select(student => student.ProgramName)
                .Distinct()
                .OrderBy(program => program)
                .ToList();

            cboProgram.Items.AddRange(programs.ToArray());

            if (cboProgram.Items.Count > 0)
            {
                cboProgram.SelectedIndex = 0;
            }
        }


        private void DisplayStudents(List<Student> records)
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = records;

            lblResults.Text = records.Count == 0
                ? "No student records found."
                : $"Results: {records.Count} student(s).";
        }

        private void ShowAllStudents()
        {
            DisplayStudents(students);
        }


        private void FilterByProgram()
        {
            if (cboProgram.SelectedItem == null)
            {
                MessageBox.Show("Please select a program.");
                return;
            }

            string selectedProgram = cboProgram.SelectedItem.ToString()!;

            var results = students
                .Where(student =>
                    string.Equals(
                        student.ProgramName,
                        selectedProgram,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            DisplayStudents(results);
        }


        private void FilterByGpa()
        {
            double minimumGpa = (double)nudMinimumGpa.Value;

            if (minimumGpa < 0 || minimumGpa > 4)
            {
                MessageBox.Show("GPA must be between 0.0 and 4.0.");
                return;
            }

            var results = students
                .Where(student => student.GPA >= minimumGpa)
                .ToList();

            DisplayStudents(results);
        }


        private void SearchStudents()
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter a student ID or name.");
                return;
            }

            if (int.TryParse(searchText, out int studentId))
            {
                Student? result = students
                    .FirstOrDefault(student =>
                        student.StudentId == studentId);

                if (result != null)
                {
                    DisplayStudents(new List<Student> { result });
                }
                else
                {
                    DisplayStudents(new List<Student>());
                }

                return;
            }

            var results = students
                .Where(student =>
                    student.FirstName.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    student.LastName.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            DisplayStudents(results);
        }


        private void SortByName()
        {
            var results = students
                .OrderBy(student => student.LastName)
                .ThenBy(student => student.FirstName)
                .ToList();

            DisplayStudents(results);
        }


        private void SortByGpa()
        {
            var results = students
                .OrderByDescending(student => student.GPA)
                .ToList();

            DisplayStudents(results);

            Student? topStudent = results.FirstOrDefault();

            if (topStudent != null)
            {
                lblResults.Text =
                    $"Highest GPA: {topStudent.FirstName} " +
                    $"{topStudent.LastName} ({topStudent.GPA:F2})";
            }
        }


        private void RunCombinedQuery()
        {
            if (cboProgram.SelectedItem == null)
            {
                MessageBox.Show("Please select a program.");
                return;
            }

            string selectedProgram = cboProgram.SelectedItem.ToString()!;
            double minimumGpa = (double)nudMinimumGpa.Value;

            var results = students
                .Where(student =>
                    string.Equals(
                        student.ProgramName,
                        selectedProgram,
                        StringComparison.OrdinalIgnoreCase)
                    &&
                    student.GPA >= minimumGpa)
                .OrderByDescending(student => student.GPA)
                .ToList();

            DisplayStudents(results);
        }


        private void DisplaySummary()
        {
            if (students.Count == 0)
            {
                lblResults.Text = "No student records are available.";
                return;
            }

            int totalStudents = students.Count();

            double averageGpa = students.Average(student => student.GPA);

            double highestGpa = students.Max(student => student.GPA);

            double lowestGpa = students.Min(student => student.GPA);

            int studentsAboveThree = students.Count(
                student => student.GPA >= 3.0);

            lblResults.Text =
                $"Total Students: {totalStudents}\n" +
                $"Average GPA: {averageGpa:F2}\n" +
                $"Highest GPA: {highestGpa:F2}\n" +
                $"Lowest GPA: {lowestGpa:F2}\n" +
                $"Students with GPA >= 3.0: {studentsAboveThree}";
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            ShowAllStudents();
        }

        private void btnFilterProgram_Click(object? sender, EventArgs e)
        {
            FilterByProgram();
        }

        private void btnFilterGpa_Click(object? sender, EventArgs e)
        {
            FilterByGpa();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            SearchStudents();
        }

        private void btnSortName_Click(object? sender, EventArgs e)
        {
            SortByName();
        }

        private void btnSortGpa_Click(object? sender, EventArgs e)
        {
            SortByGpa();
        }

        private void btnSummary_Click(object? sender, EventArgs e)
        {
            DisplaySummary();
        }

        private void btnCombinedQuery_Click(object? sender, EventArgs e)
        {
            RunCombinedQuery();
        }
    }
}
