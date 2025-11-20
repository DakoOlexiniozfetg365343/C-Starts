public static class Task4
{
    public static void Run()
    {
        Console.Write("Enter a number with 6 digits: ");
        string number = Console.ReadLine();
        if (number.Length != 6)
        {
            Console.WriteLine("Wrong number format");
            return;
        }

        Console.Write("Now enter first index to swap: ");
        int firstDigit = int.Parse(Console.ReadLine());

        Console.Write("Now enter second index to swap: ");
        int secondDigit = int.Parse(Console.ReadLine());

        string firstChar = number[firstDigit].ToString();
        string secondChar = number[secondDigit].ToString();

        string result = "";

        for (int i = 0; i < number.Length; i++)
        {
            if (i == firstDigit)
                result += secondChar;
            else if (i == secondDigit)
                result += firstChar;
            else
                result += number[i];
        }

        Console.WriteLine($"Result: {result}");
    }
}