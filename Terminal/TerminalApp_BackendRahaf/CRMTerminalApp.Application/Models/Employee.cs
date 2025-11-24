using System;
using System.Collections.Generic;

namespace CRMTerminalApp.Domain.CRMTerminalApp.Domain.Models;

public partial class Employee
{
    public int empId { get; set; }

    public string empName { get; set; } = null!;

    public int Salary { get; set; }

    public string DeptName { get; set; } = null!;

    public string Designation { get; set; } = null!;

    public bool isActive { get; set; }
}
