namespace Hospital.Presentation;

using System.Drawing;
using System.Windows.Forms;
using Hospital.BusinessObjects;
using Hospital.Services;

public sealed partial class RecordForm : Form
{
    private readonly IHospitalService _service;
    private readonly Patient _patient;

    private TextBox _txtSummary = null!;
    private ListBox _lstAppointments = null!;
    private ComboBox _cbCategory = null!;
    private TextBox _txtTitle = null!;
    private TextBox _txtInjectionOrDosage = null!;
    private TextBox _txtDays = null!;
    private RadioButton _rbNurse = null!;
    private RadioButton _rbDoctor = null!;
    private TextBox _txtPerformer = null!;

    public RecordForm(IHospitalService service, Patient patient)
    {
        _service = service;
        _patient = patient;
        BuildUi();
        RefreshRecord();
    }

    private void BuildUi()
    {
        Text = $"ЭМК пациента — {_patient.FullName}";
        ClientSize = new Size(980, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiHelper.SurfaceColor;
        Font = UiHelper.BodyFont;

        var grpCard = new GroupBox
        {
            Text = "Электронная медицинская карта",
            Location = new Point(16, 14),
            Size = new Size(470, 150),
            BackColor = Color.White
        };
        _txtSummary = new TextBox
        {
            Location = new Point(14, 24),
            Size = new Size(442, 114),
            Multiline = true,
            ReadOnly = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.None
        };
        grpCard.Controls.Add(_txtSummary);

        var grpApps = new GroupBox
        {
            Text = "Назначения в ЭМК",
            Location = new Point(16, 174),
            Size = new Size(470, 325),
            BackColor = Color.White
        };
        _lstAppointments = new ListBox
        {
            Location = new Point(14, 26),
            Size = new Size(442, 282)
        };
        grpApps.Controls.Add(_lstAppointments);

        var grpExec = new GroupBox
        {
            Text = "Исполнение выбранного назначения",
            Location = new Point(16, 508),
            Size = new Size(470, 96),
            BackColor = Color.White
        };
        _rbNurse = new RadioButton { Text = "Медсестра (медикаменты)", Location = new Point(14, 24), Checked = true, AutoSize = true };
        _rbDoctor = new RadioButton { Text = "Врач (диагн. / профил.)", Location = new Point(220, 24), AutoSize = true };
        _txtPerformer = new TextBox { Location = new Point(14, 54), Width = 295, PlaceholderText = "ФИО исполнителя" };
        var btnExec = UiHelper.MakePrimaryButton("Выполнить", new Point(320, 52), new Size(136, 30));
        btnExec.Click += (_, _) => ExecuteSelectedAppointment();
        grpExec.Controls.AddRange(new Control[] { _rbNurse, _rbDoctor, _txtPerformer, btnExec });

        var grpAdd = new GroupBox
        {
            Text = "Новое назначение врача",
            Location = new Point(502, 14),
            Size = new Size(462, 360),
            BackColor = Color.White
        };

        grpAdd.Controls.Add(new Label { Text = "Вид назначения:", Location = new Point(16, 28), AutoSize = true });
        _cbCategory = new ComboBox
        {
            Location = new Point(16, 50),
            Width = 430,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cbCategory.Items.AddRange(new object[]
        {
            "Медикаментозное: Инъекции",
            "Медикаментозное: Таблетки",
            "Диагностическое (анализ, УЗИ, КТ, ФГДС...)",
            "Профилактическое (массаж, ЛФК...)"
        });
        _cbCategory.SelectedIndex = 0;
        _cbCategory.SelectedIndexChanged += (_, _) => SyncAppointmentInputs();

        grpAdd.Controls.Add(new Label { Text = "Наименование назначения / препарата:", Location = new Point(16, 90), AutoSize = true });
        _txtTitle = new TextBox { Location = new Point(16, 112), Width = 430 };

        grpAdd.Controls.Add(new Label { Text = "Для инъекций — количество; для таблеток — дозировка:", Location = new Point(16, 152), AutoSize = true });
        _txtInjectionOrDosage = new TextBox { Location = new Point(16, 174), Width = 430 };

        grpAdd.Controls.Add(new Label { Text = "Для таблеток — количество дней приёма:", Location = new Point(16, 214), AutoSize = true });
        _txtDays = new TextBox { Location = new Point(16, 236), Width = 430 };

        var btnAdd = UiHelper.MakePrimaryButton("Добавить назначение", new Point(16, 290), new Size(430, 40));
        btnAdd.Click += (_, _) => AddAppointment();

        grpAdd.Controls.AddRange(new Control[] { _cbCategory, _txtTitle, _txtInjectionOrDosage, _txtDays, btnAdd });

        var grpDischarge = new GroupBox
        {
            Text = "Завершение лечения и выписка",
            Location = new Point(502, 386),
            Size = new Size(462, 218),
            BackColor = Color.White
        };

        var btnDischarge = UiHelper.MakeSecondaryButton("Выписать пациента и сформировать эпикриз", new Point(16, 32), new Size(430, 42));
        btnDischarge.Click += (_, _) => DischargeAndShowSummary();

        var btnSaveSummary = UiHelper.MakeSecondaryButton("Сохранить эпикриз в текстовый файл (.txt)", new Point(16, 86), new Size(430, 42));
        btnSaveSummary.Click += (_, _) => SaveDischargeSummaryToFile();

        var btnClose = UiHelper.MakeSecondaryButton("Закрыть окно", new Point(16, 150), new Size(430, 36));
        btnClose.Click += (_, _) => Close();

        grpDischarge.Controls.AddRange(new Control[] { btnDischarge, btnSaveSummary, btnClose });

        Controls.AddRange(new Control[] { grpCard, grpApps, grpExec, grpAdd, grpDischarge });
        SyncAppointmentInputs();
    }

    private void SyncAppointmentInputs()
    {
        int idx = _cbCategory.SelectedIndex;
        _txtInjectionOrDosage.Enabled = idx is 0 or 1;
        _txtDays.Enabled = idx == 1;
        if (!_txtDays.Enabled) _txtDays.Clear();
        if (!_txtInjectionOrDosage.Enabled) _txtInjectionOrDosage.Clear();
    }

    private void AddAppointment()
    {
        var app = new Appointment { Title = _txtTitle.Text.Trim() };
        switch (_cbCategory.SelectedIndex)
        {
            case 0:
                app.Category = AppointmentCategory.Medication;
                app.MedicationKind = MedicationKind.Injection;
                if (int.TryParse(_txtInjectionOrDosage.Text.Trim(), out int inj))
                    app.InjectionCount = inj;
                break;
            case 1:
                app.Category = AppointmentCategory.Medication;
                app.MedicationKind = MedicationKind.Tablets;
                app.Dosage = _txtInjectionOrDosage.Text.Trim();
                if (int.TryParse(_txtDays.Text.Trim(), out int days))
                    app.DaysCount = days;
                break;
            case 2:
                app.Category = AppointmentCategory.Diagnostic;
                break;
            default:
                app.Category = AppointmentCategory.Preventive;
                break;
        }

        var res = _service.AddAppointment(_patient.Id, app);
        MessageBox.Show(res.Message, res.Ok ? "Успешно" : "Ошибка", MessageBoxButtons.OK,
            res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.Ok)
        {
            _txtTitle.Clear();
            _txtInjectionOrDosage.Clear();
            _txtDays.Clear();
            RefreshRecord();
        }
    }

    private void ExecuteSelectedAppointment()
    {
        if (_lstAppointments.SelectedItem is not AppointmentRow row)
        {
            MessageBox.Show("Выберите назначение из списка.", "Внимание");
            return;
        }

        var res = _service.ExecuteAppointment(_patient.Id, row.Appointment.Id, _txtPerformer.Text, _rbNurse.Checked);
        MessageBox.Show(res.Message, res.Ok ? "Выполнено" : "Ошибка", MessageBoxButtons.OK,
            res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.Ok) RefreshRecord();
    }

    private void RefreshRecord()
    {
        _lstAppointments.Items.Clear();
        var rec = _service.GetMedicalRecordByPatient(_patient.Id);
        if (rec is null)
        {
            _txtSummary.Text = "ЭМК не найдена.";
            return;
        }

        var depName = _service.GetDepartments().FirstOrDefault(d => d.Id == rec.DepartmentId)?.Name ?? "Не указано";
        var docName = _service.GetDoctors().FirstOrDefault(d => d.Id == rec.AttendingDoctorId)?.FullName ?? "Не указан";
        var status = rec.DischargeDate.HasValue
            ? $"Выписан ({rec.DischargeDate.Value:yyyy-MM-dd HH:mm})"
            : "Находится на лечении";

        _txtSummary.Text =
            $"Пациент: {_patient.FullName} (р. {_patient.BirthDate:yyyy-MM-dd}, полис: {_patient.PolicyNumber})\r\n" +
            $"Отделение: {depName} | Врач: {docName}\r\n" +
            $"Диагноз при поступлении: {rec.AdmissionDiagnosis}\r\n" +
            $"Поступил: {rec.AdmissionDate:yyyy-MM-dd HH:mm} | Статус: {status}";

        foreach (var app in rec.Appointments)
        {
            _lstAppointments.Items.Add(new AppointmentRow(app));
        }
    }

    private sealed record AppointmentRow(Appointment Appointment)
    {
        public override string ToString() => Appointment.Describe();
    }
}
