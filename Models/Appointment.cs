using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("APPOINTMENTS")]
public partial class Appointment
{
    [Key]
    [Column("APPOINTMENTID")]
    [Precision(10)]
    public int Appointmentid { get; set; }

    [Column("DOCTORID")]
    [Precision(10)]
    public int Doctorid { get; set; }

    [Column("PATIENTID")]
    [Precision(10)]
    public int Patientid { get; set; }

    [Column("APPOINTMENTDATE", TypeName = "DATE")]
    public DateTime Appointmentdate { get; set; }

    [Column("APPOINTMENTTIME")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Appointmenttime { get; set; }

    [Column("LOCATION")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Location { get; set; }

    [Column("STATUS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("BOOKEDAT", TypeName = "DATE")]
    public DateTime? Bookedat { get; set; }

    [InverseProperty("Appointment")]
    public virtual ICollection<Consultationnote> Consultationnotes { get; set; } = new List<Consultationnote>();

    [ForeignKey("Doctorid")]
    [InverseProperty("Appointments")]
    public virtual Doctor Doctor { get; set; } = null!;

    [ForeignKey("Patientid")]
    [InverseProperty("Appointments")]
    public virtual Patient Patient { get; set; } = null!;

    [InverseProperty("Appointment")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
