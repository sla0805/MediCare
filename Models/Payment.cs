using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("PAYMENTS")]
public partial class Payment
{
    [Key]
    [Column("PAYMENTID")]
    [Precision(10)]
    public int Paymentid { get; set; }

    [Column("APPOINTMENTID")]
    [Precision(10)]
    public int Appointmentid { get; set; }

    [Column("AMOUNT", TypeName = "NUMBER(10,2)")]
    public decimal? Amount { get; set; }

    [Column("PAYMENTDATE", TypeName = "DATE")]
    public DateTime? Paymentdate { get; set; }

    [Column("PAYMENTMETHOD")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Paymentmethod { get; set; }

    [Column("PAYMENTSTATUS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Paymentstatus { get; set; }

    [ForeignKey("Appointmentid")]
    [InverseProperty("Payments")]
    public virtual Appointment Appointment { get; set; } = null!;
}
