using System.Text;
using ETweakerCMD.Core;
using ETweakerCMD.Services;

namespace ETweakerCMD.UI;

public sealed class ConsoleTweakerApp(IReadOnlyList<TweakCategory> categories, UwpService uwpService)
{
    private readonly bool _isAdmin = SystemInfoService.IsRunAsAdministrator();
    private int _currentTab;
    private int _selectedIndex;
    private bool _isRunning = true;

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;

        int lastWidth = Console.WindowWidth;
        int lastHeight = Console.WindowHeight;
        Console.Clear();

        while (_isRunning)
        {
            if (Console.WindowWidth != lastWidth || Console.WindowHeight != lastHeight)
            {
                Console.Clear();
                lastWidth = Console.WindowWidth;
                lastHeight = Console.WindowHeight;
            }

            var activeCategory = categories[_currentTab];
            var tweaks = activeCategory.Tweaks;

            // Собираем весь экран в буфер и выводим одним кадром — без дерганья
            Console.SetCursorPosition(0, 0);
            DrawHeader();
            DrawTabs();

            int maxTweaks = categories.Max(c => c.Tweaks.Count);
            for (int i = 0; i < maxTweaks; i++)
            {
                if (i < tweaks.Count)
                {
                    DrawTweakRow(tweaks[i], isSelected: i == _selectedIndex);
                }
                else
                {
                    Console.WriteLine(new string(' ', 76));
                }
            }

            // Фиксированная строка описания (вместо вставки между строками)
            DrawDescriptionBar(tweaks[_selectedIndex]);
            DrawFooter();

            HandleInput(tweaks);
        }

        Console.Clear();
        Console.CursorVisible = true;
        Console.ResetColor();
        Console.WriteLine("Работа завершена.");
    }

    private void HandleInput(IReadOnlyList<ITweak> currentTweaks)
    {
        ConsoleKey key = Console.ReadKey(intercept: true).Key;

        switch (key)
        {
            case ConsoleKey.LeftArrow:
                _currentTab = (_currentTab - 1 + categories.Count) % categories.Count;
                _selectedIndex = 0;
                break;

            case ConsoleKey.RightArrow or ConsoleKey.Tab:
                _currentTab = (_currentTab + 1) % categories.Count;
                _selectedIndex = 0;
                break;

            case ConsoleKey.UpArrow or ConsoleKey.W:
                _selectedIndex = (_selectedIndex - 1 + currentTweaks.Count) % currentTweaks.Count;
                break;

            case ConsoleKey.DownArrow or ConsoleKey.S:
                _selectedIndex = (_selectedIndex + 1) % currentTweaks.Count;
                break;

            case ConsoleKey.Spacebar or ConsoleKey.Enter:
                currentTweaks[_selectedIndex].IsEnabled = !currentTweaks[_selectedIndex].IsEnabled;
                break;

            case ConsoleKey.A:
                ApplyAllTweaks();
                Console.Clear();
                break;

            case ConsoleKey.Escape or ConsoleKey.Q:
                _isRunning = false;
                break;
        }
    }

    private void DrawHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    ETweakerCMD PRO  •  v2.1 (OOP)                       ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();

        if (!_isAdmin)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" [!] Запущено без прав администратора. Часть операций не сработает.         ");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine(" [OK] Права администратора активны                                          ");
        }
        Console.ResetColor();
    }

    private void DrawTabs()
    {
        Console.Write(" ");
        for (int i = 0; i < categories.Count; i++)
        {
            if (i == _currentTab)
            {
                Console.BackgroundColor = ConsoleColor.Cyan;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($" {categories[i].Name} ");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($" {categories[i].Name} ");
            }
            Console.Write(" ");
        }
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("────────────────────────────────────────────────────────────────────────────");
        Console.ResetColor();
    }

    private static void DrawTweakRow(ITweak item, bool isSelected)
    {
        string pointer = isSelected ? " > " : "   ";

        if (isSelected)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
        }

        Console.Write(pointer);
        Console.ForegroundColor = item.GetStatusColor();
        Console.Write(item.GetStatusText());

        Console.ForegroundColor = isSelected ? ConsoleColor.White : ConsoleColor.Gray;
        Console.WriteLine($" {item.Title,-64}");
        Console.ResetColor();
    }

    private static void DrawDescriptionBar(ITweak selected)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("────────────────────────────────────────────────────────────────────────────");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        string desc = selected.Description.Length > 70
            ? selected.Description[..70]
            : selected.Description;
        Console.WriteLine($" -> {desc,-70}");
        Console.ResetColor();
    }

    private static void DrawFooter()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("────────────────────────────────────────────────────────────────────────────");
        Console.WriteLine(" [<-/->/Tab] Вкладки  [↑/↓] Выбор  [Space] Отметить  [A] Применить          ");
        Console.WriteLine(" [Esc/Q] Выход                                                              ");
        Console.ResetColor();
    }

    private void ApplyAllTweaks()
    {
        Console.Clear();
        if (!_isAdmin)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n  Ошибка: нужны права администратора для применения твиков.");
            Console.ResetColor();
            Console.WriteLine("\n  Перезапустите программу от имени администратора. Нажмите любую клавишу...");
            Console.ReadKey(intercept: true);
            return;
        }

        var allTweaks = categories.SelectMany(c => c.Tweaks).ToList();
        int total = allTweaks.Count;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  Применение настроек системы...\n");
        Console.ResetColor();

        for (int i = 0; i < total; i++)
        {
            var item = allTweaks[i];
            int percent = (int)Math.Round(((i + 1) / (double)total) * 100);
            int barWidth = 40;
            int filled = (int)Math.Round((percent / 100.0) * barWidth);

            Console.SetCursorPosition(2, 3);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(new string('█', filled));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(new string('░', barWidth - filled));
            Console.ResetColor();
            Console.Write($"  {percent,3}%");

            Console.SetCursorPosition(2, 5);
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"{item.GetActionVerb()}: {item.Title,-60}");

            try
            {
                item.Apply();
            }
            catch { }

            Thread.Sleep(50);
        }

        uwpService.RefreshInstalledPackages();
        foreach (var item in allTweaks)
        {
            item.RefreshState();
        }

        Console.SetCursorPosition(2, 7);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(" [OK] Все операции завершены! Нажмите любую клавишу...");
        Console.ResetColor();
        Console.ReadKey(intercept: true);
    }
}