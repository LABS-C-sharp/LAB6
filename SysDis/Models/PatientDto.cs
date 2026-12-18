namespace SysDis.Models;

public class PatientDto {
   public int Id { get; set; }
   public string FullName { get; set; } = string.Empty;
   public string Department { get; set; } = string.Empty;
   public string Diagnosis { get; set; } = string.Empty;
}