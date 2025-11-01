using System;
using System.Collections.Generic;

namespace SSC_subjects.Models;

public partial class Subject
{
    public int SubId { get; set; }

    public string? SubName { get; set; }

    public int? SubMarks { get; set; }

    public DateTime? ExamDate { get; set; }
}
