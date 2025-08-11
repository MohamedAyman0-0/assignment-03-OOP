using System;

//#region part 1. Employee and HiringDate Classes


//public enum SecurityLevel { Guest, Developer, Secretary, DBA, FullAccess }

//public class HiringDate
//{
//    public int Day { get; set; }
//    public int Month { get; set; }
//    public int Year { get; set; }
//    public HiringDate(int day, int month, int year)
//    {
//        Day = day; Month = month; Year = year;
//    }
//    public DateTime ToDateTime() => new DateTime(Year, Month, Day);
//    public override string ToString() => $"{Day:D2}/{Month:D2}/{Year}";
//}

//public class Employee
//{
//    public int ID { get; set; }
//    public string Name { get; set; }
//    private char gender;
//    public char Gender
//    {
//        get => gender;
//        set
//        {
//            if (value == 'M' || value == 'F') gender = value;
//            else { Console.WriteLine("Invalid Gender; must be M or F."); }
//        }
//    }
//    public SecurityLevel Security { get; set; }
//    private decimal salary;
//    public decimal Salary
//    {
//        get => salary;
//        set
//        {
//            if (value >= 0) salary = value;
//            else Console.WriteLine("Salary cannot be negative.");
//        }
//    }
//    public HiringDate HireDate { get; set; }

//    public Employee(int id, string name, char gender, SecurityLevel sec, decimal sal, HiringDate hireDate)
//    {
//        ID = id; Name = name; Gender = gender;
//        Security = sec; Salary = sal; HireDate = hireDate;
//    }

//    public override string ToString()
//    {
//        return String.Format("ID: {0}, Name: {1}, Gender: {2}, Security: {3}, Salary: {4:C}, Hire Date: {5}",
//                             ID, Name, Gender, Security, Salary, HireDate);
//    }
//}


//#endregion
//#region .Develop a Class to represent the Hiring Date Data:Consisting of fields to hold the day, month and Years.


//public class HiringDate
//{
//    public int Day { get; set; }
//    public int Month { get; set; }
//    public int Year { get; set; }

//    public HiringDate(int day, int month, int year)
//    {
//        if (year < 1900 || year > DateTime.Now.Year)
//            throw new ArgumentOutOfRangeException(nameof(year), "Year is out of valid range.");

//        if (month < 1 || month > 12)
//            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");

//        int maxDay = DateTime.DaysInMonth(year, month);
//        if (day < 1 || day > maxDay)
//            throw new ArgumentOutOfRangeException(nameof(day), $"Day must be between 1 and {maxDay} for month {month}.");

//        Day = day;
//        Month = month;
//        Year = year;
//    }

//    public DateTime ToDateTime() => new DateTime(Year, Month, Day);

//    public override string ToString() => $"{Day:D2}/{Month:D2}/{Year}";
//}

//#endregion
//#region 3 Create an array of Employees


//public enum SecurityLevel { Guest, Developer, Secretary, DBA, FullAccess }

//public class HiringDate
//{
//    public int Day { get; set; }
//    public int Month { get; set; }
//    public int Year { get; set; }

//    public HiringDate(int day, int month, int year)
//    {
//        if (year < 1900 || year > DateTime.Now.Year)
//            throw new ArgumentOutOfRangeException(nameof(year), "Year is out of valid range.");

//        if (month < 1 || month > 12)
//            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");

//        int maxDay = DateTime.DaysInMonth(year, month);
//        if (day < 1 || day > maxDay)
//            throw new ArgumentOutOfRangeException(nameof(day), $"Day must be between 1 and {maxDay} for month {month}.");

//        Day = day;
//        Month = month;
//        Year = year;
//    }

//    public DateTime ToDateTime() => new DateTime(Year, Month, Day);

//    public override string ToString() => $"{Day:D2}/{Month:D2}/{Year}";
//}

//public class Employee
//{
//    public int ID { get; set; }

//    private string name;
//    public string Name
//    {
//        get => name;
//        set => name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name cannot be empty.") : value;
//    }

//    private char gender;
//    public char Gender
//    {
//        get => gender;
//        set
//        {
//            if (value != 'M' && value != 'F')
//                throw new ArgumentException("Gender must be 'M' or 'F'.");
//            gender = value;
//        }
//    }

//    public SecurityLevel Security { get; set; }

//    private decimal salary;
//    public decimal Salary
//    {
//        get => salary;
//        set
//        {
//            if (value < 0)
//                throw new ArgumentException("Salary cannot be negative.");
//            salary = value;
//        }
//    }

//    public HiringDate HireDate { get; set; }

//    public Employee(int id, string name, char gender, SecurityLevel security, decimal salary, HiringDate hireDate)
//    {
//        ID = id;
//        Name = name;
//        Gender = gender;
//        Security = security;
//        Salary = salary;

//    }
//}

//#endregion
//#region 4: Sorting by Hire Date & Boxing/Unboxing Insight





//Array.Sort(employees, (e1, e2) => e1.HireDate.ToDateTime().CompareTo(e2.HireDate.ToDateTime()));

//#endregion
#region 5. Library Management System—Inheritance
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public Book(string title, string author, string isbn)
    {
        Title = title; Author = author; ISBN = isbn;
    }
    public override string ToString() => $"{Title} by {Author}, ISBN: {ISBN}";
}

public class EBook : Book
{
    public double FileSizeMB { get; set; }
    public EBook(string title, string author, string isbn, double fileSizeMB)
        : base(title, author, isbn)
    {
        FileSizeMB = fileSizeMB;
    }
    public override string ToString() =>
        base.ToString() + $", File Size: {FileSizeMB} MB";
}

public class PrintedBook : Book
{
    public int PageCount { get; set; }
    public PrintedBook(string title, string author, string isbn, int pages)
        : base(title, author, isbn)
    {
        PageCount = pages;
    }
    public override string ToString() =>
        base.ToString() + $", Pages: {PageCount}";
}
#endregion
