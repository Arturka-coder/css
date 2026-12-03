namespace Hospital.Services;

using Hospital.BusinessObjects;
using Hospital.DataObjects;

public sealed class HospitalService : IHospitalService
{
    private readonly IRepository _repository;

    public HospitalService(IRepository repository)
    {
        _repository = repository;
    }

    public List<Department> GetDepartments() => _repository.GetDepartments();
    public List<Doctor> GetDoctors() => _repository.GetDoctors();
    public List<Nurse> GetNurses() => _repository.GetNurses();
    public List<Patient> GetPatients() => _repository.GetPatients();

    public MedicalRecord? GetMedicalRecordByPatient(Guid patientId) =>
        _repository.GetMedicalRecords().FirstOrDefault(r => r.PatientId == patientId);

    public (bool Ok, string Message, Doctor? Doctor) AddDoctor(string fullName, string specialization, bool isOnDuty)
    {
        var doctor = new Doctor
        {
            FullName = fullName.Trim(),
            Specialization = specialization.Trim(),
            IsOnDuty = isOnDuty
        };

        if (!doctor.IsValid())
            return (false, string.Join("; ", doctor.Errors), null);

        var db = _repository.Load();
        db.Doctors.Add(doctor);
        _repository.Save(db);

        return (true, $"Врач {doctor.FullName} ({doctor.Specialization}) добавлен.", doctor);
    }

    public (bool Ok, string Message, Nurse? Nurse) AddNurse(string fullName)
    {
        var nurse = new Nurse
        {
            FullName = fullName.Trim()
        };

        if (!nurse.IsValid())
            return (false, string.Join("; ", nurse.Errors), null);

        var db = _repository.Load();
        db.Nurses.Add(nurse);
        _repository.Save(db);

        return (true, $"Медсестра {nurse.FullName} добавлена.", nurse);
    }

    public (bool Ok, string Message, Patient? Patient, MedicalRecord? Record) AdmitAndExaminePatient(
        string fullName,
        DateTime birthDate,
        string policyNumber,
        string admissionDiagnosis,
        Guid departmentId,
        Guid attendingDoctorId)
    {
        var db = _repository.Load();
        if (db.Departments.All(d => d.Id != departmentId))
            return (false, "Выбранное отделение не найдено.", null, null);

        if (db.Doctors.All(d => d.Id != attendingDoctorId))
            return (false, "Выбранный врач не найден.", null, null);

        var patient = new Patient
        {
            FullName = fullName,
            BirthDate = birthDate,
            PolicyNumber = policyNumber
        };
        if (!patient.IsValid())
            return (false, string.Join("; ", patient.Errors), null, null);

        var record = new MedicalRecord
        {
            PatientId = patient.Id,
            AdmissionDiagnosis = admissionDiagnosis,
            AdmissionDate = DateTime.Now,
            DepartmentId = departmentId,
            AttendingDoctorId = attendingDoctorId
        };
        if (!record.IsValid())
            return (false, string.Join("; ", record.Errors), null, null);

        db.Patients.Add(patient);
        db.MedicalRecords.Add(record);
        _repository.Save(db);

        return (true, "Пациент осмотрен, ЭМК создана, пациент направлен в отделение.", patient, record);
    }

    public (bool Ok, string Message) AddAppointment(Guid patientId, Appointment appointment)
    {
        if (!appointment.ValidateDetails(out var validationError))
            return (false, validationError);

        var db = _repository.Load();
        var record = db.MedicalRecords.FirstOrDefault(r => r.PatientId == patientId);
        if (record is null)
            return (false, "ЭМК пациента не найдена.");

        if (record.DischargeDate is not null)
            return (false, "Пациент уже выписан, новые назначения добавить нельзя.");

        record.Appointments.Add(appointment);
        _repository.Save(db);
        return (true, "Назначение добавлено в ЭМК.");
    }

    public (bool Ok, string Message) ExecuteAppointment(Guid patientId, Guid appointmentId, string performerName, bool isNurse)
    {
        if (string.IsNullOrWhiteSpace(performerName))
            return (false, "Укажите ФИО исполнителя.");

        var db = _repository.Load();
        var record = db.MedicalRecords.FirstOrDefault(r => r.PatientId == patientId);
        if (record is null)
            return (false, "ЭМК пациента не найдена.");

        var appointment = record.Appointments.FirstOrDefault(a => a.Id == appointmentId);
        if (appointment is null)
            return (false, "Назначение не найдено.");

        if (appointment.IsCompleted)
            return (false, "Назначение уже выполнено.");

        if (appointment.Category == AppointmentCategory.Medication && !isNurse)
            return (false, "Медикаментозные назначения должна выполнять медсестра.");

        if (appointment.Category != AppointmentCategory.Medication && isNurse)
            return (false, "Диагностические и профилактические назначения выполняет врач.");

        appointment.IsCompleted = true;
        appointment.ExecutedBy = isNurse ? $"Медсестра {performerName}" : $"Врач {performerName}";
        appointment.ExecutedAt = DateTime.Now;

        _repository.Save(db);
        return (true, "Запись о выполнении внесена в ЭМК.");
    }

    public (bool Ok, string Message, DischargeSummary? Summary) DischargePatient(Guid patientId)
    {
        var db = _repository.Load();
        var patient = db.Patients.FirstOrDefault(p => p.Id == patientId);
        var record = db.MedicalRecords.FirstOrDefault(r => r.PatientId == patientId);

        if (patient is null || record is null)
            return (false, "Пациент или его ЭМК не найдены.", null);

        var departmentName = db.Departments.FirstOrDefault(d => d.Id == record.DepartmentId)?.Name ?? "Не указано";
        var doctorName = db.Doctors.FirstOrDefault(d => d.Id == record.AttendingDoctorId)?.FullName ?? "Не указан";

        record.DischargeDate = DateTime.Now;

        var summary = new DischargeSummary
        {
            PatientId = patient.Id,
            PatientFullName = patient.FullName,
            AdmissionDate = record.AdmissionDate,
            DischargeDate = record.DischargeDate.Value,
            AdmissionDiagnosis = record.AdmissionDiagnosis,
            DepartmentName = departmentName,
            AttendingDoctorName = doctorName,
            CompletedAppointments = record.Appointments
                .Where(a => a.IsCompleted)
                .Select(a => a.Describe())
                .ToList()
        };

        record.DischargeSummary = summary;
        _repository.Save(db);

        return (true, "Пациент выписан, выписной эпикриз сформирован.", summary);
    }
}
