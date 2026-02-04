/*
 * TestLogger.cs
 * Logging utility for .NET test cases
 * This file will be copied to the generated test project
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MedJourneyTests.SmokeTests
{
    /// <summary>
    /// Logger for test execution - generates HTML logs
    /// </summary>
    public class TestLogger
    {
        private List<LogEntry> logEntries;
        private string logDirectory;
        private string currentTestName;

        public TestLogger(string logDir = "logs")
        {
            logEntries = new List<LogEntry>();
            logDirectory = Path.Combine(Directory.GetCurrentDirectory(), logDir);
            Directory.CreateDirectory(logDirectory);
        }

        public void SetTestName(string testName)
        {
            currentTestName = testName;
        }

        public void LogInfo(string message)
        {
            Log("INFO", message);
        }

        public void LogWarning(string message)
        {
            Log("WARNING", message);
        }

        public void LogError(string message)
        {
            Log("ERROR", message);
        }

        private void Log(string level, string message)
        {
            var entry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Message = message
            };
            logEntries.Add(entry);

            // Also write to console
            Console.WriteLine($"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss}] [{level}] {message}");
        }

        public void GenerateHtmlReport()
        {
            string fileName = $"TestLog_{currentTestName}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
            string filePath = Path.Combine(logDirectory, fileName);

            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine($"    <title>Test Log - {currentTestName}</title>");
            html.AppendLine("    <style>");
            html.AppendLine(@"
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 20px;
            background-color: #f5f5f5;
        }
        .container {
            max-width: 1200px;
            margin: 0 auto;
            background-color: white;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
        }
        h1 {
            color: #333;
            border-bottom: 3px solid #4CAF50;
            padding-bottom: 15px;
            margin-bottom: 30px;
        }
        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        th {
            background-color: #4CAF50;
            color: white;
            padding: 15px;
            text-align: left;
            font-weight: bold;
        }
        td {
            padding: 12px 15px;
            border-bottom: 1px solid #ddd;
        }
        .info {
            background-color: #e3f2fd;
        }
        .warning {
            background-color: #fff3e0;
        }
        .error {
            background-color: #ffebee;
        }
        .badge {
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 11px;
            font-weight: bold;
            display: inline-block;
        }
        .badge-info {
            background-color: #2196F3;
            color: white;
        }
        .badge-warning {
            background-color: #ff9800;
            color: white;
        }
        .badge-error {
            background-color: #f44336;
            color: white;
        }
        .summary {
            background-color: #f0f0f0;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
        }
        .timestamp {
            color: #666;
            font-size: 14px;
        }
");
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("    <div class='container'>");
            html.AppendLine($"        <h1>Test Execution Log: {currentTestName}</h1>");
            html.AppendLine($"        <div class='summary'>");
            html.AppendLine($"            <p class='timestamp'><strong>Generated:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
            html.AppendLine($"            <p><strong>Total Log Entries:</strong> {logEntries.Count}</p>");
            html.AppendLine($"        </div>");
            html.AppendLine("        <table>");
            html.AppendLine("            <thead>");
            html.AppendLine("                <tr>");
            html.AppendLine("                    <th>Timestamp</th>");
            html.AppendLine("                    <th>Level</th>");
            html.AppendLine("                    <th>Message</th>");
            html.AppendLine("                </tr>");
            html.AppendLine("            </thead>");
            html.AppendLine("            <tbody>");

            foreach (var entry in logEntries)
            {
                string rowClass = entry.Level.ToLower();
                string badgeClass = $"badge-{rowClass}";

                html.AppendLine($"                <tr class='{rowClass}'>");
                html.AppendLine($"                    <td>{entry.Timestamp:yyyy-MM-dd HH:mm:ss}</td>");
                html.AppendLine($"                    <td><span class='badge {badgeClass}'>{entry.Level}</span></td>");
                html.AppendLine($"                    <td>{entry.Message}</td>");
                html.AppendLine("                </tr>");
            }

            html.AppendLine("            </tbody>");
            html.AppendLine("        </table>");
            html.AppendLine("    </div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            File.WriteAllText(filePath, html.ToString());
            LogInfo($"HTML report generated: {filePath}");
        }

        private class LogEntry
        {
            public DateTime Timestamp { get; set; }
            public string Level { get; set; }
            public string Message { get; set; }
        }
    }
}
