using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GitHubTokenUrlBuilder;

internal sealed class MainForm : Form
{
    private readonly TextBox _tokenTextBox = new();
    private readonly TextBox _cloneUrlTextBox = new();
    private readonly TextBox _usernameTextBox = new();
    private readonly TextBox _resultTextBox = new();
    private readonly Label _statusLabel = new();
    private readonly Button _generateButton = new();
    private readonly Button _copyButton = new();
    private readonly Button _clearButton = new();

    public MainForm()
    {
        Text = "GitHub Token URL Builder";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 650);
        Size = new Size(920, 700);
        BackColor = Color.FromArgb(246, 248, 250);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        LoadAppIcon();

        BuildLayout();
        WireEvents();
    }

    private void LoadAppIcon()
    {
        var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
            return;
        }

        var executableIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (executableIcon is not null)
        {
            Icon = executableIcon;
        }
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(28),
            BackColor = BackColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var header = CreateHeader();
        var panel = CreateContentPanel();

        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.ForeColor = Color.FromArgb(87, 96, 106);
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.Text = "Ready";

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(panel, 0, 1);
        root.Controls.Add(_statusLabel, 0, 2);
        Controls.Add(root);
    }

    private Control CreateHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = BackColor
        };
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var title = new Label
        {
            Dock = DockStyle.Fill,
            Text = "GitHub Token URL Builder",
            ForeColor = Color.FromArgb(36, 41, 47),
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var subtitle = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Create an authenticated HTTPS clone URL without editing it by hand.",
            ForeColor = Color.FromArgb(87, 96, 106),
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
            TextAlign = ContentAlignment.MiddleLeft
        };

        header.Controls.Add(title, 0, 0);
        header.Controls.Add(subtitle, 0, 1);
        return header;
    }

    private Control CreateContentPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(24, 20, 24, 20)
        };
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(208, 215, 222));
            var rect = panel.ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            e.Graphics.DrawRectangle(pen, rect);
        };

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7,
            BackColor = Color.White
        };

        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

        ConfigureInput(_tokenTextBox, "Paste GitHub token here");
        _tokenTextBox.UseSystemPasswordChar = true;

        ConfigureInput(_cloneUrlTextBox, "https://github.com/owner/repository.git");
        ConfigureInput(_usernameTextBox, "Leave blank to use owner from URL");
        ConfigureInput(_resultTextBox, "Generated URL will appear here");
        _resultTextBox.Multiline = true;
        _resultTextBox.ScrollBars = ScrollBars.Vertical;
        _resultTextBox.ReadOnly = true;
        _resultTextBox.BackColor = Color.FromArgb(255, 251, 235);
        _resultTextBox.Font = new Font("Cascadia Mono", 11F, FontStyle.Bold, GraphicsUnit.Point);

        form.Controls.Add(CreateField("GitHub Token", _tokenTextBox), 0, 0);
        form.Controls.Add(CreateField("Clone HTTPS URL", _cloneUrlTextBox), 0, 1);
        form.Controls.Add(CreateField("Username", _usernameTextBox), 0, 2);
        form.Controls.Add(CreateDivider(), 0, 3);
        form.Controls.Add(CreateField("Result", _resultTextBox), 0, 4);
        form.Controls.Add(CreateButtons(), 0, 6);

        panel.Controls.Add(form);
        return panel;
    }

    private static Control CreateField(string labelText, TextBox textBox)
    {
        var field = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 12)
        };
        field.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var label = new Label
        {
            Dock = DockStyle.Fill,
            Text = labelText,
            ForeColor = Color.FromArgb(36, 41, 47),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            TextAlign = ContentAlignment.MiddleLeft
        };

        field.Controls.Add(label, 0, 0);
        field.Controls.Add(textBox, 0, 1);
        return field;
    }

    private Control CreateButtons()
    {
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.White
        };

        ConfigureButton(_generateButton, "Generate", Color.FromArgb(31, 111, 235), Color.White);
        ConfigureButton(_copyButton, "Copy", Color.FromArgb(45, 164, 78), Color.White);
        ConfigureButton(_clearButton, "Clear", Color.FromArgb(242, 244, 247), Color.FromArgb(36, 41, 47));

        buttons.Controls.Add(_generateButton);
        buttons.Controls.Add(_copyButton);
        buttons.Controls.Add(_clearButton);
        return buttons;
    }

    private static Control CreateDivider()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            Height = 1,
            BackColor = Color.FromArgb(216, 222, 228),
            Margin = new Padding(0, 8, 0, 8)
        };
    }

    private static void ConfigureInput(TextBox textBox, string placeholder)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = new Font("Cascadia Mono", 10F, FontStyle.Regular, GraphicsUnit.Point);
        textBox.ForeColor = Color.FromArgb(36, 41, 47);
        textBox.PlaceholderText = placeholder;
        textBox.Margin = new Padding(0);
    }

    private static void ConfigureButton(Button button, string text, Color backColor, Color foreColor)
    {
        button.Text = text;
        button.Width = 126;
        button.Height = 38;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = backColor == Color.FromArgb(242, 244, 247) ? 1 : 0;
        button.FlatAppearance.BorderColor = Color.FromArgb(208, 215, 222);
        button.BackColor = backColor;
        button.ForeColor = foreColor;
        button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
        button.Cursor = Cursors.Hand;
        button.Margin = new Padding(8, 5, 0, 5);
        button.UseVisualStyleBackColor = false;
    }

    private void WireEvents()
    {
        _generateButton.Click += (_, _) => Generate();
        _copyButton.Click += (_, _) => CopyResult();
        _clearButton.Click += (_, _) => ClearAll();
        _cloneUrlTextBox.TextChanged += (_, _) => AutoFillUsername();
        AcceptButton = _generateButton;
    }

    private void Generate()
    {
        try
        {
            _resultTextBox.Text = GitHubUrlBuilder.BuildAuthenticatedUrl(
                _tokenTextBox.Text,
                _cloneUrlTextBox.Text,
                _usernameTextBox.Text);

            _statusLabel.ForeColor = Color.FromArgb(45, 164, 78);
            _statusLabel.Text = "URL generated successfully.";
        }
        catch (Exception ex)
        {
            _statusLabel.ForeColor = Color.FromArgb(207, 34, 46);
            _statusLabel.Text = ex.Message;
            MessageBox.Show(this, ex.Message, "Cannot generate URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CopyResult()
    {
        if (string.IsNullOrWhiteSpace(_resultTextBox.Text))
        {
            _statusLabel.ForeColor = Color.FromArgb(207, 34, 46);
            _statusLabel.Text = "Generate a URL before copying.";
            return;
        }

        Clipboard.SetText(_resultTextBox.Text);
        _statusLabel.ForeColor = Color.FromArgb(45, 164, 78);
        _statusLabel.Text = "Copied to clipboard.";
    }

    private void ClearAll()
    {
        _tokenTextBox.Clear();
        _cloneUrlTextBox.Clear();
        _usernameTextBox.Clear();
        _resultTextBox.Clear();
        _statusLabel.ForeColor = Color.FromArgb(87, 96, 106);
        _statusLabel.Text = "Ready";
        _tokenTextBox.Focus();
    }

    private void AutoFillUsername()
    {
        if (!string.IsNullOrWhiteSpace(_usernameTextBox.Text))
        {
            return;
        }

        var owner = GitHubUrlBuilder.DetectOwner(_cloneUrlTextBox.Text);
        if (!string.IsNullOrWhiteSpace(owner))
        {
            _usernameTextBox.Text = owner;
            _usernameTextBox.SelectionStart = _usernameTextBox.TextLength;
        }
    }
}
