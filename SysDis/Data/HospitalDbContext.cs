// Data/HospitalDbContext.cs
using Microsoft.EntityFrameworkCore;
using SysDis.Models;
using System.Reflection.Emit;

namespace SysDis.Data;

public class HospitalDbContext : DbContext {
   public DbSet<Patient> Patients => Set<Patient>();
   public DbSet<Doctor> Doctors => Set<Doctor>();
   public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
   public DbSet<MedicationPrescription> MedicationPrescriptions => Set<MedicationPrescription>();
   public DbSet<ProcedurePrescription> ProcedurePrescriptions => Set<ProcedurePrescription>();

   protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
      optionsBuilder.UseSqlite("Data Source=hospital.db");
   }

   protected override void OnModelCreating(ModelBuilder modelBuilder) {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<MedicalRecord>()
      .HasKey(r => r.PatientId);

      modelBuilder.Entity<Patient>()
         .HasOne<MedicalRecord>()
         .WithOne(r => r.Patient)
         .HasForeignKey<MedicalRecord>(r => r.PatientId);


      modelBuilder.Entity<Doctor>().HasData(
          new Doctor { Id = 1, FullName = "Петров П. П.", Specialization = "Кардиолог" },
          new Doctor { Id = 2, FullName = "Иванова А. С.", Specialization = "Диагност" },
          new Doctor { Id = 3, FullName = "Сидоров В. В.", Specialization = "Реабилитолог" },
          new Doctor { Id = 4, FullName = "Боярин Ф. С.", Specialization = "Проктолог"}
      );
   }
}