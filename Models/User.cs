using AbstractTask.Interfaces;


namespace AbstractTask.Models
{
    public class User : Account, IPerson
    {
        private static int _counter = 0;
        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        private string _password;

        public User(string? fullname, string? email, string? password)
        {
            Fullname = fullname;
            Email = email;
            Password = password;
        }

        public string Password
        {
            get => _password;
            set
            {
                if (PasswordChecker(value))
                {
                    _password = value;

                }
                else
                {
                    throw new Exception("invalid di passwordun");
                }
            }
        }

        public override bool PasswordChecker(string password)
        {
            return password.Length >= 8 &&
                               password.Any(char.IsUpper) &&
                               password.Any(char.IsLower) &&
                               password.Any(char.IsDigit);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Fullname: {Fullname} Email: {Email}");
        }

        
    }
}
