Console.WriteLine("Welcome to the Student Check Application!");
Console.WriteLine("-----------------------------------------");

Console.Write("Please enter your name: ");
string? name = Console.ReadLine();

Console.Write("Please enter your age: ");
string? ageInput = Console.ReadLine();

if (name.ToLower() == "arman" || name.ToLower() == "eva")
{
    Console.WriteLine("Hello, Professor " + name);
}
else
{
    if (int.TryParse(ageInput, out int age))
    {
        if (age < 21)
        {
            int yearsToWait = 21 - age;
            Console.WriteLine($"You are under 21. You should wait {yearsToWait} year(s) before joining this class.");
        }
        else
        {
            Console.WriteLine("Welcome to the class!");
        }
    }
    else
    {
        Console.WriteLine("Invalid age input. Please enter a valid number.");
    }
}