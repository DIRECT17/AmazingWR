using System.Windows;
using System.Windows.Media.Animation;

namespace AmazingWR.App;

// "Что нового": after an update, the first thing shown on entering the app is the list of changes. It appears once per version
// (the version is remembered when "Понятно" is pressed) and not on a fresh install.
public partial class MainWindow
{
    private sealed record ReleaseNote(string Russian, string English);

    // Add a block here for every release. Versions the player skipped are shown together with the current one.
    private static readonly (Version Version, ReleaseNote[] Notes)[] ReleaseNotes =
    [
        (new Version(1, 1, 8),
        [
            new("🚗 Уведомления о продаже и покупке авто: машина, игрок и цена. Их можно включить или выключить в настройках.", "🚗 Alerts when you sell or buy a car: the vehicle, the player and the price. Switch them on or off in the settings."),
            new("📂 В истории появилась вкладка «Транспорт».", "📂 The history has a new “Vehicles” tab."),
            new("📋 В телефонной книге ник и номер копируются по клику.", "📋 Click a nickname or a number in the phonebook to copy it."),
        ]),
    ];

    private bool _hadAccountAtStart; // a saved Telegram ID at launch means this is not the first run on this PC

    private static Version AppVersionNow()
    {
        var version = typeof(App).Assembly.GetName().Version ?? new Version(1, 0, 0);
        return new Version(version.Major, version.Minor, Math.Max(0, version.Build));
    }

    private void ShowWhatsNewIfUpdated()
    {
        var current = AppVersionNow();
        Version.TryParse(_settings.LastSeenVersion, out var seen);
        if (seen is not null && seen >= current) return;
        if (seen is null && !_hadAccountAtStart) { RememberSeenVersion(); return; } // fresh install: nothing is "new" yet
        // Updating from a version that did not record this yet: show the current release only.
        var notes = ReleaseNotes.Where(release => release.Version <= current && (seen is null ? release.Version == current : release.Version > seen))
            .SelectMany(release => release.Notes).Select(note => T(note.Russian, note.English)).ToList();
        if (notes.Count == 0) { RememberSeenVersion(); return; }
        WhatsNewVersion.Text = $"v{current}";
        WhatsNewList.ItemsSource = notes;
        WhatsNewButton.Content = T("Понятно", "Got it");
        WhatsNewOverlay.Visibility = Visibility.Visible;
        WhatsNewOverlay.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220)));
        WhatsNewButton.Focus();
    }

    private void RememberSeenVersion()
    {
        _settings.LastSeenVersion = AppVersionNow().ToString();
        SaveSettings();
    }

    private void WhatsNewClose_Click(object sender, RoutedEventArgs e) => CloseWhatsNew();

    private void CloseWhatsNew()
    {
        WhatsNewOverlay.Visibility = Visibility.Collapsed;
        RememberSeenVersion();
    }
}
