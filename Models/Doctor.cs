using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("DOCTORS")]
public partial class Doctor
{
    [Key]
    [Column("DOCTORID")]
    [Precision(10)]
    public int Doctorid { get; set; }

    [Column("USERID")]
    [Precision(10)]
    public int Userid { get; set; }

    [Column("FULLNAME")]
    [StringLength(100)]
    [Unicode(false)]
    public string Fullname { get; set; } = null!;

    [Column("SPECIALTY")]
    [StringLength(100)]
    [Unicode(false)]
    public string Specialty { get; set; } = null!;

    [Column("CONSULTATIONFEE", TypeName = "NUMBER(10,2)")]
    public decimal? Consultationfee { get; set; }

    [Column("CONTACTNUMBER")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Contactnumber { get; set; }

    [Column("LOCATION")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Location { get; set; }

    [Column("STATUS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [Column("BRIEFPROFILE")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Briefprofile { get; set; }

    [InverseProperty("Doctor")]
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [InverseProperty("Doctor")]
    public virtual ICollection<Consultationnote> Consultationnotes { get; set; } = new List<Consultationnote>();

    [InverseProperty("Doctor")]
    public virtual ICollection<Doctorschedule> Doctorschedules { get; set; } = new List<Doctorschedule>();

    [ForeignKey("Userid")]
    [InverseProperty("Doctors")]
    public virtual User User { get; set; } = null!;
}
