using System;

namespace InternFlow.Models
{
    public class Intern : Person
    {
        public int InternId { get; set; }
        public string Technology { get; set; } = string.Empty;
        public string CollegeName { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public int DurationInMonths { get; set; }

        // Default constructor
        public Intern()
        {
        }

        // Parameterized constructor
        public Intern(
            string name,
            string email,
            int age,
            string technology
        ) : base(name, email, age)
        {
            Technology = technology;
        }
        public void DisplayInternDetails()
        {
            DisplayDetails();

            Console.WriteLine($"Intern ID: {InternId}");
            Console.WriteLine($"Technology: {Technology}");
            Console.WriteLine($"College: {CollegeName}");
            Console.WriteLine($"Joining Date: {JoiningDate}");
            Console.WriteLine($"Duration: {DurationInMonths} months");
        }
    }
}
