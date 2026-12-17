using Microsoft.Win32;
using ETweakerCMD.Core;
using ETweakerCMD.Services;
using ETweakerCMD.Tweaks;
using ETweakerCMD.UI;

var uwpService = new UwpService();
uwpService.RefreshInstalledPackages();

List<TweakCategory> categories =
[
    new("Быстрая настройка", [
        new DelegateTweak(
            "Показывать расширения файлов",
            "Отображает .exe, .txt, .png и другие расширения в Проводнике",
            () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", 0),
            v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", v ? 0 : 1)
        ),
        new DelegateTweak(
            "Открывать \"Этот ПК\" вместо \"Главная\"",
            "Меняет стартовую страницу при открытии Проводника",
            () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", 1),
            v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", v ? 1 : 2)
        ),
        new DelegateTweak(
            "Убрать окончания \"-Ярлык\" у ярлыков",
            "Новые ярлыки будут создаваться с чистым именем",
            () =>
            {
                if (!OperatingSystem.IsWindows()) return false;
                using var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                return k?.GetValue("link") is byte[] b && b.Length == 4 && b.All(x => x == 0);
            },
            v =>
            {
                if (!OperatingSystem.IsWindows()) return;
                using var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                k.SetValue("link", v ? new byte[] { 0, 0, 0, 0 } : new byte[] { 0x1e, 0, 0, 0 }, RegistryValueKind.Binary);
            }
        ),
        new DelegateTweak(
            "Исправить дублирование дисков в проводнике",
            "Удаляет дубли съемных дисков в боковой панели Проводника",
            () =>
            {
                if (!OperatingSystem.IsWindows()) return false;
                using var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Desktop\NameSpace\DelegateFolders\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}");
                return k is null;
            },
            v =>
            {
                if (!OperatingSystem.IsWindows()) return;
                const string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Desktop\NameSpace\DelegateFolders\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}";
                if (v) Registry.LocalMachine.DeleteSubKeyTree(path, false);
                else { using var k = Registry.LocalMachine.CreateSubKey(path); k.SetValue("", "Removable Drives"); }
            }
        ),
        new WindowsUpdateTweak(),
        new DelegateTweak(
            "Скрыть кнопки \"Просмотр задач\" и \"Виджеты\"",
            "Убирает лишние значки с панели задач Windows 11",
            () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", 0)
                  && CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 0),
            v =>
            {
                SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", v ? 0 : 1);
                SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", v ? 0 : 1);
            }
        ),
        new DelegateTweak(
            "Отключить залипание клавиш",
            "Отключает всплывающее окно при 5-кратном нажатии Shift",
            () =>
            {
                if (!OperatingSystem.IsWindows()) return false;
                using var k = Registry.CurrentUser.OpenSubKey(@"Control Panel\Accessibility\StickyKeys");
                return k?.GetValue("Flags")?.ToString() == "506";
            },
            v =>
            {
                if (!OperatingSystem.IsWindows()) return;
                using var k = Registry.CurrentUser.CreateSubKey(@"Control Panel\Accessibility\StickyKeys");
                k.SetValue("Flags", v ? "506" : "510", RegistryValueKind.String);
            }
        ),
        new DelegateTweak(
            "Отключить онлайн поиск через Bing",
            "Поиск в меню Пуск будет искать только локальные файлы",
            () => CheckDword(Registry.CurrentUser, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1),
            v => SetDword(Registry.CurrentUser, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", v ? 1 : 0)
        ),
        new DelegateTweak(
            "Убрать рекламу в \"Меню Пуск\" и панели задач",
            "Отключает советы, предложения приложений и промо-блоки",
            () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", 0),
            v =>
            {
                int val = v ? 0 : 1;
                const string path = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                SetDword(Registry.CurrentUser, path, "SystemPaneSuggestionsEnabled", val);
                SetDword(Registry.CurrentUser, path, "SubscribedContent-338388Enabled", val);
                SetDword(Registry.CurrentUser, path, "SubscribedContent-338389Enabled", val);
                SetDword(Registry.CurrentUser, path, "SubscribedContent-353694Enabled", val);
                SetDword(Registry.CurrentUser, path, "SubscribedContent-353696Enabled", val);
            }
        ),
        new ChkdskTimeoutTweak(),
        new DelegateTweak(
            "Включить буфер обмена",
            "Активирует историю буфера обмена (вызов на Win + V)",
            () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Clipboard", "EnableClipboardHistory", 1),
            v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Clipboard", "EnableClipboardHistory", v ? 1 : 0)
        )
    ]),
    new("UWP Приложения", [
        new UwpAppTweak("Bing News (Новости)", "Microsoft.BingNews", uwpService),
        new UwpAppTweak("Bing Weather (Погода)", "Microsoft.BingWeather", uwpService),
        new UwpAppTweak("Cortana", "Microsoft.549981C3F5F10", uwpService),
        new UwpAppTweak("Clipchamp (Видеоредактор)", "Clipchamp.Clipchamp", uwpService),
        new UwpAppTweak("Get Help (Техподдержка)", "Microsoft.GetHelp", uwpService),
        new UwpAppTweak("Microsoft Tips (Советы)", "Microsoft.Getstarted", uwpService),
        new UwpAppTweak("Solitaire Collection", "Microsoft.MicrosoftSolitaireCollection", uwpService),
        new UwpAppTweak("Feedback Hub (Отзывы)", "Microsoft.WindowsFeedbackHub", uwpService),
        new UwpAppTweak("Xbox App", "Microsoft.GamingApp", uwpService),
        new UwpAppTweak("Your Phone (Связь с телефоном)", "Microsoft.YourPhone", uwpService)
    ]),
    new("Система", [
        new DelegateTweak("Отключить телеметрию Windows", "Останавливает службу DiagTrack и сбор данных", () => false, _ => { }),
        new DelegateTweak("Отключить индексацию поиска", "Снижает постоянную нагрузку на SSD/HDD", () => false, _ => { }),
        new DelegateTweak("Высокая производительность", "Активирует скрытую схему электропитания", () => false, _ => { })
    ]),
    new("Игры и UI", [
        new DelegateTweak("Отключить Xbox Game Bar", "Убирает фоновый оверлей для экономии ОЗУ", () => false, _ => { }),
        new DelegateTweak("Отключить прозрачность окон", "Ускоряет отклик интерфейса Windows", () => false, _ => { }),
        new DelegateTweak("Уменьшить задержку меню", "Меняет MenuShowDelay на 0 мс в реестре", () => false, _ => { })
    ]),
    new("Очистка", [
        new DelegateTweak("Очистить папку %TEMP%", "Удаляет временные файлы системы", () => false, _ => { }),
        new DelegateTweak("Очистить кэш обновлений", "Освобождает место в SoftwareDistribution", () => false, _ => { })
    ])
];

var app = new ConsoleTweakerApp(categories, uwpService);
app.Run();

// --- Локальные хелперы для короткой записи ---

static bool CheckDword(RegistryKey root, string path, string name, int expected)
{
    if (!OperatingSystem.IsWindows()) return false;
    try
    {
        using var key = root.OpenSubKey(path);
        return key?.GetValue(name) is int val && val == expected;
    }
    catch { return false; }
}

static void SetDword(RegistryKey root, string path, string name, int value)
{
    if (!OperatingSystem.IsWindows()) return;
    using var key = root.CreateSubKey(path);
    key.SetValue(name, value, RegistryValueKind.DWord);
}