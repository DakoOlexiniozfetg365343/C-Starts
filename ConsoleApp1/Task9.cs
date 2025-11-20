public static class Task9
{
    public static void Run()
    {
        Console.WriteLine("Enter a number: ");
        int number = int.Parse(Console.ReadLine());
        int allDivisors = 0;
        for (int i = 1; i < number; i++)
        {
            if (number % i == 0)
            {
                allDivisors+=i;
            }
        }

        if (allDivisors == number)
        {
            Console.WriteLine("The number is Perfect number");
        }else
        {
            Console.WriteLine("The number is NOT a Perfect number");
        }

    }
}