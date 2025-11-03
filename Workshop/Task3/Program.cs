class Program
{
    static void Main()
    {
        // Declaring and initializing variables
        byte myByte = 25;
        short myShort = 32000;
        int myInt = 100000;
        long myLong = 10000000000;
        float myFloat = 3.14f;
        double myDouble = 3.14159;
        decimal myDecimal = 100.50m;
        char myChar = 'A';
        bool myBool = true;

        // Type conversions
        int number = 42;
        string numberAsString = number.ToString();

        string piString = "3.14";
        double piDouble = Convert.ToDouble(piString);

        // Printing all variables with labels
        Console.WriteLine($"byte: {myByte}");
        Console.WriteLine($"short: {myShort}");
        Console.WriteLine($"int: {myInt}");
        Console.WriteLine($"long: {myLong}");
        Console.WriteLine($"float: {myFloat}");
        Console.WriteLine($"double: {myDouble}");
        Console.WriteLine($"decimal: {myDecimal}");
        Console.WriteLine($"char: {myChar}");
        Console.WriteLine($"bool: {myBool}");
        Console.WriteLine($"Integer 42 as string: {numberAsString}");
        Console.WriteLine($"String \"3.14\" as double: {piDouble}");
    }
}