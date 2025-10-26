using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Models;

public partial class MediCareContext : DbContext
{
    public MediCareContext()
    {
    }

    public MediCareContext(DbContextOptions<MediCareContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Consultationnote> Consultationnotes { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<Doctorschedule> Doctorschedules { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("User Id=admin;Password=abc;Data Source=localhost:1521/xe;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("ADMIN")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Appointmentid).HasName("SYS_C008381");

            entity.Property(e => e.Bookedat).HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.Status).HasDefaultValueSql("'Pending'");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_APPOINTMENT_DOCTOR");

            entity.HasOne(d => d.Patient).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_APPOINTMENT_PATIENT");
        });

        modelBuilder.Entity<Consultationnote>(entity =>
        {
            entity.HasKey(e => e.Noteid).HasName("SYS_C008392");

            entity.Property(e => e.Updatedat).HasDefaultValueSql("SYSDATE");

            entity.HasOne(d => d.Appointment).WithMany(p => p.Consultationnotes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NOTES_APPOINTMENT");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Consultationnotes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NOTES_DOCTOR");

            entity.HasOne(d => d.Patient).WithMany(p => p.Consultationnotes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NOTES_PATIENT");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Doctorid).HasName("SYS_C008370");

            entity.Property(e => e.Status).HasDefaultValueSql("'Available'");

            entity.HasOne(d => d.User).WithMany(p => p.Doctors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DOCTOR_USER");
        });

        modelBuilder.Entity<Doctorschedule>(entity =>
        {
            entity.HasKey(e => e.Scheduleid).HasName("SYS_C008408");

            entity.Property(e => e.Isactive).HasDefaultValueSql("1");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Doctorschedules)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SCHEDULE_DOCTOR");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.Feedbackid).HasName("SYS_C008414");

            entity.Property(e => e.Feedbackdate).HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.Rating).HasDefaultValueSql("0 ");

            entity.HasOne(d => d.Patient).WithMany(p => p.Feedbacks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FEEDBACK_PATIENT");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Patientid).HasName("SYS_C008375");

            entity.HasOne(d => d.User).WithMany(p => p.Patients)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PATIENT_USER");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Paymentid).HasName("SYS_C008386");

            entity.Property(e => e.Paymentdate).HasDefaultValueSql("SYSDATE");
            entity.Property(e => e.Paymentstatus).HasDefaultValueSql("'Pending'");

            entity.HasOne(d => d.Appointment).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PAYMENT_APPOINTMENT");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("SYS_C008363");

            entity.Property(e => e.Createdat).HasDefaultValueSql("SYSDATE\n");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
