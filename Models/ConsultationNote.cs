using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("CONSULTATIONNOTES")]
public partial class Consultationnote
{
    [Key]
    [Column("NOTEID")]
    [Precision(10)]
    public int Noteid { get; set; }

    [Column("APPOINTMENTID")]
    [Precision(10)]
    public int Appointmentid { get; set; }

    [Column("DOCTORID")]
    [Precision(10)]
    public int Doctorid { get; set; }

    [Column("PATIENTID")]
    [Precision(10)]
    public int Patientid { get; set; }

    [Column("DOCTORNOTES", TypeName = "CLOB")]
    public string? Doctornotes { get; set; }

    [Column("PRESCRIPTION", TypeName = "CLOB")]
    public string? Prescription { get; set; }

    [Column("UPDATEDAT", TypeName = "DATE")]
    public DateTime? Updatedat { get; set; }

    [ForeignKey("Appointmentid")]
    [InverseProperty("Consultationnotes")]
    public virtual Appointment Appointment { get; set; } = null!;

    [ForeignKey("Doctorid")]
    [InverseProperty("Consultationnotes")]
    public virtual Doctor Doctor { get; set; } = null!;

    [ForeignKey("Patientid")]
    [InverseProperty("Consultationnotes")]
    public virtual Patient Patient { get; set; } = null!;
}
