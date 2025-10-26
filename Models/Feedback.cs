using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("FEEDBACK")]
public partial class Feedback
{
    [Key]
    [Column("FEEDBACKID")]
    [Precision(10)]
    public int Feedbackid { get; set; }

    [Column("PATIENTID")]
    [Precision(10)]
    public int Patientid { get; set; }

    [Column("COMMENTS")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Comments { get; set; }

    [Column("RATING")]
    [Precision(1)]
    public bool? Rating { get; set; }

    [Column("FEEDBACKDATE", TypeName = "DATE")]
    public DateTime? Feedbackdate { get; set; }

    [ForeignKey("Patientid")]
    [InverseProperty("Feedbacks")]
    public virtual Patient Patient { get; set; } = null!;
}
