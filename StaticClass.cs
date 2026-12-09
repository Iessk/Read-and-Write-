using System;

// a class that you cant make an object of 
static class Settings
{
    public static int DayNumber
    {
        get
        {
            return DateTime.Today.Day;
        }
    }

    public static string DayName
    {
        get
        {
            return DateTime.Today.DayOfWeek.ToString();
        }
    }

    public static string ProjectPath
    {
        get;
        set;
    }

    // you can also do this to prevent objects creation 
    private Settings()
    {

    }
}

class Program
{
    static void Main()
    {

        Console.Clear();
        
        Console.WriteLine(Settings.DayNumber);
        Console.WriteLine(Settings.DayName);

        // @ to read the exact same string 
        Settings.ProjectPath = @"C:\MyProjects\";
        Console.WriteLine(Settings.ProjectPath);
        Console.ReadLine();

    }
}
