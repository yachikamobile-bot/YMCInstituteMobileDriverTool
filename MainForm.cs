using System.Drawing;

namespace YMCInstituteDriverTool;

internal sealed class MainForm : Form
{
    private static readonly Color BackgroundColor = Color.FromArgb(15, 18, 28);
    private static readonly Color SurfaceColor = Color.FromArgb(23, 27, 39);
    private static readonly Color BorderColor = Color.FromArgb(43, 49, 64);
    private static readonly Color AccentColor = Color.FromArgb(255, 211, 0);
    private static readonly Color PrimaryTextColor = Color.FromArgb(244, 246, 250);
    private static readonly Color SecondaryTextColor = Color.FromArgb(137, 160, 194);

    private readonly InstallerService _installer = new();
    private readonly Label _status = new();
    private readonly Button _installAll = new();
    private readonly List<Button> _packageButtons = [];

    public MainForm()
    {
        Text = "YMC Institute | All in One Driver Solution";
        MinimumSize = new Size(900, 620);
        Size = new Size(1200, 820);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = BackgroundColor;
        ForeColor = PrimaryTextColor;
        Font = new Font("Segoe UI", 9);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(6, 0, 6, 6),
            BackColor = BackgroundColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.Controls.Add(CreateHeader(), 0, 0);

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(2, 6, 12, 4),
            BackColor = BackgroundColor
        };
        list.SizeChanged += (_, _) =>
        {
            foreach (Control card in list.Controls)
            {
                card.Width = Math.Max(700, list.ClientSize.Width - 28);
            }
        };

        foreach (var package in DriverCatalog.Packages)
        {
            list.Controls.Add(CreatePackageCard(package));
        }

        root.Controls.Add(list, 0, 1);
        root.Controls.Add(CreateFooter(), 0, 2);
        Controls.Add(root);
    }

    private Control CreateHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = SurfaceColor,
            Padding = new Padding(12, 8, 8, 8)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));

        var mark = new Label
        {
            Text = "Y",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold),
            ForeColor = AccentColor,
            BackColor = BackgroundColor,
            Margin = new Padding(0, 3, 8, 3)
        };
        header.Controls.Add(mark, 0, 0);

        var titles = new Panel { Dock = DockStyle.Fill };
        titles.Controls.Add(new Label
        {
            Text = "ALL IN ONE ONE CLICK DRIVER SOLUTION",
            AutoSize = true,
            Location = new Point(2, 5),
            Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
            ForeColor = AccentColor
        });
        titles.Controls.Add(new Label
        {
            Text = "Auto download & one-click install | Mobile and USB suite",
            AutoSize = true,
            Location = new Point(2, 30),
            Font = new Font("Segoe UI", 8),
            ForeColor = SecondaryTextColor
        });
        header.Controls.Add(titles, 1, 0);

        _installAll.Text = "INSTALL ALL";
        _installAll.Dock = DockStyle.Fill;
        _installAll.FlatStyle = FlatStyle.Flat;
        _installAll.FlatAppearance.BorderSize = 0;
        _installAll.BackColor = AccentColor;
        _installAll.ForeColor = Color.FromArgb(25, 27, 33);
        _installAll.Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);
        _installAll.Margin = new Padding(8, 5, 0, 5);
        _installAll.Click += async (_, _) => await InstallEssentialsAsync();
        header.Controls.Add(_installAll, 2, 0);

        return header;
    }

    private Control CreatePackageCard(DriverPackage package)
    {
        var card = new Panel
        {
            Width = 1080,
            Height = 62,
            Margin = new Padding(0, 0, 0, 6),
            BackColor = SurfaceColor
        };
        card.Paint += (_, eventArgs) =>
        {
            using var pen = new Pen(BorderColor);
            eventArgs.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var icon = new Label
        {
            Text = package.IconText,
            Size = new Size(26, 26),
            Location = new Point(12, 17),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", package.IconText.Length > 2 ? 6.5f : 8, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = package.IconColor
        };
        card.Controls.Add(icon);

        card.Controls.Add(new Label
        {
            Text = package.Name,
            AutoSize = true,
            Location = new Point(48, 8),
            Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold),
            ForeColor = PrimaryTextColor
        });

        card.Controls.Add(new Label
        {
            Text = package.Detail,
            AutoSize = true,
            Location = new Point(49, 32),
            Font = new Font("Segoe UI", 7.5f),
            ForeColor = SecondaryTextColor
        });

        var canPerform = package.Action is PackageAction.PlatformTools
            or PackageAction.GoogleUsbDriver
            or PackageAction.MicrosoftRuntimeBundle
            || package.SupportUrl is not null;

        var button = new Button
        {
            Text = package.Action switch
            {
                PackageAction.PlatformTools or PackageAction.GoogleUsbDriver or PackageAction.MicrosoftRuntimeBundle
                    => "Download & Install",
                PackageAction.VendorPage => "Official Source",
                _ => "Manual Only"
            },
            Size = new Size(132, 28),
            Location = new Point(card.Width - 144, 16),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            BackColor = AccentColor,
            ForeColor = Color.FromArgb(25, 27, 33),
            Font = new Font("Segoe UI Semibold", 8, FontStyle.Bold),
            Enabled = canPerform
        };
        button.FlatAppearance.BorderSize = 0;
        button.Tag = canPerform;
        if (package.Action is PackageAction.PlatformTools or PackageAction.GoogleUsbDriver
            or PackageAction.MicrosoftRuntimeBundle)
        {
            button.Click += async (_, _) => await InstallOneAsync(package);
        }
        else if (package.SupportUrl is not null)
        {
            button.Click += (_, _) => OpenSupportPage(package);
        }

        card.Controls.Add(button);
        _packageButtons.Add(button);
        return card;
    }

    private Control CreateFooter()
    {
        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = SurfaceColor,
            Padding = new Padding(10, 4, 8, 4)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116));

        footer.Controls.Add(new Label
        {
            Text = "DEVELOPED BY YMCINSTITUTE",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI Semibold", 8, FontStyle.Bold),
            ForeColor = AccentColor
        }, 0, 0);

        _status.Text = "Ready";
        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.ForeColor = SecondaryTextColor;
        footer.Controls.Add(_status, 1, 0);

        var openFolder = new Button
        {
            Text = "Open Folder",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(31, 37, 52),
            ForeColor = PrimaryTextColor,
            Font = new Font("Segoe UI Semibold", 8, FontStyle.Bold),
            Margin = new Padding(3)
        };
        openFolder.FlatAppearance.BorderColor = BorderColor;
        openFolder.Click += (_, _) => OpenWorkingFolder();
        footer.Controls.Add(openFolder, 2, 0);
        return footer;
    }

    private async Task InstallEssentialsAsync()
    {
        var confirmation = MessageBox.Show(
            "The supported one-click setup downloads Google ADB/platform-tools and Microsoft's signed " +
            "Visual C++ runtimes. Other rows open official vendor pages or need a model-specific package. Continue?",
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

            SetStatus("Supported installs completed.");
            MessageBox.Show("Supported installs completed.", "YMC Institute", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            $"Download and install {package.Name}? The download uses an approved official source.",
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

    private void OpenWorkingFolder()
    {
        try
        {
            _installer.OpenWorkingFolder();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Could not open folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetStatus(string message) => _status.Text = message;

    private void SetBusy(bool busy)
    {
        _installAll.Enabled = !busy;
        foreach (var button in _packageButtons)
        {
            button.Enabled = !busy && (bool)button.Tag!;
        }

        UseWaitCursor = busy;
    }
}
