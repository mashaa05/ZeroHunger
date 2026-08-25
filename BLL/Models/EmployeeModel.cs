using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public class EmployeeModel
    {
        public int EmpId { get; set; }

        public string EmpName { get; set; } = null!;

        public bool Status { get; set; }
    }
}
