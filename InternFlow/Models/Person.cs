namespace InternFlow.Models
{
    public class Person
    {
        string Name { get; set; }
        string Email { get; set; }
        int Age { get; set; }
        string Address { get; set; }
        string PhoneNo { get; set; }
    
    public void DisplayDetails()
        {
            Console.WriteLine("Person Details");
            Console.WriteLine("--------------------");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Phone Number: {PhoneNo}");
            Console.WriteLine($"Address: {Address}");
        }
    }
}