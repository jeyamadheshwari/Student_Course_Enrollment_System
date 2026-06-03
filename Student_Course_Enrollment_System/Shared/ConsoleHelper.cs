using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace CourseManagementSystem.Shared;

public static class ConsoleHelper
{
    public const ConsoleColor HeaderColor = ConsoleColor.Cyan;
    public const ConsoleColor MenuColor = ConsoleColor.White;
    public const ConsoleColor EditableColor = ConsoleColor.Yellow; // Color for editable fields
    public const ConsoleColor SuccessColor = ConsoleColor.Green;
    public const ConsoleColor ErrorColor = ConsoleColor.Red;
    public const ConsoleColor InfoColor = ConsoleColor.DarkGray;
    public const ConsoleColor BorderColor = ConsoleColor.DarkCyan;

    private static readonly string LogsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "session_logs.json");
    private static readonly List<string> SessionLogs = new();

    public static void LogOperation(string operation)
    {
        SessionLogs.Add($"[{DateTime.Now:HH:mm:ss}] {operation}");
        PersistLogs();
    }

    public static List<string> GetSessionLogs() => SessionLogs;

    public static void LoadLogs()
    {
        try
        {
            if (File.Exists(LogsFile))
            {
                string json = File.ReadAllText(LogsFile);
                var loaded = JsonSerializer.Deserialize<List<string>>(json);
                if (loaded != null)
                {
                    SessionLogs.Clear();
                    SessionLogs.AddRange(loaded);
                }
            }
        }
        catch
        {
            // Fail silently
        }
    }

    private static void PersistLogs()
    {
        try
        {
            string json = JsonSerializer.Serialize(SessionLogs);
            File.WriteAllText(LogsFile, json);
        }
        catch
        {
            // Fail silently
        }
    }

    public static void ClearLogs()
    {
        SessionLogs.Clear();
        PersistLogs();
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int MAXIMIZE = 3;

    public static void InitializeConsole()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        LoadLogs();
        if (OperatingSystem.IsWindows())
        {
            try
            {
                IntPtr handle = GetConsoleWindow();
                ShowWindow(handle, MAXIMIZE);
            }
            catch
            {
                // Fallback silently if environment constraints restrict P/Invoke
            }
        }
    }

    public static string GetCenterPadding(int elementWidth)
    {
        int spaces = Math.Max(0, (Console.WindowWidth - elementWidth) / 2);
        return new string(' ', spaces);
    }

    public static void PrintCenteredMessage(string message, ConsoleColor color = ConsoleColor.Gray)
    {
        string pad = GetCenterPadding(message.Length);
        Console.Write(pad);
        PrintMessage(message, color);
    }

    public static void ClearScreen()
    {
        // Custom visual clear that partitions screens with a gorgeous centered divider
        // to fully maintain the entire terminal scrollback history from startup to exit.
        Console.WriteLine("\n\n");
        string pad = GetCenterPadding(70);
        Console.ForegroundColor = BorderColor;
        Console.Write(pad);
        Console.WriteLine("⚡══════════════════════════════════════════════════════════════════════⚡");
        Console.ResetColor();
        Console.WriteLine("\n");
    }

    public static void PrintWelcomeBanner()
    {
        ClearScreen();
        int width = 70;
        string pad = GetCenterPadding(width);

        LogOperation("Welcome Banner displayed. Main Gateway loaded.");



        Console.ForegroundColor = BorderColor;
        Console.Write(pad); Console.WriteLine("╔══════════════════════════════════════════════════════════════════════╗");
        Console.Write(pad); Console.Write("║");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("              WELCOME TO COURSE MANAGEMENT SYSTEM (CMS)             ");
        Console.ForegroundColor = BorderColor;
        Console.WriteLine("║");
        Console.Write(pad); Console.WriteLine("╠══════════════════════════════════════════════════════════════════════╣");

        Console.Write(pad); Console.Write("║ ");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write("Editable fields are highlighted in ".PadRight(66));
        Console.ForegroundColor = BorderColor;
        Console.WriteLine(" ║");

        Console.Write(pad); Console.Write("║ ");
        Console.ForegroundColor = EditableColor;
        Console.Write("YELLOW");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(" when viewing active grids.".PadRight(60));
        Console.ForegroundColor = BorderColor;
        Console.WriteLine(" ║");

        Console.Write(pad); Console.WriteLine("╚══════════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();

        string keyPrompt = "Press any key to start...";
        string keyPad = GetCenterPadding(keyPrompt.Length);
        Console.Write("\n" + keyPad);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(keyPrompt);
        Console.ResetColor();
        Console.ReadKey(true);
    }

    public static void PrintHeader(string title)
    {
        Console.WriteLine();
        int width = 64;
        string pad = GetCenterPadding(width);

        Console.ForegroundColor = BorderColor;
        Console.Write(pad); Console.WriteLine($"╔══════════════════════════════════════════════════════════════╗");
        Console.Write(pad); Console.Write("║ ");
        Console.ForegroundColor = HeaderColor;
        Console.Write(title.ToUpper().PadRight(60));
        Console.ForegroundColor = BorderColor;
        Console.WriteLine(" ║");
        Console.Write(pad); Console.WriteLine($"╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    public static void PrintMenu(string title, string[] options)
    {
        Console.WriteLine();
        int width = 64;
        string pad = GetCenterPadding(width);

        Console.ForegroundColor = BorderColor;
        Console.Write(pad); Console.WriteLine($"╔══════════════════════════════════════════════════════════════╗");
        Console.Write(pad); Console.Write("║ ");
        Console.ForegroundColor = HeaderColor;
        Console.Write(title.ToUpper().PadRight(60));
        Console.ForegroundColor = BorderColor;
        Console.WriteLine(" ║");
        Console.Write(pad); Console.WriteLine($"╠══════════════════════════════════════════════════════════════╣");

        foreach (var option in options)
        {
            Console.ForegroundColor = BorderColor;
            Console.Write(pad); Console.Write("║  ");

            string trimmed = option.Trim();
            int dotIndex = trimmed.IndexOf('.');
            if (dotIndex > 0 && int.TryParse(trimmed.Substring(0, dotIndex), out _))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(trimmed.Substring(0, dotIndex + 1));
                Console.ForegroundColor = MenuColor;
                Console.Write(trimmed.Substring(dotIndex + 1).PadRight(57 - dotIndex));
            }
            else
            {
                Console.ForegroundColor = MenuColor;
                Console.Write(option.PadRight(58));
            }

            Console.ForegroundColor = BorderColor;
            Console.WriteLine("║");
        }

        Console.Write(pad); Console.WriteLine($"╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }


    public static void PrintMessage(string message, ConsoleColor color)
    {
        string pad = GetCenterPadding(message.Length);
        Console.ForegroundColor = color;
        Console.Write(pad); Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PressAnyKeyToContinue()
    {
        string msg = "Press any key to continue...";
        string pad = GetCenterPadding(msg.Length);
        Console.WriteLine();
        Console.Write(pad);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(msg);
        Console.ResetColor();
        Console.ReadKey(true);
        Console.WriteLine();
    }

    public static void PrintSuccess(string message)
    {
        Console.WriteLine();
        string displayStr = $"✔ {message}";
        int width = Math.Max(45, displayStr.Length + 4);
        string pad = GetCenterPadding(width);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(pad); Console.WriteLine($"┌{new string('─', width)}┐");
        Console.Write(pad); Console.WriteLine($"│ {displayStr.PadRight(width - 1)} │");
        Console.Write(pad); Console.WriteLine($"└{new string('─', width)}┘");
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.WriteLine();
        string displayStr = $"✘ Error: {message}";
        int width = Math.Max(45, displayStr.Length + 4);
        string pad = GetCenterPadding(width);

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(pad); Console.WriteLine($"┌{new string('─', width)}┐");
        Console.Write(pad); Console.WriteLine($"│ {displayStr.PadRight(width - 1)} │");
        Console.Write(pad); Console.WriteLine($"└{new string('─', width)}┘");
        Console.ResetColor();
    }

    public static string GetInput(string prompt)
    {
        string displayStr = $"➤ {prompt}: ";
        string pad = GetCenterPadding(displayStr.Length + 10); // buffer for input typing
        Console.Write(pad);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(displayStr);
        Console.ForegroundColor = ConsoleColor.Yellow;
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.ResetColor();
        return input;
    }

    public static string GetValidatedInput(string prompt, Func<string, bool> validator, string errorMessage)
    {
        while (true)
        {
            string input = GetInput(prompt);
            if (validator(input))
            {
                return input;
            }
            PrintError(errorMessage);
        }
    }

    public static string GetValidatedAndConfirmedInput(string prompt, Func<string, bool> validator, string errorMessage, string fieldName)
    {
        while (true)
        {
            string input = GetValidatedInput(prompt, validator, errorMessage);

            // Inline Confirmation
            string confStr = $"  ➔ Confirm {fieldName} as \"{input}\"? (y/n) ➔ ";
            string pad = GetCenterPadding(confStr.Length + 4);
            Console.Write(pad);

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write(confStr);
            Console.ResetColor();
            string conf = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;
            if (conf == "y" || conf == "yes")
            {
                PrintSuccess($"{fieldName} confirmed.");
                return input;
            }
            PrintCenteredMessage($"  Retrying {fieldName} input...", ConsoleColor.DarkGray);
        }
    }

    public static string GetUsernameInput(string prompt = "Enter Username")
    {
        return GetValidatedInput(
            prompt,
            input => ValidationHelper.IsValidUsername(input),
            "Username must be in the format 'prefix-number' (e.g., user-101, student-101)"
        );
    }

    public static string GetPasswordInput(string prompt = "Enter Password")
    {
        while (true)
        {
            string displayStr = $"➤ {prompt}: ";
            string pad = GetCenterPadding(displayStr.Length + 10); // buffer for password masking
            Console.Write(pad);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(displayStr);
            Console.ResetColor();

            string pass = string.Empty;
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    pass += key.KeyChar;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass[..^1];
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            Console.ResetColor();

            if (!ValidationHelper.IsValidPassword(pass))
            {
                PrintError("Password must be at least 6 characters long.");
                continue;
            }

            return pass;
        }
    }

    public static bool ConfirmAction(string actionDescription)
    {
        Console.WriteLine();
        string prompt = $"CONFIRM: Are you sure you want to {actionDescription}? (y/n)";
        int width = Math.Max(45, prompt.Length + 4);
        string pad = GetCenterPadding(width);

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write(pad); Console.WriteLine($"┌{new string('─', width)}┐");
        Console.Write(pad); Console.WriteLine($"│ {prompt.PadRight(width - 1)} │");
        Console.Write(pad); Console.WriteLine($"└{new string('─', width)}┘");

        string selectText = "➤ Option: ";
        string selectPad = GetCenterPadding(selectText.Length + 4);
        Console.Write(selectPad);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(selectText);
        Console.ForegroundColor = ConsoleColor.Yellow;
        string input = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;
        Console.ResetColor();

        bool confirmed = input == "y" || input == "yes";
        if (confirmed)
        {
            PrintSuccess("Action confirmed.");
        }
        else
        {
            PrintCenteredMessage("Action cancelled.", ConsoleColor.DarkGray);
        }
        return confirmed;
    }

    public static void PrintTable(string[] headers, int[] columnWidths, List<string[]> rows, HashSet<int> editableColIndices)
    {
        if (headers.Length != columnWidths.Length)
        {
            throw new ArgumentException("Headers count must match column widths count.");
        }

        int totalWidth = columnWidths.Sum() + (columnWidths.Length * 3) + 1;
        string pad = GetCenterPadding(totalWidth);

        Console.ForegroundColor = BorderColor;
        Console.Write(pad);
        PrintTopBorder(columnWidths);

        // Draw headers
        Console.ForegroundColor = BorderColor;
        Console.Write(pad);
        Console.Write("║");
        for (int i = 0; i < headers.Length; i++)
        {
            Console.Write(" ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(headers[i].PadRight(columnWidths[i]));
            Console.ForegroundColor = BorderColor;
            Console.Write(" ║");
        }
        Console.WriteLine();

        Console.Write(pad);
        PrintMiddleBorder(columnWidths);

        // Draw rows
        foreach (var row in rows)
        {
            Console.ForegroundColor = BorderColor;
            Console.Write(pad);
            Console.Write("║");
            for (int i = 0; i < row.Length; i++)
            {
                string cellVal = row[i];
                if (cellVal.Length > columnWidths[i])
                {
                    cellVal = cellVal[..(columnWidths[i] - 3)] + "...";
                }

                if (editableColIndices.Contains(i))
                {
                    Console.Write(" ");
                    Console.ForegroundColor = EditableColor;
                    Console.Write(cellVal.PadRight(columnWidths[i]));
                    Console.ForegroundColor = BorderColor;
                    Console.Write(" ║");
                }
                else
                {
                    Console.Write(" ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(cellVal.PadRight(columnWidths[i]));
                    Console.ForegroundColor = BorderColor;
                    Console.Write(" ║");
                }
            }
            Console.WriteLine();
        }

        Console.ForegroundColor = BorderColor;
        Console.Write(pad);
        PrintBottomBorder(columnWidths);
        Console.ResetColor();
    }

    private static void PrintTopBorder(int[] columnWidths)
    {
        Console.Write("╔");
        for (int i = 0; i < columnWidths.Length; i++)
        {
            Console.Write(new string('═', columnWidths[i] + 2));
            if (i < columnWidths.Length - 1) Console.Write("╦");
        }
        Console.WriteLine("╗");
    }

    private static void PrintMiddleBorder(int[] columnWidths)
    {
        Console.Write("╠");
        for (int i = 0; i < columnWidths.Length; i++)
        {
            Console.Write(new string('═', columnWidths[i] + 2));
            if (i < columnWidths.Length - 1) Console.Write("╬");
        }
        Console.WriteLine("╣");
    }

    private static void PrintBottomBorder(int[] columnWidths)
    {
        Console.Write("╚");
        for (int i = 0; i < columnWidths.Length; i++)
        {
            Console.Write(new string('═', columnWidths[i] + 2));
            if (i < columnWidths.Length - 1) Console.Write("╩");
        }
        Console.WriteLine("╝");
    }
}
