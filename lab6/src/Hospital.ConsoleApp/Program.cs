using System.Text;
using Hospital.BusinessObjects;
using Hospital.DataObjects.Repositories;
using Hospital.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var repository = new HospitalRepository("hospital_data.json");
IHospitalService service = new HospitalService(repository);

while (true)
{
    Console.WriteLine("\n=== ИНФОРМАЦИОННАЯ СИСТЕМА «БОЛЬНИЦА» ===");
    Console.WriteLine("1. Госпитализация, первичный осмотр и создание ЭМК");
    Console.WriteLine("2. Добавить назначение пациенту");
    Console.WriteLine("3. Выполнить назначение (медсестра / врач)");
    Console.WriteLine("4. Просмотреть ЭМК пациента");
    Console.WriteLine("5. Выписать пациента и сформировать эпикриз");
    Console.WriteLine("6. Добавить врача");
    Console.WriteLine("7. Добавить медсестру");
    Console.WriteLine("8. Показать список персонала");
    Console.WriteLine("0. Выход");
    Console.Write("Выбор: ");

    var choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1":
            AdmitFlow(service);
            break;
        case "2":
            AddAppointmentFlow(service);
            break;
        case "3":
            ExecuteAppointmentFlow(service);
            break;
        case "4":
            ShowRecordFlow(service);
            break;
        case "5":
            DischargeFlow(service);
            break;
        case "6":
            AddDoctorFlow(service);
            break;
        case "7":
            AddNurseFlow(service);
            break;
        case "8":
            ShowStaffFlow(service);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Неизвестный пункт меню.");
            break;
    }
}

static void AddDoctorFlow(IHospitalService service)
{
    Console.Write("ФИО врача: ");
    var fullName = Console.ReadLine() ?? string.Empty;

    Console.Write("Специализация (например, Кардиолог, Хирург, Дежурный врач): ");
    var spec = Console.ReadLine() ?? string.Empty;

    Console.Write("На дежурстве сегодня? (y/n): ");
    var dutyInput = Console.ReadLine()?.Trim().ToLowerInvariant();
    bool isOnDuty = dutyInput is "y" or "yes" or "д" or "да" or "1";

    var res = service.AddDoctor(fullName, spec, isOnDuty);
    Console.WriteLine(res.Message);
}

static void AddNurseFlow(IHospitalService service)
{
    Console.Write("ФИО медсестры: ");
    var fullName = Console.ReadLine() ?? string.Empty;

    var res = service.AddNurse(fullName);
    Console.WriteLine(res.Message);
}

static void ShowStaffFlow(IHospitalService service)
{
    Console.WriteLine("\n--- Врачи ---");
    var doctors = service.GetDoctors();
    for (int i = 0; i < doctors.Count; i++)
    {
        var dutyMark = doctors[i].IsOnDuty ? " [Дежурный]" : string.Empty;
        Console.WriteLine($"{i + 1}. {doctors[i].FullName} — {doctors[i].Specialization}{dutyMark}");
    }

    Console.WriteLine("\n--- Медсёстры ---");
    var nurses = service.GetNurses();
    for (int i = 0; i < nurses.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {nurses[i].FullName}");
    }
}

static Patient? SelectPatient(IHospitalService service)
{
    var patients = service.GetPatients();
    if (patients.Count == 0)
    {
        Console.WriteLine("В больнице пока нет пациентов.");
        return null;
    }

    for (int i = 0; i < patients.Count; i++)
        Console.WriteLine($"{i + 1}. {patients[i].FullName} (Полис: {patients[i].PolicyNumber})");

    Console.Write("Выберите номер пациента: ");
    return int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= patients.Count
        ? patients[idx - 1]
        : null;
}

static void AdmitFlow(IHospitalService service)
{
    var departments = service.GetDepartments();
    var doctors = service.GetDoctors();

    Console.Write("ФИО пациента: ");
    var fullName = Console.ReadLine() ?? string.Empty;

    Console.Write("Номер полиса: ");
    var policy = Console.ReadLine() ?? string.Empty;

    Console.Write("Диагноз при поступлении: ");
    var diagnosis = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Выберите отделение:");
    for (int i = 0; i < departments.Count; i++)
        Console.WriteLine($"{i + 1}. {departments[i].Name}");
    if (!int.TryParse(Console.ReadLine(), out int depIdx) || depIdx < 1 || depIdx > departments.Count)
    {
        Console.WriteLine("Некорректный выбор отделения.");
        return;
    }

    Console.WriteLine("Выберите лечащего врача в отделении:");
    for (int i = 0; i < doctors.Count; i++)
        Console.WriteLine($"{i + 1}. {doctors[i].FullName} ({doctors[i].Specialization})");
    if (!int.TryParse(Console.ReadLine(), out int docIdx) || docIdx < 1 || docIdx > doctors.Count)
    {
        Console.WriteLine("Некорректный выбор врача.");
        return;
    }

    var res = service.AdmitAndExaminePatient(
        fullName,
        DateTime.Today.AddYears(-25),
        policy,
        diagnosis,
        departments[depIdx - 1].Id,
        doctors[docIdx - 1].Id);

    Console.WriteLine(res.Message);
}

static void AddAppointmentFlow(IHospitalService service)
{
    var patient = SelectPatient(service);
    if (patient is null) return;

    Console.WriteLine("Категория назначения: 1 - Медикаментозное, 2 - Диагностическое, 3 - Профилактическое");
    var catInput = Console.ReadLine()?.Trim();

    var appointment = new Appointment();
    if (catInput == "1")
    {
        appointment.Category = AppointmentCategory.Medication;
        Console.WriteLine("Тип медикамента: 1 - Инъекции, 2 - Таблетки");
        var medType = Console.ReadLine()?.Trim();

        Console.Write("Название препарата: ");
        appointment.Title = Console.ReadLine() ?? string.Empty;

        if (medType == "1")
        {
            appointment.MedicationKind = MedicationKind.Injection;
            Console.Write("Количество инъекций: ");
            if (int.TryParse(Console.ReadLine(), out int cnt)) appointment.InjectionCount = cnt;
        }
        else if (medType == "2")
        {
            appointment.MedicationKind = MedicationKind.Tablets;
            Console.Write("Дозировка (например, 500 мг): ");
            appointment.Dosage = Console.ReadLine();
            Console.Write("Количество дней приёма: ");
            if (int.TryParse(Console.ReadLine(), out int days)) appointment.DaysCount = days;
        }
    }
    else if (catInput == "2")
    {
        appointment.Category = AppointmentCategory.Diagnostic;
        Console.Write("Название диагностики (например, УЗИ, КТ, анализ крови): ");
        appointment.Title = Console.ReadLine() ?? string.Empty;
    }
    else if (catInput == "3")
    {
        appointment.Category = AppointmentCategory.Preventive;
        Console.Write("Название процедуры (например, массаж, ЛФК): ");
        appointment.Title = Console.ReadLine() ?? string.Empty;
    }
    else
    {
        Console.WriteLine("Неверная категория.");
        return;
    }

    var res = service.AddAppointment(patient.Id, appointment);
    Console.WriteLine(res.Message);
}

static void ExecuteAppointmentFlow(IHospitalService service)
{
    var patient = SelectPatient(service);
    if (patient is null) return;

    var record = service.GetMedicalRecordByPatient(patient.Id);
    if (record is null || record.Appointments.Count == 0)
    {
        Console.WriteLine("Назначений нет.");
        return;
    }

    for (int i = 0; i < record.Appointments.Count; i++)
        Console.WriteLine($"{i + 1}. {record.Appointments[i].Describe()}");

    Console.Write("Номер назначения для выполнения: ");
    if (!int.TryParse(Console.ReadLine(), out int appIdx) || appIdx < 1 || appIdx > record.Appointments.Count)
    {
        Console.WriteLine("Неверный номер.");
        return;
    }

    Console.Write("Кто выполняет? (1 - Медсестра, 2 - Врач): ");
    var role = Console.ReadLine()?.Trim();
    bool isNurse = role == "1";

    Console.Write("ФИО исполнителя: ");
    var performer = Console.ReadLine() ?? string.Empty;

    var res = service.ExecuteAppointment(patient.Id, record.Appointments[appIdx - 1].Id, performer, isNurse);
    Console.WriteLine(res.Message);
}

static void ShowRecordFlow(IHospitalService service)
{
    var patient = SelectPatient(service);
    if (patient is null) return;

    var record = service.GetMedicalRecordByPatient(patient.Id);
    if (record is null)
    {
        Console.WriteLine("ЭМК не найдена.");
        return;
    }

    Console.WriteLine($"\nЭМК пациента: {patient.FullName}");
    Console.WriteLine($"Диагноз при поступлении: {record.AdmissionDiagnosis}");
    Console.WriteLine($"Дата поступления: {record.AdmissionDate:yyyy-MM-dd HH:mm}");
    Console.WriteLine($"Дата выписки: {(record.DischargeDate.HasValue ? record.DischargeDate.Value.ToString("yyyy-MM-dd HH:mm") : "На лечении")}");
    Console.WriteLine("Назначения:");
    foreach (var app in record.Appointments)
        Console.WriteLine("  * " + app.Describe());
}

static void DischargeFlow(IHospitalService service)
{
    var patient = SelectPatient(service);
    if (patient is null) return;

    var res = service.DischargePatient(patient.Id);
    Console.WriteLine(res.Message);
    if (res.Ok && res.Summary is not null)
    {
        Console.WriteLine();
        Console.WriteLine(res.Summary.FormatText());
    }
}
