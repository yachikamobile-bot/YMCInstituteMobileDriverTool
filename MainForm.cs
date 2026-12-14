using System.Drawing;

namespace YMCInstituteDriverTool;

internal sealed class MainForm : Form
{
    private readonly InstallerService _installer = new();
    private readonly Label _status = new();
    private readonly Button _installEssentials = new();
    private readonly List<Button> _packageButtons = [];

    public MainForm()
    {
        Text = "YMC Institute | Mobile Driver Toolkit";
        MinimumSize = new Size(850, 620);
        Size = new Size(1040, 780);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(246, 248, 251);
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(24),
            BackColor = BackColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        var heading = new Panel { Dock = DockStyle.Fill };
        heading.Controls.Add(new Label
        {
            Text = "YMC INSTITUTE",
            Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(22, 38, 63),
            AutoSize = true,
            Location = new Point(0, 2)
        });
        heading.Controls.Add(new Label
        {
            Text = "Mobile USB Driver Toolkit",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(91, 105, 124),
            AutoSize = true,
            Location = new Point(2, 42)
        });
        root.Controls.Add(heading, 0, 0);

        var actionBar = new Panel { Dock = DockStyle.Fill };
        _installEssentials.Text = "Install supported essentials";
        _installEssentials.AutoSize = true;
        _installEssentials.Height = 40;
        _installEssentials.FlatStyle = FlatStyle.Flat;
        _installEssentials.FlatAppearance.BorderSize = 0;
        _installEssentials.BackColor = Color.FromArgb(30, 94, 190);
        _installEssentials.ForeColor = Color.White;
        _installEssentials.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
        _installEssentials.Padding = new Padding(14, 5, 14, 5);
        _installEssentials.Click += async (_, _) => await InstallEssentialsAsync();
        actionBar.Controls.Add(_installEssentials);
        actionBar.Controls.Add(new Label
        {
            Text = "Downloads only from approved official sources. Windows may request administrator permission.",
            ForeColor = Color.FromArgb(91, 105, 124),
            AutoSize = true,
            Location = new Point(260, 13)
        });
        root.Controls.Add(actionBar, 0, 1);

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 2, 10, 4),
            BackColor = BackColor
        };
        list.SizeChanged += (_, _) =>
        {
            foreach (Control card in list.Controls)
            {
                card.Width = Math.Max(640, list.ClientSize.Width - 30);
            }
        };

        foreach (var package in DriverCatalog.Packages)
        {
            list.Controls.Add(CreatePackageCard(package));
        }

        root.Controls.Add(list, 0, 2);

        _status.Text = "Ready";
        _status.Dock = DockStyle.Fill;
        _status.ForeColor = Color.FromArgb(91, 105, 124);
        _status.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_status, 0, 3);
        Controls.Add(root);
    }

    private Control CreatePackageCard(DriverPackage package)
    {
        var card = new Panel
        {
            Width = 900,
            Height = 82,
            Margin = new Padding(0, 0, 0, 10),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        card.Controls.Add(new Label
        {
            Text = package.Name,
            Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(22, 38, 63),
            AutoSize = true,
            Location = new Point(14, 10)
        });
        card.Controls.Add(new Label
        {
            Text = package.Description,
            ForeColor = Color.FromArgb(91, 105, 124),
            AutoSize = false,
            Location = new Point(15, 38),
            Size = new Size(680, 34),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        });

        var button = new Button
        {
            AutoSize = true,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(720, 22),
            Padding = new Padding(8, 2, 8, 2),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(205, 215, 228);

        if (package.Action is PackageAction.PlatformTools or PackageAction.GoogleUsbDriver
            or PackageAction.MicrosoftRuntime)
        {
            button.Text = "Download & install";
            button.ForeColor = Color.FromArgb(30, 94, 190);
            button.Click += async (_, _) => await InstallOneAsync(package);
        }
        else if (package.SupportUrl is not null)
        {
            button.Text = "Official source";
            button.ForeColor = Color.FromArgb(30, 94, 190);
            button.Click += (_, _) => OpenSupportPage(package);
        }
        else
        {
            button.Text = "Unavailable";
            button.Enabled = false;
        }

        card.Controls.Add(button);
        _packageButtons.Add(button);
        return card;
    }

    private async Task InstallEssentialsAsync()
    {
        var confirmation = MessageBox.Show(
            "This will download Google platform-tools, install Google's signed USB driver package, " +
            "and install Microsoft's Visual C++ runtimes (x64 and x86). Windows may show administrator prompts. Continue?",
            "Confirm supported installs",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        SetBusy(true);
        try
        {
            foreach (var package in DriverCatalog.SupportedEssentials)
            {
                await _installer.InstallAsync(package, SetStatus);
            }

            SetStatus("All supported essentials completed.");
            MessageBox.Show("The supported essentials finished.", "YMC Institute", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            SetStatus("Stopped because an operation failed.");
            MessageBox.Show(exception.Message, "Installation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task InstallOneAsync(DriverPackage package)
    {
        var confirmation = MessageBox.Show(
            $"Download and install {package.Name}? The source is restricted to an approved official host.",
            "Confirm installation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        SetBusy(true);
        try
        {
            await _installer.InstallAsync(package, SetStatus);
            SetStatus($"{package.Name} completed.");
        }
        catch (Exception exception)
        {
            SetStatus("Operation failed.");
            MessageBox.Show(exception.Message, "Installation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void OpenSupportPage(DriverPackage package)
    {
        try
        {
            _installer.OpenSupportPage(package);
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Could not open source", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetStatus(string message) => _status.Text = message;

    private void SetBusy(bool busy)
    {
        _installEssentials.Enabled = !busy;
        foreach (var button in _packageButtons)
        {
            button.Enabled = !busy && button.Text != "Unavailable";
        }

        UseWaitCursor = busy;
    }
}
