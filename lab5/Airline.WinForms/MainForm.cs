namespace Airline.WinForms;

using System;
using System.Collections.Generic;
using System.Drawing;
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

    private ComboBox _cbFilter = null!;
    private ListBox _lstAircrafts = null!;
    private TextBox _txtStats = null!;

    private ComboBox _cbType = null!;
    private TextBox _txtModel = null!;
    private NumericUpDown _numPassengers = null!;
    private NumericUpDown _numCargoKg = null!;
    private NumericUpDown _numRangeKm = null!;

    public MainForm()
    {
        _repository = CreateRepository();
        _service = CreateService(_repository);

        BuildUi();
        RefreshView();
    }

    private static IAirlineRepository CreateRepository()
    {
        var ctorWithPath = typeof(FileAirlineRepository).GetConstructor(new[] { typeof(string) });
        if (ctorWithPath is not null)
        {
            return (IAirlineRepository)ctorWithPath.Invoke(new object[] { "aircrafts.txt" });
        }
        return (IAirlineRepository)Activator.CreateInstance(typeof(FileAirlineRepository))!;
    }

    private static IAirlinesService CreateService(IAirlineRepository repo)
    {
        var ctor = typeof(AirlineService).GetConstructors().FirstOrDefault(c => c.GetParameters().Length == 1);
        if (ctor is not null)
        {
            return (IAirlinesService)ctor.Invoke(new object[] { repo });
        }
        return (IAirlinesService)Activator.CreateInstance(typeof(AirlineService))!;
    }

    private void BuildUi()
    {
        Text = "Авиакомпания — WinForms";
        ClientSize = new Size(980, 590);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UiTheme.BackgroundColor;
        Font = UiTheme.BodyFont;

        var lblTitle = new Label
        {
            Text = "Управление авиапарком",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            Location = new Point(18, 14),
            AutoSize = true
        };

        var grpFleet = new GroupBox
        {
            Text = "Список воздушных судов",
            Location = new Point(18, 52),
            Size = new Size(520, 518),
            BackColor = UiTheme.CardColor
        };

        grpFleet.Controls.Add(new Label
        {
            Text = "Фильтр:",
            Location = new Point(16, 28),
            AutoSize = true
        });

        _cbFilter = new ComboBox
        {
            Location = new Point(80, 24),
            Width = 290,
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
        _cbFilter.SelectedIndexChanged += (_, _) => RefreshView();

        var btnReload = UiTheme.CreateSecondaryButton("Обновить", new Point(382, 23), new Size(120, 28));
        btnReload.Click += (_, _) => RefreshView();

        _lstAircrafts = new ListBox
        {
            Location = new Point(16, 64),
            Size = new Size(486, 330),
            Font = UiTheme.BodyFont
        };

        _txtStats = new TextBox
        {
            Location = new Point(16, 406),
            Size = new Size(486, 94),
            Multiline = true,
            ReadOnly = true,
            BackColor = UiTheme.BackgroundColor,
            BorderStyle = BorderStyle.FixedSingle
        };

        grpFleet.Controls.AddRange(new Control[] { _cbFilter, btnReload, _lstAircrafts, _txtStats });

        var grpAdd = new GroupBox
        {
            Text = "Добавить судно",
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
        _cbType.SelectedIndexChanged += (_, _) => ToggleTypeFields();

        y += 66;
        grpAdd.Controls.Add(new Label { Text = "Модель / название:", Location = new Point(18, y), AutoSize = true });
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

        var btnAdd = UiTheme.CreatePrimaryButton("Добавить", new Point(18, y + 72), new Size(368, 42));
        btnAdd.Click += (_, _) => AddAircraft();

        grpAdd.Controls.AddRange(new Control[] { _cbType, _txtModel, _numPassengers, _numCargoKg, _numRangeKm, btnAdd });

        Controls.AddRange(new Control[] { lblTitle, grpFleet, grpAdd });
        ToggleTypeFields();
    }

    private void ToggleTypeFields()
    {
        var selectedType = _cbType.SelectedItem?.ToString();
        _numPassengers.Enabled = selectedType is "PassengerAircraft" or "BusinessJet";
        _numCargoKg.Enabled = selectedType is "CargoAircraft" or "BusinessJet";
        if (!_numPassengers.Enabled) _numPassengers.Value = 0;
        if (!_numCargoKg.Enabled) _numCargoKg.Value = 0;
    }

    private List<Aircraft> LoadAircraftsSafe()
    {
        var method = typeof(IAirlineRepository).GetMethods()
            .FirstOrDefault(m => m.GetParameters().Length == 0 && typeof(System.Collections.IEnumerable).IsAssignableFrom(m.ReturnType));
        if (method?.Invoke(_repository, null) is System.Collections.IEnumerable seq)
        {
            return seq.OfType<Aircraft>().ToList();
        }
        return new List<Aircraft>();
    }

    private void SaveAircraftsSafe(List<Aircraft> items)
    {
        var method = typeof(IAirlineRepository).GetMethods()
            .FirstOrDefault(m => m.GetParameters().Length == 1);
        method?.Invoke(_repository, new object[] { items });
    }

    private static void SetPropertyIfExists(object target, object? value, params string[] candidateNames)
    {
        foreach (var name in candidateNames)
        {
            var prop = target.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop is not null && prop.CanWrite && value is not null)
            {
                var converted = Convert.ChangeType(value, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                prop.SetValue(target, converted);
                return;
            }
        }
    }

    private static string GetPropertyString(object target, params string[] candidateNames)
    {
        foreach (var name in candidateNames)
        {
            var prop = target.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            var val = prop?.GetValue(target);
            if (val is not null && !string.IsNullOrWhiteSpace(val.ToString()))
                return val.ToString()!;
        }
        return target.ToString() ?? target.GetType().Name;
    }

    private void AddAircraft()
    {
        var model = _txtModel.Text.Trim();
        if (string.IsNullOrWhiteSpace(model))
        {
            MessageBox.Show("Введите модель судна.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Aircraft aircraft = _cbType.SelectedItem?.ToString() switch
        {
            "CargoAircraft" => (Aircraft)Activator.CreateInstance(typeof(CargoAircraft))!,
            "BusinessJet" => (Aircraft)Activator.CreateInstance(typeof(BusinessJet))!,
            _ => (Aircraft)Activator.CreateInstance(typeof(PassengerAircraft))!
        };

        SetPropertyIfExists(aircraft, model, "Model", "Name", "Title");
        SetPropertyIfExists(aircraft, (int)_numPassengers.Value, "PassengerCapacity", "Passengers", "MaxPassengers");
        SetPropertyIfExists(aircraft, (double)_numCargoKg.Value, "CargoCapacityKg", "CargoCapacity", "MaxCargoKg", "CargoKg");
        SetPropertyIfExists(aircraft, (double)_numRangeKm.Value, "RangeKm", "FlightRangeKm", "MaxRangeKm", "Range");

        var list = LoadAircraftsSafe();
        list.Add(aircraft);
        SaveAircraftsSafe(list);

        _txtModel.Clear();
        _numPassengers.Value = 0;
        _numCargoKg.Value = 0;
        RefreshView();
    }

    private void RefreshView()
    {
        var all = LoadAircraftsSafe();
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
            _lstAircrafts.Items.Add($"[{item.GetType().Name}] {GetPropertyString(item, "Model", "Name")}");
        }

        _txtStats.Text = $"Всего судов в базе: {all.Count} | Отобрано по фильтру: {shown.Count}";
    }
}
