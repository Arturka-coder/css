namespace Hospital.Services;

using Hospital.BusinessObjects;

public interface IHospitalService
{
    List<Department> GetDepartments();
    List<Doctor> GetDoctors();
    List<Nurse> GetNurses();
    List<Patient> GetPatients();
    MedicalRecord? GetMedicalRecordByPatient(Guid patientId);

    (bool Ok, string Message, Doctor? Doctor) AddDoctor(string fullName, string specialization, bool isOnDuty);
    (bool Ok, string Message, Nurse? Nurse) AddNurse(string fullName);

    (bool Ok, string Message, Patient? Patient, MedicalRecord? Record) AdmitAndExaminePatient(
        string fullName,
        DateTime birthDate,
        string policyNumber,
        string admissionDiagnosis,
        Guid departmentId,
        Guid attendingDoctorId);

    (bool Ok, string Message) AddAppointment(Guid patientId, Appointment appointment);
    (bool Ok, string Message) ExecuteAppointment(Guid patientId, Guid appointmentId, string performerName, bool isNurse);
    (bool Ok, string Message, DischargeSummary? Summary) DischargePatient(Guid patientId);
}
