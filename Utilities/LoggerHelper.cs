using System;
using System.IO;

namespace DesktopCalculatorAutomation.Utilities
{
    public static class LoggerHelper
    {
        // Log folder

        private static readonly string LogFolder =
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "Logs");

        // Log file path

        private static readonly string LogFilePath =
            Path.Combine(
                LogFolder,
                $"ExecutionLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

        // Log message

        public static void Log(
            string message)
        {
            try
            {
                // Create logs folder

                if (!Directory.Exists(
                    LogFolder))
                {
                    Directory.CreateDirectory(
                        LogFolder);
                }

                // Format log

                string formattedMessage =
                    $"[{DateTime.Now:HH:mm:ss}] {message}";

                // Console logging

                Console.WriteLine(
                    formattedMessage);

                // File logging

                File.AppendAllText(
                    LogFilePath,
                    formattedMessage +
                    Environment.NewLine);
            }
            catch
            {
                // Ignore logging failures
            }
        }
    }
}