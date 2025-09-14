using System.Windows.Forms;
using static Assignment3._3._2.Form1.Student;

namespace Assignment3._3._2
{
    public partial class Form1 : Form
    {
        List<Student> studentList = new List<Student>();
        public Form1()
        {
            InitializeComponent();

            // Initialize the student list and bind it to the DataGridView
            studentList = GetStudentList();
            dataGridView1.DataSource = studentList;

            // Set up ComboBoxes for Grade and MonthOfAdmission enums
            gradeComboBox.DataSource = Enum.GetValues(typeof(Grade));
            monthComboBox.DataSource = Enum.GetValues(typeof(MonthOfAdmission));
        }

        public static List<Student> GetStudentList()
        {
            List<Student> stuList = new List<Student>();
            stuList.Add(new Student(1, "John", "Smith", "1234 Normal St.",
                Student.Grade.A, Student.MonthOfAdmission.April));

            stuList.Add(new Student(2, "Jane", "Doe", "8635 Bland Ln.",
                Student.Grade.A, Student.MonthOfAdmission.March));

            return stuList;
        }

        public class Student
        {
            public int StudentID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Address { get; set; }
            public Grade StudentGrade { get; set; }
            public MonthOfAdmission AdmissionMonth { get; set; }
            public enum Grade
            {
                A,
                B,
                C,
                D,
                F
            }
            public enum MonthOfAdmission
            {
                January,
                February,
                March,
                April,
                May,
                June,
                July,
                August,
                September,
                October,
                November,
                December
            }
            public Student(int studentId, string firstName, string lastName, string address, Grade grade, MonthOfAdmission month)
            {
                StudentID = studentId;
                FirstName = firstName;
                LastName = lastName;
                Address = address;
                StudentGrade = grade;
                AdmissionMonth = month;
            }
        }

        private void addStudentButton_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(studentIdTextBox.Text) ||
                string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(addressTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            // Check if Student ID is a valid number and unique
            else if (!int.TryParse(studentIdTextBox.Text, out _))
            {
                MessageBox.Show("Student ID must be a valid number.");
                return;
            }
            else
            {
                foreach (Student stu in studentList)
                {
                    if (stu.StudentID == Convert.ToInt32(studentIdTextBox.Text))
                    {
                        MessageBox.Show("Student ID already exists. Please enter a unique Student ID.");
                        return;
                    }
                }
            }
            // Add new student to the list
            int studentId = Convert.ToInt32(studentIdTextBox.Text);
            string firstName = firstNameTextBox.Text;
            string lastName = lastNameTextBox.Text;
            string address = addressTextBox.Text;
            Grade selectedGrade = (Grade)gradeComboBox.SelectedItem;
            MonthOfAdmission selectedMonth = (MonthOfAdmission)monthComboBox.SelectedItem;
            studentList.Add(new Student(studentId, firstName, lastName, address, selectedGrade, selectedMonth));
            resultLabel.Text = "Student added successfully!";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = studentList;
        }

        private void deleteStudentButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected item from the underlying List
                // Assuming your DataGridView is bound to a List<Student>
                var selectedItem = (Student)dataGridView1.SelectedRows[0].DataBoundItem;

                // Remove the item from the List
                // Assuming your BindingList is named 'studentList'
                studentList.Remove(selectedItem);

                resultLabel.Text = "Student deleted successfully!";
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = studentList;
            }
            else
            {
                // Display error message to select a row
                MessageBox.Show("Please select a row to delete.");
                return;
            }
        }
    }
}
