namespace AbstractTask.Models
{
    public class Group
    {
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }
        private Student[] Students;

        public Group(string groupNo, int studentLimit)
        {
            if (!CheckGroupNo(groupNo))
                throw new Exception("Invalid group number ilk 2 herfi boyuk qalan 3u reqem olmalidi");
            if (studentLimit < 5 || studentLimit > 18)
                throw new Exception("Student limit between 5 and 18");

            GroupNo = groupNo;
            StudentLimit = studentLimit;
            Students = new Student[0];
        }

        public bool CheckGroupNo(string groupNo)
        {
            if (groupNo.Length != 5)
                return false;

            if (!char.IsUpper(groupNo[0]) || !char.IsUpper(groupNo[1]))
                return false;

            for (int i = 2; i < 5; i++)
            {
                if (!char.IsDigit(groupNo[i]))
                    return false;
            }

            return true;
        }


        public void AddStudent(Student student)
        {
            if (Students.Length >= StudentLimit)
            {
                Console.WriteLine("Cannot add more students limit reached.");
                return;
            }

            Array.Resize(ref Students, Students.Length + 1);
            Students[Students.Length - 1] = student;
        }

        public Student GetStudent(int id)
        {
            foreach (var s in Students)
            {
                if (s.Id == id)
                    return s;
            }
            return null;
        }

        public Student[] GetAllStudents()
        {
            return Students;
        }
    }
}