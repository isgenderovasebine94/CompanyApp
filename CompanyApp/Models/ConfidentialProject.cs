using System;
using System.Collections.Generic;
using System.Text;

namespace CompanyApp.Models
{
    public sealed record ConfidentialProject : Project
    {
        public string SecurityLevel { get; set; }
        public ConfidentialProject(
            int id,
            string name,
            DateTime startDate,
            DateTime endDate,
            string status,
            string securityLevel)
            : base(id, name, startDate, endDate, status)
        {
            SecurityLevel = securityLevel;
        }  
    }
}
