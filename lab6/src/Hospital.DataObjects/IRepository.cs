namespace Hospital.DataObjects;

using Hospital.BusinessObjects;

public interface IRepository
{
    HospitalDb Load();
    void Save(HospitalDb db);
    List<Department> GetDepartments();
    List<Doctor> GetDoctors();
    List<Nurse> GetNurses();
    List<Patient> GetPatients();
    List<MedicalRecord> GetMedicalRecords();
}
