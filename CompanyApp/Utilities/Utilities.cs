using CompanyApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CompanyApp.Utilities
{
    public static class Utilities
    {
        public static int CalculateDuration(Project project)
        {
            return (project.EndDate - project.StartDate).Days;
        }
        public static void PrintEmployeeInfo(Employee e)
        {
            Console.WriteLine("----Employee Info----");
            Console.WriteLine($"Full Name: {e.GetFullName()}");
            Console.WriteLine($"Salary: {e.Salary}");
            Console.WriteLine($"Bonus: {e.CalculateBonus()}");
           
        }
    }
}
