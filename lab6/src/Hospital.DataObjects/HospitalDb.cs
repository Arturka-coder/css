namespace Hospital.DataObjects;

using Hospital.BusinessObjects;

public sealed class HospitalDb
{
    public List<Department> Departments { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public List<Nurse> Nurses { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public List<MedicalRecord> MedicalRecords { get; set; } = new();
}
..