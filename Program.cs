using AbstractTask.Models;

Console.WriteLine("=== Create User ===");
Console.Write("Enter fullname: ");
string fullName = Console.ReadLine();

Console.Write("Enter email: ");
string email = Console.ReadLine();

Console.Write("Enter password (min 8 chars, 1 upper, 1 lower, 1 digit): ");
string password = Console.ReadLine();

User user = new User(fullName, email, password);

Group group = null;
bool appRunning = true;

while (appRunning)
{
    Console.WriteLine("\n=== MAIN MENU ===");
    Console.WriteLine("1 - Show user info");
    Console.WriteLine("2 - Create group");
    Console.WriteLine("0 - Exit");
    Console.Write("Select option: ");
    string mainChoice = Console.ReadLine();

    if (mainChoice == "0")
    {
        Console.WriteLine("Exiting program...");
        appRunning = false;
    }
    else if (mainChoice == "1")
    {
        Console.WriteLine("\n--- USER INFO ---");
        user.ShowInfo();
    }
    else if (mainChoice == "2")
    {
        Console.WriteLine("\n--- CREATE GROUP ---");
        Console.Write("Enter group number (e.g., AB123): ");
        string grpNo = Console.ReadLine();

        Console.Write("Enter student limit (5–18): ");
        int studentLimit = int.Parse(Console.ReadLine());

        group = new Group(grpNo, studentLimit);

        bool groupActive = true;
        while (groupActive)
        {
            Console.WriteLine("\n=== GROUP MENU ===");
            Console.WriteLine("1 - Show all students");
            Console.WriteLine("2 - Find student by ID");
            Console.WriteLine("3 - Add new student");
            Console.WriteLine("0 - Back to main menu");
            Console.Write("Select option: ");
            string groupChoice = Console.ReadLine();

            if (groupChoice == "0")
            {
                groupActive = false;
            }
            else if (groupChoice == "1")
            {
                Console.WriteLine("\n--- STUDENT LIST ---");
                Student[] allStudents = group.GetAllStudents();

                if (allStudents.Length == 0)
                {
                    Console.WriteLine("No students in this group yet!");
                }
                else
                {
                    for (int i = 0; i < allStudents.Length; i++)
                    {
                        allStudents[i].ShowInfo();
                    }
                }
            }
            else if (groupChoice == "2")
            {
                Console.Write("Enter student ID: ");
                int id = int.Parse(Console.ReadLine());

                Student foundStudent = group.GetStudent(id);

                if (foundStudent == null)
                {
                    Console.WriteLine("No student found with that ID!");
                }
                else
                {
                    Console.WriteLine("\n--- STUDENT INFO ---");
                    foundStudent.ShowInfo();
                }
            }
            else if (groupChoice == "3")
            {
                Console.WriteLine("\n--- ADD STUDENT ---");
                Console.Write("Enter student fullname: ");
                string studName = Console.ReadLine();

                Console.Write("Enter point: ");
                double studPoint = double.Parse(Console.ReadLine());

                Student newStud = new Student(studName, studPoint);
                group.AddStudent(newStud);
            }
            else
            {
                Console.WriteLine("Invalid input! Please try again.");
            }
        }
    }
    else
    {
        Console.WriteLine("Invalid input! Try again.");
    }
}
