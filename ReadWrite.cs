using System;
using Microsoft.VisualBasic;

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

        clsEmployee E1 = new clsEmployee();
        E1.Name = "Ali Almeshal";

        Console.WriteLine("Employee Id : {0}", E1.ID);
        Console.WriteLine("Employee Name : {0}", E1.Name);
    }
}