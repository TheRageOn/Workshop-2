class Program
{
    static void Main()
    {
        // Create a single-dimensional integer array with 5 favorite numbers
        int[] favoriteNumbers = { 9, 3, 7, 1, 5 };

        Console.WriteLine("Original Array:");
        foreach (int num in favoriteNumbers)
        {
            Console.Write(num + " ");
        }

        // Sort the array in ascending order
        Array.Sort(favoriteNumbers);
        Console.WriteLine("\n\nSorted Array (Ascending):");
        foreach (int num in favoriteNumbers)
        {
            Console.Write(num + " ");
        }

        // Reverse the sorted array (now in descending order)
        Array.Reverse(favoriteNumbers);
        Console.WriteLine("\n\nReversed Array (Descending):");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.Write(favoriteNumbers[i] + " ");
        }

        // Find the position of a specific number
        int searchNumber = 7;
        int index = Array.IndexOf(favoriteNumbers, searchNumber);

        Console.WriteLine($"\n\nPosition of number {searchNumber}: {index}");
    }
}