using CompanyApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CompanyApp.Models
{
    public class Employee : Person, IWorkable
    {
        public decimal Salary { get; set; }
        public virtual decimal CalculateBonus()
        {
            return Salary * 0.10m;
        }
        public void WorkOnProject(Project project)
        {
            Console.WriteLine($"{GetFullName()} layihe uzerinde isleyir: {project.Name}");
        }
    }
}
