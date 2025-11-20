public static class Task2
{
    public static void Run()
    {
        double firstNumber = double.Parse(Console.ReadLine());
        double secondNumber = double.Parse(Console.ReadLine());
        Console.WriteLine(firstNumber * (secondNumber/100));
    }
}