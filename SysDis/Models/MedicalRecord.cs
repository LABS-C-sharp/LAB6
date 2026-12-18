using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SysDis.Models;

public class MedicalRecord {
   public int PatientId { get; set; }
   public Patient? Patient { get; set; }
   public string Diagnosis { get; set; } = string.Empty;
   public DateTime AdmissionDate { get; set; }
   public DateTime? DischargeDate { get; set; }
   public string? Epicrisis { get; set; }
}