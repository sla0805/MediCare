using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

[Table("USERS")]
[Index("Username", Name = "SYS_C008364", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("USERID")]
    [Precision(10)]
    public int Userid { get; set; }

    [Column("USERNAME")]
    [StringLength(50)]
    [Unicode(false)]
    public string Username { get; set; } = null!;

    [Column("PASSWORDHASH")]
    [StringLength(255)]
    [Unicode(false)]
    public string Passwordhash { get; set; } = null!;

    [Column("ROLE")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Role { get; set; }

    [Column("EMAIL")]
    [StringLength(100)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("PHONE")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [Column("CREATEDAT", TypeName = "DATE")]
    public DateTime? Createdat { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    [InverseProperty("User")]
    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
