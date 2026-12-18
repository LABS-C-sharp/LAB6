namespace SysDis.Models;

public class Patient {
   public int Id { get; set; }
   public string FullName { get; set; } = string.Empty;
   public string Department { get; set; } = string.Empty; // Кардиология, хирургия, неврология
}