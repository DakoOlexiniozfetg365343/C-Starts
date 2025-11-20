public static class Task8
{
    public static void Run()
    {
        Console.WriteLine("Enter a number: ");
        string input = Console.ReadLine();
        int inputLength =  input.Length;
        int result = 0;
        for (int i = 0; i < input.Length; i++)
        {
            int digit = input[i] - '0';
            result += (int)Math.Pow(digit,inputLength);
        }

        if (int.Parse(input) == result)
        {
            Console.WriteLine("This is an Armstrong number");
        }
        else
        {
            Console.WriteLine("This is a non-Armstrong number");
        }
    }
}