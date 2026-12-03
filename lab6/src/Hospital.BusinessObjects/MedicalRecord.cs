namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public sealed class MedicalRecord : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public string AdmissionDiagnosis { get; set; } = string.Empty;
    public DateTime AdmissionDate { get; set; } = DateTime.Now;
    public DateTime? DischargeDate { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? AttendingDoctorId { get; set; }
    public List<Appointment> Appointments { get; set; } = new();
    public DischargeSummary? DischargeSummary { get; set; }

    public MedicalRecord()
    {
        AddRule(new RequiredRule(nameof(AdmissionDiagnosis), "Диагноз при поступлении обязателен."));
    }
}
