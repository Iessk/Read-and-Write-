using System;

class clsEmployee
{
    private int _ID;
    private string _Name = string.Empty;

    public int ID
    {
        // Read only 
        get
        {
            return _ID;
        }
    }

    public string Name
    {
        // Read and Write 
        get
        {
            return _Name;
        }

        set
        {
            _Name = value;
        }
    }

    static void Main(string[] args)
    {
        Console.Clear();

        clsEmployee Employee1 = new clsEmployee();
        Employee1.Name = "Mohammed Abu-Hadhoud";

        Console.WriteLine("Employee Id:={0}", Employee1.ID);
        Console.WriteLine("Employee Name:={0}", Employee1.Name);
        Console.ReadLine();
    }
}