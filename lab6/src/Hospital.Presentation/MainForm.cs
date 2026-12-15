namespace Hospital.Presentation;

using System.Drawing;
using System.Windows.Forms;
using Hospital.BusinessObjects;
using Hospital.Services;

public sealed class MainForm : Form
{
    private readonly IHospitalService _service;

    private ListBox _lstPatients = null!;
    private ComboBox _cbDepartments = null!;
    private ComboBox _cbDoctors = null!;
    private TextBox _txtFullName = null!;
    private DateTimePicker _dtpBirthDate = null!;
    private TextBox _txtPolicy = null!;
    private TextBox _txtDiagnosis = null!;

    private ListBox _lstDoctors = null!;
    private ListBox _lstNurses = null!;
    private TextBox _txtDocName = null!;
    private TextBox _txtDocSpec = null!;
    private CheckBox _chkDocDuty = null!;
    private TextBox _txtNurseName = null!;

    public MainForm(IHospitalService service)
    {
        _service = service;
        BuildUi();
        ReloadAll();
    }

    private void BuildUi()
    {
        Text = "ИС «Больница» — Многоуровневая архитектура";
        ClientSize = new Size(1020, 650);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UiHelper.SurfaceColor;
        Font = UiHelper.BodyFont;

        var lblHeader = new Label
        {
            Text = "Стационар и Электронные медицинские карты (ЭМК)",
            Font = UiHelper.TitleFont,
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(18, 12),
            AutoSize = true
        };

        var tabs = new TabControl
        {
            Location = new Point(18, 46),
            Size = new Size(984, 586)
        };

        var tabAdmit = new TabPage("Пациенты и госпитализация");

        var grpPatients = new GroupBox
        {
            Text = "Пациенты в системе",
            Location = new Point(16, 16),
            Size = new Size(450, 515),
            BackColor = Color.White
        };

        _lstPatients = new ListBox
        {
            Location = new Point(16, 28),
            Size = new Size(418, 415),
            Font = UiHelper.BodyFont
        };
        _lstPatients.DoubleClick += (_, _) => OpenSelectedRecord();

        var btnOpenRecord = UiHelper.MakePrimaryButton("Открыть ЭМК и лечение", new Point(16, 455), new Size(205, 40));
        btnOpenRecord.Click += (_, _) => OpenSelectedRecord();

        var btnRefresh = UiHelper.MakeSecondaryButton("Обновить", new Point(230, 455), new Size(204, 40));
        btnRefresh.Click += (_, _) => ReloadAll();

        grpPatients.Controls.AddRange(new Control[] { _lstPatients, btnOpenRecord, btnRefresh });

        var grpAdmit = new GroupBox
        {
            Text = "Первичный осмотр дежурным врачом и госпитализация",
            Location = new Point(484, 16),
            Size = new Size(470, 515),
            BackColor = Color.White
        };

        int y = 30;
        grpAdmit.Controls.Add(new Label { Text = "ФИО пациента:", Location = new Point(18, y), AutoSize = true });
        _txtFullName = new TextBox { Location = new Point(18, y + 22), Width = 430 };

        y += 62;
        grpAdmit.Controls.Add(new Label { Text = "Дата рождения:", Location = new Point(18, y), AutoSize = true });
        _dtpBirthDate = new DateTimePicker { Location = new Point(18, y + 22), Width = 200, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(-25) };

        grpAdmit.Controls.Add(new Label { Text = "Номер полиса / документа:", Location = new Point(238, y), AutoSize = true });
        _txtPolicy = new TextBox { Location = new Point(238, y + 22), Width = 210 };

        y += 62;
        grpAdmit.Controls.Add(new Label { Text = "Диагноз при поступлении:", Location = new Point(18, y), AutoSize = true });
        _txtDiagnosis = new TextBox { Location = new Point(18, y + 22), Width = 430 };

        y += 62;
        grpAdmit.Controls.Add(new Label { Text = "Отделение:", Location = new Point(18, y), AutoSize = true });
        _cbDepartments = new ComboBox { Location = new Point(18, y + 22), Width = 430, DropDownStyle = ComboBoxStyle.DropDownList };

        y += 62;
        grpAdmit.Controls.Add(new Label { Text = "Закрепляемый врач в отделении:", Location = new Point(18, y), AutoSize = true });
        _cbDoctors = new ComboBox { Location = new Point(18, y + 22), Width = 430, DropDownStyle = ComboBoxStyle.DropDownList };

        var btnAdmit = UiHelper.MakePrimaryButton("Создать ЭМК и госпитализировать", new Point(18, y + 72), new Size(430, 44));
        btnAdmit.Click += (_, _) => AdmitPatient();

        grpAdmit.Controls.AddRange(new Control[] { _txtFullName, _dtpBirthDate, _txtPolicy, _txtDiagnosis, _cbDepartments, _cbDoctors, btnAdmit });
        tabAdmit.Controls.AddRange(new Control[] { grpPatients, grpAdmit });

        var tabStaff = new TabPage("Врачи и медсёстры");

        var grpStaffLists = new GroupBox
        {
            Text = "Текущий персонал больницы",
            Location = new Point(16, 16),
            Size = new Size(470, 515),
            BackColor = Color.White
        };

        grpStaffLists.Controls.Add(new Label { Text = "Врачи:", Location = new Point(16, 26), Font = UiHelper.HeaderFont, AutoSize = true });
        _lstDoctors = new ListBox { Location = new Point(16, 50), Size = new Size(438, 210) };

        grpStaffLists.Controls.Add(new Label { Text = "Медсёстры:", Location = new Point(16, 272), Font = UiHelper.HeaderFont, AutoSize = true });
        _lstNurses = new ListBox { Location = new Point(16, 296), Size = new Size(438, 200) };

        grpStaffLists.Controls.AddRange(new Control[] { _lstDoctors, _lstNurses });

        var grpAddDoctor = new GroupBox
        {
            Text = "Добавить врача",
            Location = new Point(504, 16),
            Size = new Size(450, 250),
            BackColor = Color.White
        };
        _txtDocName = new TextBox { Location = new Point(18, 34), Width = 410, PlaceholderText = "ФИО врача" };
        _txtDocSpec = new TextBox { Location = new Point(18, 74), Width = 410, PlaceholderText = "Специализация (Кардиолог, Хирург, Невролог...)" };
        _chkDocDuty = new CheckBox { Text = "Дежурный врач", Location = new Point(18, 114), AutoSize = true };
        var btnAddDoc = UiHelper.MakePrimaryButton("Добавить врача", new Point(18, 154), new Size(410, 40));
        btnAddDoc.Click += (_, _) =>
        {
            var res = _service.AddDoctor(_txtDocName.Text, _txtDocSpec.Text, _chkDocDuty.Checked);
            MessageBox.Show(res.Message, res.Ok ? "Готово" : "Ошибка");
            if (res.Ok)
            {
                _txtDocName.Clear();
                _txtDocSpec.Clear();
                _chkDocDuty.Checked = false;
                ReloadAll();
            }
        };
        grpAddDoctor.Controls.AddRange(new Control[] { _txtDocName, _txtDocSpec, _chkDocDuty, btnAddDoc });

        var grpAddNurse = new GroupBox
        {
            Text = "Добавить медсестру",
            Location = new Point(504, 281),
            Size = new Size(450, 250),
            BackColor = Color.White
        };
        _txtNurseName = new TextBox { Location = new Point(18, 42), Width = 410, PlaceholderText = "ФИО медсестры" };
        var btnAddNurse = UiHelper.MakePrimaryButton("Добавить медсестру", new Point(18, 94), new Size(410, 40));
        btnAddNurse.Click += (_, _) =>
        {
            var res = _service.AddNurse(_txtNurseName.Text);
            MessageBox.Show(res.Message, res.Ok ? "Готово" : "Ошибка");
            if (res.Ok)
            {
                _txtNurseName.Clear();
                ReloadAll();
            }
        };
        grpAddNurse.Controls.AddRange(new Control[] { _txtNurseName, btnAddNurse });

        tabStaff.Controls.AddRange(new Control[] { grpStaffLists, grpAddDoctor, grpAddNurse });

        tabs.TabPages.AddRange(new[] { tabAdmit, tabStaff });
        Controls.AddRange(new Control[] { lblHeader, tabs });
    }

    private void AdmitPatient()
    {
        if (_cbDepartments.SelectedItem is not Department dep || _cbDoctors.SelectedItem is not Doctor doc)
        {
            MessageBox.Show("Выберите отделение и врача.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = _service.AdmitAndExaminePatient(
            _txtFullName.Text,
            _dtpBirthDate.Value,
            _txtPolicy.Text,
            _txtDiagnosis.Text,
            dep.Id,
            doc.Id);

        MessageBox.Show(res.Message, res.Ok ? "Успешно" : "Ошибка валидации", MessageBoxButtons.OK,
            res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.Ok)
        {
            _txtFullName.Clear();
            _txtPolicy.Clear();
            _txtDiagnosis.Clear();
            ReloadAll();
        }
    }

    private void OpenSelectedRecord()
    {
        if (_lstPatients.SelectedItem is not PatientOption opt)
        {
            MessageBox.Show("Выберите пациента из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new RecordForm(_service, opt.Patient);
        form.ShowDialog(this);
        ReloadAll();
    }

    private void ReloadAll()
    {
        _cbDepartments.DataSource = null;
        _cbDepartments.DataSource = _service.GetDepartments();
        _cbDepartments.DisplayMember = nameof(Department.Name);

        _cbDoctors.DataSource = null;
        _cbDoctors.DataSource = _service.GetDoctors();
        _cbDoctors.DisplayMember = nameof(Doctor.FullName);

        _lstPatients.Items.Clear();
        foreach (var p in _service.GetPatients())
        {
            var rec = _service.GetMedicalRecordByPatient(p.Id);
            var state = rec?.DischargeDate is not null ? "[Выписан]" : "[На лечении]";
            _lstPatients.Items.Add(new PatientOption(p, $"{state} {p.FullName} — {rec?.AdmissionDiagnosis ?? "без ЭМК"}"));
        }

        _lstDoctors.Items.Clear();
        foreach (var d in _service.GetDoctors())
        {
            var duty = d.IsOnDuty ? " (дежурный)" : string.Empty;
            _lstDoctors.Items.Add($"{d.FullName} — {d.Specialization}{duty}");
        }

        _lstNurses.Items.Clear();
        foreach (var n in _service.GetNurses())
        {
            _lstNurses.Items.Add(n.FullName);
        }
    }

    private sealed record PatientOption(Patient Patient, string Label)
    {
        public override string ToString() => Label;
    }
}
