using System;
using System.Globalization;

namespace Dazed.Vitals
{
    public static class Scriptorium
    {
        public static event Action<string>? OnEntryRecord;
        public static void Message(object? obj, LoggingDomain domain) => Message(message: obj?.ToString(), domain);
        public static void Message(string? message, LoggingDomain domain)
        {
            string result = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture) + " - ";
            result += domain.ToString();
            result += string.IsNullOrEmpty(message) ? "Null message." : message.EndWithDot();
            Console.WriteLine(result);
            OnEntryRecord?.Invoke("Message: " + result);
        }
        public static void Warn(object? obj, LoggingDomain domain) => Warn(message: obj?.ToString(), domain);
        public static void Warn(string? message, LoggingDomain domain)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            string result = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture) + " - ";
            result += domain.ToString();
            result += string.IsNullOrEmpty(message) ? "Null message." : message.EndWithDot();
            Console.WriteLine(result);
            Console.ResetColor();
            OnEntryRecord?.Invoke("Warning: " + result);
        }
        public static void Error(object obj, LoggingDomain domain) => Error(obj?.ToString(), domain);
        public static void Error(string? message, LoggingDomain domain)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            string result = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture) + " - ";
            result += domain.ToString();
            result += string.IsNullOrEmpty(message) ? "Null message." : message.EndWithDot();
            Console.WriteLine(result);
            Console.ResetColor();
            OnEntryRecord?.Invoke("Error: " + result);
        }
        private static void Error(string? message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            string result = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture) + " - ";
            result += string.IsNullOrEmpty(message) ? "Null message." : message.EndWithDot();
            Console.WriteLine(result);
            Console.ResetColor();
            OnEntryRecord?.Invoke("Error: " + result);
        }

        public static void LogException(Exception ex, LoggingDomain domain)
        {
            Error("An exception occurred.", domain);
            Error($"Error message: {ex.Message}");
            Error($"Stack trace: {ex.StackTrace}");
            Error($"Source: {ex.Source}");
        }
    }
}
