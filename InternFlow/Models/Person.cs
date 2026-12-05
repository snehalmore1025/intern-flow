
namespace InternFlow.Models
{
    public class Person
    {
        // 1. Private fields
        // These fields store the actual data.
        private string _name = string.Empty;
        private string _email = string.Empty;
        private int _age;
        private string _phoneNumber = string.Empty;
        private string _address = string.Empty;

        // 2. Public properties with controlled access

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) &&
                    value.Contains("@"))
                {
                    _email = value;
                }
            }
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (value > 0 && value <= 100)
                {
                    _age = value;
                }
            }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) &&
                    value.Length == 10 &&
                    value.All(char.IsDigit))
                {
                    _phoneNumber = value;
                }
            }
        }

        public string Address
        {
            get { return _address; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _address = value;
                }
            }
        }

        // 3. Default constructor
        public Person()
        {
        }

        // 4. Parameterized constructor
        public Person(string name, string email, int age)
        {
            Name = name;
            Email = email;
            Age = age;
        }

        // 5. Method to display person details
        public void DisplayDetails()
        {
            Console.WriteLine("PERSON DETAILS");
            Console.WriteLine("--------------------");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Address: {Address}");
        }
    }
}
