
using System;

namespace InternFlow.Models
{
    public class Intern : Person
    {
        // 1. Private fields
        private int _internId;
        private string _technology = string.Empty;
        private string _collegeName = string.Empty;
        private DateTime _joiningDate;
        private int _durationInMonths;

        // 2. Public properties with validation

        public int InternId
        {
            get { return _internId; }
            set
            {
                if (value > 0)
                {
                    _internId = value;
                }
            }
        }

        public string Technology
        {
            get { return _technology; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _technology = value;
                }
            }
        }

        public string CollegeName
        {
            get { return _collegeName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _collegeName = value;
                }
            }
        }

        public DateTime JoiningDate
        {
            get { return _joiningDate; }
            set
            {
                if (value <= DateTime.Today)
                {
                    _joiningDate = value;
                }
            }
        }

        public int DurationInMonths
        {
            get { return _durationInMonths; }
            set
            {
                if (value > 0 && value <= 12)
                {
                    _durationInMonths = value;
                }
            }
        }

        // 3. Default constructor
        public Intern()
        {
        }

        // 4. Parameterized constructor
        public Intern(
            string name,
            string email,
            int age,
            string technology
        ) : base(name, email, age)
        {
            Technology = technology;
        }

        // 5. Method to display intern details
        public void DisplayInternDetails()
        {
            Console.WriteLine("INTERN DETAILS");
            Console.WriteLine("--------------------");

            // Reusing parent class method
            DisplayDetails();

            Console.WriteLine($"Intern ID: {InternId}");
            Console.WriteLine($"Technology: {Technology}");
            Console.WriteLine($"College: {CollegeName}");
            Console.WriteLine($"Joining Date: {JoiningDate}");
            Console.WriteLine($"Duration: {DurationInMonths} months");
        }
    }
}
