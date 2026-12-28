using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using TrueCustomDifficulty.Services;

namespace TrueCustomDifficulty;

public partial class SettingsWindow : Window
{
    private readonly ModDestinationSettingsService _settings = new();
    private readonly string _savedModsPath;

    public SettingsWindow(string initialPath)
    {
        _savedModsPath = initialPath;
        InitializeComponent();
        ModsPathBox.Text = initialPath;
        UpdateOpenFolderButton();
        UpdateSupportedMods();
    }

    private void ModsPathBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        UpdateOpenFolderButton();
        UpdateSupportedMods();
    }

    // Public: WPF bindings only read public properties of public types.
    public sealed record ModRow(string State, string Name, string Use, string Tooltip, Brush StateBrush, Brush NameBrush);

    // Shows which supported mods TCD finds in the folder in the box, so the
    // player can see that TCD sees a mod before building (2026-12-28).
    private void UpdateSupportedMods()
    {
        if (SupportedModsList is null || ModsPathBox is null)
            return;
        var text = (Brush)FindResource("TextBrush");
        var muted = (Brush)FindResource("MutedTextBrush");
        var accent = (Brush)FindResource("AccentBrush");
        var danger = (Brush)FindResource("DangerBrush");
        SupportedModsList.ItemsSource = CfgPatchWriterService.DetectSupportedMods(ModsPathBox.Text)
            .Select(s => new ModRow(
                s.State,
                s.Mod.Name,
                s.Mod.Use,
                s.Found
                    ? string.Join("\n", s.Mod.Packages)
                    : "Needs:\n" + string.Join("\n", s.Mod.Packages)
                      + (s.Partial ? "\n\nMissing:\n" + string.Join("\n", s.Missing) : string.Empty),
                s.Found ? accent : s.Partial ? danger : muted,
                s.Found ? text : muted))
            .ToArray();
    }

    private void UpdateOpenFolderButton()
    {
        // Only a valid *saved* folder is available for opening. A newly browsed
        // or typed path must be saved first; no unsaved path is treated as installed.
        if (OpenModsFolderButton is null || ModsPathBox is null)
            return;

        var canOpen = false;
        if (!string.IsNullOrWhiteSpace(_savedModsPath) &&
            string.Equals(ModsPathBox.Text, _savedModsPath, StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var configured = _settings.RequireConfiguredPath();
                canOpen = string.Equals(
                    configured,
                    ModDestinationSettingsService.ValidatePath(_savedModsPath),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                // Missing/invalid saved folders must not expose the Open action.
            }
        }

        OpenModsFolderButton.Visibility = canOpen ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OpenModsFolder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!string.Equals(ModsPathBox.Text, _savedModsPath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Save the selected ~mods folder first.");

            var savedFolder = _settings.RequireConfiguredPath();
            if (!string.Equals(
                savedFolder,
                ModDestinationSettingsService.ValidatePath(_savedModsPath),
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The saved ~mods folder changed. Reopen Settings.");

            // Let the OS (or Wine's Windows shell) handle the directory.
            // ShellExecute may reuse an existing Explorer process and return null
            // even when opening the folder succeeds. Exceptions report failures.
            _ = Process.Start(new ProcessStartInfo
            {
                FileName = savedFolder,
                UseShellExecute = true
            });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                   or InvalidDataException or Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(this, ex.Message, "Open ~mods folder",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
            UpdateOpenFolderButton();
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select the game's ~mods folder" };
        if (Directory.Exists(ModsPathBox.Text))
            dialog.InitialDirectory = ModsPathBox.Text;

        if (dialog.ShowDialog(this) == true)
            ModsPathBox.Text = dialog.FolderName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _settings.SavePath(ModsPathBox.Text);
            DialogResult = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            MessageBox.Show(this, ex.Message, "Settings", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
