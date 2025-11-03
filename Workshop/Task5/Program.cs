class Program
{
    static void Main()
    {
        // Create a DateTime variable representing your birthdate
        DateTime birthDate = new DateTime(2004, 6, 17); // Example: June 17, 2004

        // Create another DateTime variable for the current date and time
        DateTime currentDate = DateTime.Now;

        // Calculate your age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.TotalDays / 365.25); // Approximate years

        // Print birthdate, current date, and age
        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
        Console.WriteLine($"Age: {ageInYears} years");

        // Add 10 days to your birthdate
        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
    }
}