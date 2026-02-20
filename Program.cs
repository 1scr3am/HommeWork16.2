static void FormatOfNumbers()
{
    try
    {
        Console.Write("Enter the number: ");
        int number = int.Parse(Console.ReadLine());

        Console.WriteLine("Your number is: " + number);
    }
    catch (FormatException)
    {
        Console.WriteLine("Error! Input value is not number.");
    }
}