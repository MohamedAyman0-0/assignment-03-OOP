using System;

#region part 1. Employee and HiringDate Classes
using System;

public enum SecurityLevel { Guest, Developer, Secretary, DBA, FullAccess }

public class HiringDate
{
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public HiringDate(int day, int month, int year)
    {
        Day = day; Month = month; Year = year;
    }
    public DateTime ToDateTime() => new DateTime(Year, Month, Day);
    public override string ToString() => $"{Day:D2}/{Month:D2}/{Year}";
}

public class Employee
{
    public int ID { get; set; }
    public string Name { get; set; }
    private char gender;
    public char Gender
    {
        get => gender;
        set
        {
            if (value == 'M' || value == 'F') gender = value;
            else { Console.WriteLine("Invalid Gender; must be M or F."); }
        }
    }
    public SecurityLevel Security { get; set; }
    private decimal salary;
    public decimal Salary
    {
        get => salary;
        set
        {
            if (value >= 0) salary = value;
            else Console.WriteLine("Salary cannot be negative.");
        }
    }
    public HiringDate HireDate { get; set; }

    public Employee(int id, string name, char gender, SecurityLevel sec, decimal sal, HiringDate hireDate)
    {
        ID = id; Name = name; Gender = gender;
        Security = sec; Salary = sal; HireDate = hireDate;
    }

    public override string ToString()
    {
        return String.Format("ID: {0}, Name: {1}, Gender: {2}, Security: {3}, Salary: {4:C}, Hire Date: {5}",
                             ID, Name, Gender, Security, Salary, HireDate);
    }
}


#endregion
#region

#endregion
#region

#endregion
#region

#endregion
#region

#endregion
