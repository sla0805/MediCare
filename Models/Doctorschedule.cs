using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("DOCTORSCHEDULE")]
public partial class Doctorschedule
{
    [Key]
    [Column("SCHEDULEID")]
    [Precision(10)]
    public int Scheduleid { get; set; }

    [Column("DOCTORID")]
    [Precision(10)]
    public int Doctorid { get; set; }

    [Required(ErrorMessage = "Day of week is required")]
    [Column("DAYOFWEEK")]
    public string Dayofweek { get; set; } = null!;

    [Required(ErrorMessage = "Start Time is required")]
    [Column("STARTTIME")]
    public string Starttime { get; set; } = null!;

    [Required(ErrorMessage = "End Time is required")]
    [Column("ENDTIME")]
    public string Endtime { get; set; } = null!;

    [Column("ISACTIVE")]
    public bool Isactive { get; set; } = true;

    [ForeignKey("Doctorid")]
    [ValidateNever]
    public virtual Doctor Doctor { get; set; } = null!;
}
