using System;

public class clsPerson
{
	public int ID { get; set; }
	public string FirstName { get; set; }
	public string LastName { get; set; }
	public string Title { get; set; }

	public clsPerson(int ID, string FirstName, string LastName, string Title)
	{
		this.ID = ID;
		this.FirstName = FirstName;
		this.LastName = LastName;
		this.Title = Title;
	}

	public string FullName
	{
		get
		{
			return FirstName + " " + LastName;
		}
	}
}


public class clsEmployee : clsPerson
{

	public clsEmployee (int ID, string FirstName, string LastName, string Title,
	float Salary,string DepartmentName) : base(ID,FirstName,LastName,Title)
	{
		this.Salary = Salary;
		this.DepartmentName = DepartmentName;
	}

	public float Salary { get; set; }
	public string DepartmentName { get; set; }

	public void IncreaseSalaryBy(float Amount)
	{
		Salary += Amount;
	}
}


internal class Program
{
	static void Main(string[] args)
	{
    
		clsEmployee E1 = new clsEmployee(10,"Ali","Mohammed", "Mr", 5000, "SWE");

	}
}
