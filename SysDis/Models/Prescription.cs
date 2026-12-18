namespace SysDis.Models;

public abstract class Prescription {
   public int Id { get; set; }
   public int PatientId { get; set; }
   public int DoctorId { get; set; }
   public Doctor? Doctor { get; set; }
   public bool IsExecuted { get; set; } = false; 
   public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class MedicationPrescription : Prescription {
   public string MedicationName { get; set; } = string.Empty;
   public bool IsInjection { get; set; }          
   public int? InjectionQuantity { get; set; }    
   public decimal? TabletDosage { get; set; }     
   public int? DaysCount { get; set; }            
}

public class ProcedurePrescription : Prescription {
   public string ProcedureName { get; set; } = string.Empty;
   public string Category { get; set; } = string.Empty;      
}