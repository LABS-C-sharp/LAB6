namespace SysDis.Models;

public class ArchivedEpicrisisDto {
   public int PatientId { get; set; }
   public string PatientFullName { get; set; } = string.Empty;
   public string Department { get; set; } = string.Empty;
   public DateTime AdmissionDate { get; set; }
   public DateTime DischargeDate { get; set; }
   public string EpicrisisText { get; set; } = string.Empty;
}