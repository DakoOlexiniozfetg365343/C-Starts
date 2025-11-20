public static class Task6
{
    public static void Run()
    {
        Console.WriteLine("Fahrenheit or Celsius?(1 or 2): ");
        int input = int.Parse(Console.ReadLine());
        if (input != 1 && input != 2)
        {
            Console.WriteLine("Invalid input");
            return;
        }

        if (input == 1)
        {
            Console.WriteLine("Enter Fahrenheit temperature: ");
            double fahrenheit = double.Parse(Console.ReadLine());
            double celsius = (fahrenheit - 32) * 5 / 9;
            Console.WriteLine("Celsius: " + celsius);
        }
        else
        {
            Console.WriteLine("Enter Celsius temperature: ");
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = (celsius * 9.0 / 5.0) + 32;
            Console.WriteLine("Fahrenheit: " + fahrenheit);
        }
    }
}