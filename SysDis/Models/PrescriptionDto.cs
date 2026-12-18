namespace SysDis.Models;

public class PrescriptionDto {
   public int Id { get; set; }
   public string DoctorFullName { get; set; } = string.Empty;
   public string Category { get; set; } = string.Empty;
   public string Name { get; set; } = string.Empty;
   public string Details { get; set; } = string.Empty;
   public bool IsExecuted { get; set; }
   public DateTime CreatedAt { get; set; }
}