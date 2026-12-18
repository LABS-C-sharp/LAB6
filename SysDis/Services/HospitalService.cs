// Services/HospitalService.cs
using Microsoft.EntityFrameworkCore;
using SysDis.Data;
using SysDis.Models;

namespace SysDis.Services;

public class HospitalService {
   private readonly HospitalDbContext _context;
   public HospitalService(HospitalDbContext context) {
      _context = context ?? throw new ArgumentNullException(nameof(context));
   }
   public async Task<List<PatientDto>> GetActivePatientDtosAsync() {
      return await _context.MedicalRecords   
         .Include(r => r.Patient)
         .Where(r => r.DischargeDate == null && r.Patient != null)
         .Select(r => new PatientDto
         {
            Id = r.Patient!.Id,
            FullName = r.Patient.FullName,
            Department = r.Patient.Department,
            Diagnosis = r.Diagnosis
         })
         .ToListAsync();
   }

   public async Task<List<Doctor>> GetDoctorsAsync() =>
       await _context.Doctors.ToListAsync();

   public async Task AddPatientAsync(Patient patient, string diagnosis) {
      try {
         _context.Patients.Add(patient);
         await _context.SaveChangesAsync();

         _context.MedicalRecords.Add(new MedicalRecord
         {
            PatientId = patient.Id,
            Diagnosis = diagnosis,
            AdmissionDate = DateTime.Now
         });
         await _context.SaveChangesAsync();
      }
      catch (Exception ex) {
         string detailedMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
         MessageBox.Show($"Детали ошибки: {detailedMessage}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
   }
   public async Task<List<PrescriptionDto>> GetPatientPrescriptionsDtoAsync(int patientId) {
      var meds = await _context.MedicationPrescriptions
          .Include(p => p.Doctor)
          .Where(p => p.PatientId == patientId)
          .Select(p => new PrescriptionDto
          {
             Id = p.Id,
             DoctorFullName = p.Doctor != null ? p.Doctor.FullName : "Не указан",
             Category = p.IsInjection ? "Медикаментозное (Инъекция)" : "Медикаментозное (Таблетки)",
             Name = p.MedicationName,
             Details = p.IsInjection ? $"Кол-во: {p.InjectionQuantity}" : $"Доза: {p.TabletDosage}, Дней: {p.DaysCount}",
             IsExecuted = p.IsExecuted,
             CreatedAt = p.CreatedAt
          })
          .ToListAsync();

      var procs = await _context.ProcedurePrescriptions
          .Include(p => p.Doctor)
          .Where(p => p.PatientId == patientId)
          .Select(p => new PrescriptionDto
          {
             Id = p.Id,
             DoctorFullName = p.Doctor != null ? p.Doctor.FullName : "Не указан",
             Category = p.Category,
             Name = p.ProcedureName,
             Details = "—",
             IsExecuted = p.IsExecuted,
             CreatedAt = p.CreatedAt
          })
          .ToListAsync();

      return [.. meds, .. procs];
   }

   public async Task AddPrescriptionAsync(Prescription prescription) {
      if (prescription is MedicationPrescription med) {
         _context.MedicationPrescriptions.Add(med);
      }
      else if (prescription is ProcedurePrescription proc) {
         _context.ProcedurePrescriptions.Add(proc);
      }

      await _context.SaveChangesAsync();
   }

   public async Task UpdatePrescriptionExecutionAsync(int id, bool isMedication, bool isExecuted) {
      if (isMedication) {
         var med = await _context.MedicationPrescriptions.FindAsync(id);
         if (med != null) {
            med.IsExecuted = isExecuted;
            await _context.SaveChangesAsync();
         }
      }
      else {
         var proc = await _context.ProcedurePrescriptions.FindAsync(id);
         if (proc != null) {
            proc.IsExecuted = isExecuted;
            await _context.SaveChangesAsync();
         }
      }
   }

   public async Task<string> GenerateEpicrisisAsync(int patientId) {
      var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == patientId);
      var record = await _context.MedicalRecords.FirstOrDefaultAsync(r => r.PatientId == patientId);

      if (patient == null || record == null)
         return "Данные пациента не найдены.";

      var prescriptions = await GetPatientPrescriptionsDtoAsync(patientId);

      var nl = Environment.NewLine;

      var epicrisis = $"--- ВЫПИСНОЙ ЭПИКРИЗ ---{nl}" +
                      $"Пациент: {patient.FullName}{nl}" +
                      $"Отделение: {patient.Department}{nl}" +
                      $"Период пребывания: {record.AdmissionDate.ToShortDateString()} — {DateTime.Now.ToShortDateString()}{nl}" +
                      $"Диагноз при поступлении: {record.Diagnosis}{nl}{nl}" +
                      $"Перечень назначений и выполненных мероприятий:{nl}";

      foreach (var p in prescriptions) {
         string status = p.IsExecuted ? "[Выполнено]" : "[Не выполнено]";
         epicrisis += $"- {p.Category}: {p.Name} ({p.Details}) | Врач: {p.DoctorFullName} {status}{nl}";
      }

      record.DischargeDate = DateTime.Now;
      record.Epicrisis = epicrisis;
      await _context.SaveChangesAsync();

      return epicrisis;
   }

   public async Task<List<ArchivedEpicrisisDto>> GetArchivedEpicrisesAsync() {
      return await _context.MedicalRecords
          .Include(r => r.Patient)
          .Where(r => r.DischargeDate != null)
          .Select(r => new ArchivedEpicrisisDto
          {
             PatientId = r.PatientId,
             PatientFullName = r.Patient != null ? r.Patient.FullName : "Неизвестно",
             Department = r.Patient != null ? r.Patient.Department : "Неизвестно",
             AdmissionDate = r.AdmissionDate,
             DischargeDate = r.DischargeDate!.Value,
             EpicrisisText = r.Epicrisis ?? "Эпикриз отсутствует"
          })
          .ToListAsync();
   }  
}