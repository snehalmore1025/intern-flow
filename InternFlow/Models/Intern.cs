namespace InternFlow.Models
{
    public class Intern : Person
    {
        public int InternId { get; set; }
        public string TechStack { get; set; }
        public string CollegeName { get; set; }
        public string Duration { get; set; }
        public DateTime JoiningDate { get; set; }
    }
    public class InternDetails : Intern
    {
        public void DisplayInternDetails()
        {
            Console.WriteLine("Intern Details");
            Console.WriteLine("--------------------");
            Console.WriteLine($"Intern ID: {InternId}");
            Console.WriteLine($"Tech Stack: {TechStack}");
            Console.WriteLine($"College Name: {CollegeName}");
            Console.WriteLine($"Duration: {Duration}");
            Console.WriteLine($"Joining Date: {JoiningDate.ToShortDateString()}");
        }
    }

}
