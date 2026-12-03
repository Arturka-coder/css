namespace Hospital.DataObjects.Repositories;

using System.Text.Json;
using Hospital.BusinessObjects;

public sealed class HospitalRepository : IRepository
{
    private readonly string _filePath;
    private HospitalDb _cache;

    public HospitalRepository(string filePath = "hospital_data.json")
    {
        _filePath = filePath;
        _cache = LoadInternal();
    }

    public HospitalDb Load() => _cache;

    public void Save(HospitalDb db)
    {
        _cache = db;
        var json = JsonSerializer.Serialize(_cache, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    private HospitalDb LoadInternal()
    {
        if (!File.Exists(_filePath))
        {
            var seed = CreateSeedData();
            Save(seed);
            return seed;
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<HospitalDb>(json) ?? CreateSeedData();
    }

    private static HospitalDb CreateSeedData()
    {
        var db = new HospitalDb();
        db.Departments.AddRange(new[]
        {
            new Department("Кардиологическое отделение"),
            new Department("Хирургическое отделение"),
            new Department("Неврологическое отделение")
        });

        db.Doctors.AddRange(new[]
        {
            new Doctor { FullName = "Иванов И.И.", Specialization = "Дежурный врач / Терапевт", IsOnDuty = true },
            new Doctor { FullName = "Петрова А.С.", Specialization = "Кардиолог", IsOnDuty = false },
            new Doctor { FullName = "Смирнов Д.В.", Specialization = "Хирург", IsOnDuty = false },
            new Doctor { FullName = "Кузнецова Е.М.", Specialization = "Невролог", IsOnDuty = false }
        });

        db.Nurses.AddRange(new[]
        {
            new Nurse { FullName = "Соколова М.П." },
            new Nurse { FullName = "Морозова О.Н." }
        });

        return db;
    }

    public List<Department> GetDepartments() => _cache.Departments;
    public List<Doctor> GetDoctors() => _cache.Doctors;
    public List<Nurse> GetNurses() => _cache.Nurses;
    public List<Patient> GetPatients() => _cache.Patients;
    public List<MedicalRecord> GetMedicalRecords() => _cache.MedicalRecords;
}
