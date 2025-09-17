using System;
using System.Collections.Generic;

namespace aspcorewebapi.Models;

public partial class StudentMa
{
    public int StudentCode { get; set; }

    public string StudentName { get; set; } = null!;

    public int Age { get; set; }

    public string FatherName { get; set; } = null!;

    public string MotherName { get; set; } = null!;

    public string MotherMobileNo { get; set; } = null!;

    public string FatherMobileNo { get; set; } = null!;

    public string Standard { get; set; } = null!;

    public string RollNo { get; set; } = null!;

    public string Address1 { get; set; } = null!;

    public string Address2 { get; set; } = null!;

    public string Section { get; set; } = null!;
}
