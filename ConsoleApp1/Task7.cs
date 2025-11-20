public static class Task7
{
    public static void Run()
    {
        Console.WriteLine("Enter first number: ");
        int firstNumber = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter second number: ");
        int secondNumber = int.Parse(Console.ReadLine());

        if (firstNumber > secondNumber)
        {
            int temp = firstNumber;
            firstNumber = secondNumber;
            secondNumber = temp;
        }

        for (int i = firstNumber; i <= secondNumber; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            } 
        }
    }
}