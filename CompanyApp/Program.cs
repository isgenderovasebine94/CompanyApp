using CompanyApp.Models;
using CompanyApp.Utilities;

Employee[] employees = 
{
    new()
    {
        Id = 1,
        FirstName = "Sebine",
        LastName = "Isgenderova",
        Salary = 5500
    },
    new()
    {
        Id = 2,
        FirstName = "Solmaz",
        LastName = "Ceferquliyeva",
        Salary = 3500
    }
};

Project project = new(
    1,
    "ERP System",
    DateTime.Now.AddDays(-30),
    DateTime.Now,
    "Active"
);

foreach (var emp in employees)
{
    Utilities.PrintEmployeeInfo(emp);

    string bonusLevel = emp.CalculateBonus() > 300 ? "High" : "Low";
    Console.WriteLine($"Bonus Level: {bonusLevel}");
    Console.WriteLine();
}

Console.WriteLine("Project duration (days): " +
    Utilities.CalculateDuration(project));


