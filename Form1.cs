namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            List<Student> students = new List<Student>()
            {
                new Student
                {
                    Id = 1,
                    FirstName = "Іван",
                    LastName = "Петренко",
                    DateOfBirth = new DateTime(2005, 3, 12)
                },

                new Student
                {
                    Id = 2,
                    FirstName = "Марія",
                    LastName = "Іваненко",
                    DateOfBirth = new DateTime(2004, 7, 25)
                },

                new Student
                {
                    Id = 3,
                    FirstName = "Олег",
                    LastName = "Коваль",
                    DateOfBirth = new DateTime(2005, 11, 8)
                },

                new Student
                {
                    Id = 4,
                    FirstName = "Анна",
                    LastName = "Мельник",
                    DateOfBirth = new DateTime(2004, 1, 30)
                },

                new Student
                {
                    Id = 5,
                    FirstName = "Дмитро",
                    LastName = "Шевченко",
                    DateOfBirth = new DateTime(2005, 9, 14)
                }
            };

            dataGridViewStudents.DataSource = students;
        }
    }
}