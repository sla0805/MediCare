using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace MediCare.Models;

[Table("PATIENTS")]
public partial class Patient
{
    [Key]
    [Column("PATIENTID")]
    [Precision(10)]
    public int Patientid { get; set; }

    [Column("USERID")]
    [Precision(10)]
    public int Userid { get; set; }

    
    [Column("FULLNAME")]
    [StringLength(100)]
    [Unicode(false)]
    [Required(ErrorMessage = "Full name is required.")]
    public string Fullname { get; set; } = null!;

    [Column("DATEOFBIRTH", TypeName = "DATE")]
    public DateTime? Dateofbirth { get; set; }

    [Column("ADDRESS")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Address { get; set; }

    [Column("CONTACTNUMBER")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Contactnumber { get; set; }

    [Column("GENDER")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [Column("MEDICALHISTORY", TypeName = "CLOB")]
    public string? Medicalhistory { get; set; }

    [Column("MEDICALDOCUMENTS", TypeName = "BLOB")]
    public byte[]? Medicaldocuments { get; set; }


    [InverseProperty("Patient")]
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [InverseProperty("Patient")]
    public virtual ICollection<Consultationnote> Consultationnotes { get; set; } = new List<Consultationnote>();

    [InverseProperty("Patient")]
    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    [ForeignKey("Userid")]
    [InverseProperty("Patients")]
    public virtual User User { get; set; } = null!;
}
