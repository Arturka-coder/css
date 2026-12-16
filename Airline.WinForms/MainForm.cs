namespace Airline.WinForms;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AirlineProject.Data;
using AirlineProject.Models;
using AirlineProject.Services;

public sealed class MainForm : Form
{
    private readonly IAirlineRepository _repository;
    private readonly IAirlinesService _service;
    private readonly string _dataPath;

    private ComboBox _cbFilter = null!;
    private ListBox _lstAircrafts = null!;
    private TextBox _txtSummary = null!;

    private ComboBox _cbType = null!;
    private TextBox _txtModel = null!;
    private NumericUpDown _numPassengers = null!;
    private NumericUpDown _numCargoKg = null!;
    private NumericUpDown _numRangeKm = null!;

    public MainForm()
    {
        _dataPath = Path.Combine(AppContext.BaseDirectory, "aircrafts.txt");
        if (!File.Exists(_dataPath))
        {
            File.WriteAllText(_dataPath, string.Empty);
        }

        _repository = CreateRepository(_dataPath);
        var loaded = LoadAircrafts();
        _service = CreateService(_repository, loaded);

        BuildUi();
        RefreshList();
    }

    private static IAirlineRepository CreateRepository(string path)
    {
        var ctor = typeof(FileAirlineRepository).GetConstructor(new[] { typeof(string) });
        if (ctor is not null)
        {
            return (IAirlineRepository)ctor.Invoke(new object[] { path });
        }

        return (IAirlineRepository)Activator.CreateInstance(typeof(FileAirlineRepository))!;
    }

    private static IAirlinesService CreateService(IAirlineRepository repo, List<Aircraft> items)
    {
        foreach (var ctor in typeof(AirlineService).GetConstructors())
        {
            var p = ctor.GetParameters();
            if (p.Length == 0)
            {
                return (IAirlinesService)ctor.Invoke(Array.Empty<object>());
            }

            if (p.Length == 1)
            {
                var pt = p[0].ParameterType;
                if (pt.IsInstanceOfType(repo))
                    return (IAirlinesService)ctor.Invoke(new object[] { repo });
                if (pt.IsAssignableFrom(typeof(List<Aircraft>)))
                    return (IAirlinesService)ctor.Invoke(new object[] { items });
                if (pt.IsAssignableFrom(typeof(Aircraft[])))
                    return (IAirlinesService)ctor.Invoke(new object[] { items.ToArray() });
            }
        }

        return (IAirlinesService)Activator.CreateInstance(typeof(AirlineService))!;
    }

    private void BuildUi()
    {
        Text = "Авиакомпания — WinForms";
        ClientSize = new Size(980, 590);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UiTheme.BgColor;
        Font = UiTheme.BodyFont;

        var lblTitle = new Label
        {
            Text = "Управление авиапарком",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextColor,
            Location = new Point(18, 14),
            AutoSize = true
        };

        var grpList = new GroupBox
        {
            Text = "Парк воздушных судов",
            Location = new Point(18, 52),
            Size = new Size(520, 518),
            BackColor = UiTheme.CardColor
        };

        grpList.Controls.Add(new Label { Text = "Фильтр:", Location = new Point(16, 28), AutoSize = true });
        _cbFilter = new ComboBox
        {
            Location = new Point(78, 24),
            Width = 292,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cbFilter.Items.AddRange(new object[]
        {
            "Все типы",
            "Пассажирские (PassengerAircraft)",
            "Грузовые (CargoAircraft)",
            "Бизнес-джеты (BusinessJet)"
        });
        _cbFilter.SelectedIndex = 0;
        _cbFilter.SelectedIndexChanged += (_, _) => RefreshList();

        var btnRefresh = UiTheme.SecondaryButton("Обновить", new Point(382, 23), new Size(120, 28));
        btnRefresh.Click += (_, _) => RefreshList();

        _lstAircrafts = new ListBox
        {
            Location = new Point(16, 64),
            Size = new Size(486, 330)
        };

        _txtSummary = new TextBox
        {
            Location = new Point(16, 406),
            Size = new Size(486, 94),
            Multiline = true,
            ReadOnly = true,
            BackColor = UiTheme.BgColor,
            BorderStyle = BorderStyle.FixedSingle
        };

        grpList.Controls.AddRange(new Control[] { _cbFilter, btnRefresh, _lstAircrafts, _txtSummary });

        var grpAdd = new GroupBox
        {
            Text = "Добавить воздушное судно",
            Location = new Point(556, 52),
            Size = new Size(406, 518),
            BackColor = UiTheme.CardColor
        };

        int y = 32;
        grpAdd.Controls.Add(new Label { Text = "Тип судна:", Location = new Point(18, y), AutoSize = true });
        _cbType = new ComboBox
        {
            Location = new Point(18, y + 22),
            Width = 368,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cbType.Items.AddRange(new object[] { "PassengerAircraft", "CargoAircraft", "BusinessJet" });
        _cbType.SelectedIndex = 0;
        _cbType.SelectedIndexChanged += (_, _) => ToggleFields();

        y += 66;
        grpAdd.Controls.Add(new Label { Text = "Модель:", Location = new Point(18, y), AutoSize = true });
        _txtModel = new TextBox { Location = new Point(18, y + 22), Width = 368 };

        y += 66;
        grpAdd.Controls.Add(new Label { Text = "Пассажировместимость:", Location = new Point(18, y), AutoSize = true });
        _numPassengers = new NumericUpDown { Location = new Point(18, y + 22), Width = 368, Maximum = 1000 };

        y += 66;
        grpAdd.Controls.Add(new Label { Text = "Грузоподъёмность (кг):", Location = new Point(18, y), AutoSize = true });
        _numCargoKg = new NumericUpDown { Location = new Point(18, y + 22), Width = 368, Maximum = 500000 };

        y += 66;
        grpAdd.Controls.Add(new Label { Text = "Дальность полёта (км):", Location = new Point(18, y), AutoSize = true });
        _numRangeKm = new NumericUpDown { Location = new Point(18, y + 22), Width = 368, Maximum = 30000, Value = 2500 };

        var btnAdd = UiTheme.PrimaryButton("Добавить и сохранить", new Point(18, y + 72), new Size(368, 42));
        btnAdd.Click += (_, _) => AddAircraft();

        grpAdd.Controls.AddRange(new Control[] { _cbType, _txtModel, _numPassengers, _numCargoKg, _numRangeKm, btnAdd });

        Controls.AddRange(new Control[] { lblTitle, grpList, grpAdd });
        ToggleFields();
    }

    private void ToggleFields()
    {
        var t = _cbType.SelectedItem?.ToString();
        _numPassengers.Enabled = t is "PassengerAircraft" or "BusinessJet";
        _numCargoKg.Enabled = t is "CargoAircraft" or "BusinessJet";
        if (!_numPassengers.Enabled) _numPassengers.Value = 0;
        if (!_numCargoKg.Enabled) _numCargoKg.Value = 0;
    }

    private List<Aircraft> LoadAircrafts()
    {
        var m = typeof(IAirlineRepository).GetMethods()
            .FirstOrDefault(x => x.GetParameters().Length == 0 && typeof(IEnumerable).IsAssignableFrom(x.ReturnType));
        if (m?.Invoke(_repository, null) is IEnumerable seq)
        {
            return seq.OfType<Aircraft>().ToList();
        }
        return new List<Aircraft>();
    }

    private void SaveAircrafts(List<Aircraft> items)
    {
        var m = typeof(IAirlineRepository).GetMethods()
            .FirstOrDefault(x => x.GetParameters().Length == 1);
        m?.Invoke(_repository, new object[] { items });
    }

    private static void SetProp(object obj, object? val, params string[] names)
    {
        foreach (var n in names)
        {
            var p = obj.GetType().GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (p is not null && p.CanWrite && val is not null)
            {
                var targetType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                p.SetValue(obj, Convert.ChangeType(val, targetType));
                return;
            }
        }
    }

    private static string GetPropStr(object obj, params string[] names)
    {
        foreach (var n in names)
        {
            var p = obj.GetType().GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            var v = p?.GetValue(obj);
            if (v is not null && !string.IsNullOrWhiteSpace(v.ToString()))
                return v.ToString()!;
        }
        return obj.ToString() ?? obj.GetType().Name;
    }

    private void AddAircraft()
    {
        var model = _txtModel.Text.Trim();
        if (string.IsNullOrWhiteSpace(model))
        {
            MessageBox.Show("Введите модель судна.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Aircraft aircraft = _cbType.SelectedItem?.ToString() switch
        {
            "CargoAircraft" => (Aircraft)Activator.CreateInstance(typeof(CargoAircraft))!,
            "BusinessJet" => (Aircraft)Activator.CreateInstance(typeof(BusinessJet))!,
            _ => (Aircraft)Activator.CreateInstance(typeof(PassengerAircraft))!
        };

        SetProp(aircraft, model, "Model", "Name", "Title");
        SetProp(aircraft, (int)_numPassengers.Value, "PassengerCapacity", "Passengers", "MaxPassengers");
        SetProp(aircraft, (double)_numCargoKg.Value, "CargoCapacityKg", "CargoCapacity", "MaxCargoKg", "CargoKg");
        SetProp(aircraft, (double)_numRangeKm.Value, "RangeKm", "FlightRangeKm", "MaxRangeKm", "Range");

        var list = LoadAircrafts();
        list.Add(aircraft);
        SaveAircrafts(list);

        _txtModel.Clear();
        _numPassengers.Value = 0;
        _numCargoKg.Value = 0;
        RefreshList();
    }

    private void RefreshList()
    {
        var all = LoadAircrafts();
        IEnumerable<Aircraft> filtered = _cbFilter.SelectedIndex switch
        {
            1 => all.Where(a => a.GetType().Name.Contains("Passenger", StringComparison.OrdinalIgnoreCase)),
            2 => all.Where(a => a.GetType().Name.Contains("Cargo", StringComparison.OrdinalIgnoreCase)),
            3 => all.Where(a => a.GetType().Name.Contains("Business", StringComparison.OrdinalIgnoreCase)),
            _ => all
        };

        var shown = filtered.ToList();
        _lstAircrafts.Items.Clear();
        foreach (var item in shown)
        {
            _lstAircrafts.Items.Add($"[{item.GetType().Name}] {GetPropStr(item, "Model", "Name")}");
        }

        _txtSummary.Text = $"Всего судов в базе: {all.Count} | Отобрано по фильтру: {shown.Count}\r\nФайл данных: {_dataPath}";
    }
}
