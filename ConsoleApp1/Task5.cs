public static class Task5
{
    public static void Run()
    {
        Console.WriteLine("Enter a year: ");
        int year = int.Parse(Console.ReadLine());
        
        Console.WriteLine("Enter a month: ");
        int month = int.Parse(Console.ReadLine());
        
        Console.WriteLine("Enter a day:");
        int day = int.Parse(Console.ReadLine());
        
        DateTime date = new DateTime(year, month, day);

        string season = "";
        if (month >= 3 && month <= 5)
        {
            season = "Spring";
        }else if (month >= 6 && month <= 8)
        {
            season = "Summer";
        }else if (month >= 9 && month <= 11)
        {
            season = "Autumn";
        }
        else if (month == 12 || month == 1 || month == 2)
        {
            season = "Winter";
        }
        else
        {
            Console.WriteLine("Invalid month");
            return;
        }
        Console.WriteLine($"Season of year:  {season}");
        Console.WriteLine($"Day of week:  {date.DayOfWeek}");
        
    }
}