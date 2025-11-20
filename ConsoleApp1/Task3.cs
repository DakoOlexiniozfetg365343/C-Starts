public static class Task3
{
    public static void Run()
    {
        Console.WriteLine("Enter four numbers: ");
        string firstNumber = Console.ReadLine();
        string secondNumber = Console.ReadLine();
        string thirdNumber = Console.ReadLine();
        string fourthNumber = Console.ReadLine();
        Console.WriteLine(firstNumber + secondNumber + thirdNumber + fourthNumber);
    }
}