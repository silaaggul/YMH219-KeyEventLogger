using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger.Forms;

public sealed class LoggerForm : Form
{
    private readonly KeyLogService _service = new();
    private readonly ListBox _logList;
    private readonly Label _statusLabel;
    private readonly Label _statsLabel;
    private readonly Button _startButton;
    private readonly Button _stopButton;
    private readonly Button _clearButton;
    private readonly Button _saveButton;
    private readonly DateTimePicker _fromPicker;
    private readonly DateTimePicker _toPicker;
    private readonly CheckBox _filterCheck;

    public LoggerForm()
    {
        Text = "YMH219 Key Event Logger (Eğitsel)";
        ClientSize = new Size(820, 560);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        MinimumSize = new Size(720, 480);

        var info = new Label
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(12, 8, 12, 8),
            Text = "Bu uygulama gerçek bir sistem keylogger'ı değildir. Yalnızca bu pencere odaktayken basılan tuşlar listelenir."
        };

        _statusLabel = new Label
        {
            AutoSize = false,
            Height = 28,
            Dock = DockStyle.Top,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        _statsLabel = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            Padding = new Padding(12, 8, 12, 8)
        };

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            Padding = new Padding(8)
        };

        _startButton = MakeButton("Başlat", Color.SeaGreen);
        _stopButton = MakeButton("Durdur", Color.IndianRed);
        _clearButton = MakeButton("Temizle", Color.DimGray);
        _saveButton = MakeButton("TXT Kaydet", Color.SteelBlue);

        _filterCheck = new CheckBox { Text = "Tarih filtrele", AutoSize = true, Margin = new Padding(16, 10, 8, 8) };
        _fromPicker = new DateTimePicker { Format = DateTimePickerFormat.Time, ShowUpDown = true, Width = 110 };
        _toPicker = new DateTimePicker { Format = DateTimePickerFormat.Time, ShowUpDown = true, Width = 110 };

        _startButton.Click += (_, _) => { _service.Start(); RefreshStatus(); };
        _stopButton.Click += (_, _) => { _service.Stop(); RefreshStatus(); };
        _clearButton.Click += (_, _) => _service.Clear();
        _saveButton.Click += (_, _) => SaveFile();
        _filterCheck.CheckedChanged += (_, _) => RefreshList();
        _fromPicker.ValueChanged += (_, _) => RefreshList();
        _toPicker.ValueChanged += (_, _) => RefreshList();

        toolbar.Controls.AddRange(new Control[]
        {
            _startButton, _stopButton, _clearButton, _saveButton, _filterCheck, _fromPicker, _toPicker
        });

        _logList = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10),
            IntegralHeight = false
        };

        Controls.Add(_logList);
        Controls.Add(_statsLabel);
        Controls.Add(toolbar);
        Controls.Add(_statusLabel);
        Controls.Add(info);

        _service.EntryAdded += (_, entry) =>
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => AppendIfVisible(entry));
                return;
            }

            AppendIfVisible(entry);
        };
        _service.Cleared += (_, _) =>
        {
            _logList.Items.Clear();
            RefreshStats();
        };

        RefreshStatus();
        RefreshStats();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        _service.TryAdd(new KeyLogEntry(DateTime.Now, "KeyDown", e.KeyCode.ToString(), null));
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        _service.TryAdd(new KeyLogEntry(DateTime.Now, "KeyUp", e.KeyCode.ToString(), null));
        base.OnKeyUp(e);
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        string ch = char.IsControl(e.KeyChar) ? $"\\x{(int)e.KeyChar:X2}" : e.KeyChar.ToString();
        _service.TryAdd(new KeyLogEntry(DateTime.Now, "KeyPress", "Char", ch));
        base.OnKeyPress(e);
    }

    private void AppendIfVisible(KeyLogEntry entry)
    {
        if (PassesFilter(entry))
        {
            _logList.Items.Add(entry.ToString());
            _logList.TopIndex = _logList.Items.Count - 1;
        }

        RefreshStats();
    }

    private bool PassesFilter(KeyLogEntry entry)
    {
        if (!_filterCheck.Checked)
        {
            return true;
        }

        TimeSpan t = entry.Timestamp.TimeOfDay;
        TimeSpan from = _fromPicker.Value.TimeOfDay;
        TimeSpan to = _toPicker.Value.TimeOfDay;
        return t >= from && t <= to;
    }

    private void RefreshList()
    {
        _logList.Items.Clear();
        foreach (KeyLogEntry entry in _service.Entries.Where(PassesFilter))
        {
            _logList.Items.Add(entry.ToString());
        }

        RefreshStats();
    }

    private void RefreshStatus()
    {
        if (_service.IsRecording)
        {
            _statusLabel.Text = "Kayıt durumu: AÇIK — bu pencereye odaklanıp tuşlara basın";
            _statusLabel.BackColor = Color.FromArgb(198, 239, 206);
            _statusLabel.ForeColor = Color.DarkGreen;
        }
        else
        {
            _statusLabel.Text = "Kayıt durumu: KAPALI";
            _statusLabel.BackColor = Color.FromArgb(255, 220, 220);
            _statusLabel.ForeColor = Color.Maroon;
        }
    }

    private void RefreshStats()
    {
        _statsLabel.Text = string.Join("   |   ", _service.BuildStatistics());
    }

    private void SaveFile()
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"key-events-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _service.SaveToFile(dialog.FileName);
                MessageBox.Show(this, "Kayıtlar dosyaya yazıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static Button MakeButton(string text, Color color)
    {
        return new Button
        {
            Text = text,
            Width = 110,
            Height = 32,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
    }
}
