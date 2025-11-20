public static class Task1
{
    public static void Run()
    {
        Console.WriteLine("Enter a number between 1 and 100!");
        int number = int.Parse(Console.ReadLine());
        if (number < 1 || number > 100)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        if (number % 3 == 0 && number % 5 == 0)
        {
            Console.WriteLine("Fizz Buzz");
        }
        else if (number % 3 == 0)
        {
            Console.WriteLine("Fizz");
        }
        else if (number % 5 == 0)
        {
            Console.WriteLine("Buzz");
        }
        else
        {
            Console.WriteLine(number);
        }
    }
}