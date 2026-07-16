using System;
using System.Collections.Generic;

namespace mvcdemo3.Models;

public partial class Student
{
    public int Id { get; set; }

    public string StudentName { get; set; } = null!;

    public string? Department { get; set; }
}
