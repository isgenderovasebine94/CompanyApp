using System;
using System.Collections.Generic;
using System.Text;

namespace CompanyApp.Models
{
    public class Manager : Employee
    {
        public List<Employee> Teams { get; } = new List<Employee>();
        public void AddToTeam(Employee emp)
        {
            Teams.Add(emp);
        }
        public override decimal CalculateBonus()
        {
            return Salary * 0.20m;
        }
    }
}
