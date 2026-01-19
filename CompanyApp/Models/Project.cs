using System;
using System.Collections.Generic;
using System.Text;

namespace CompanyApp.Models
{
    public record Project(
        int Id,
        string Name,
        DateTime StartDate,
        DateTime EndDate,
        string Status
        );
    
    
}
