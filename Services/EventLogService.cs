using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text.RegularExpressions;
using WinShutdownMonitor.Models;

namespace WinShutdownMonitor.Services
{
    public class EventLogService
    {
        private readonly DiagnosticService _diagnosticService = new();

        public List<ShutdownEvent> GetShutdownEvents(int maxEvents = 50)
        {
            var events = new List<ShutdownEvent>();
            try
            {
                // XPath query for faster filtering - only unexpected shutdowns (6008)
                string query = "*[System[(EventID=6008)]]";
                var logQuery = new EventLogQuery("System", PathType.LogName, query);
                using var reader = new EventLogReader(logQuery);

                for (var eventInstance = reader.ReadEvent(); eventInstance != null && events.Count < maxEvents; eventInstance = reader.ReadEvent())
                {
                    events.Add(ParseEventInstance(eventInstance));
                }

                return events.OrderByDescending(e => e.Time).ToList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error reading event log: {ex.Message}");
            }
            return events;
        }

        private ShutdownEvent ParseEventInstance(EventRecord entry)
        {
            var ev = new ShutdownEvent
            {
                Time = entry.TimeCreated ?? DateTime.Now,
                EventId = entry.Id,
                MachineName = entry.MachineName,
                RawMessage = entry.FormatDescription(),
                Type = entry.Id == 6008 ? ShutdownType.Unexpected : ShutdownType.Planned
            };

            // Get initial tip from Event ID
            ev.DiagnosticTip = _diagnosticService.GetTipByEventId(entry.Id);

            if (entry.Id == 1074)
            {
                var message = ev.RawMessage;
                
                var processMatch = Regex.Match(message, @"process (.*?) \(", RegexOptions.IgnoreCase);
                if (processMatch.Success) ev.ProcessName = processMatch.Groups[1].Value;

                var userMatch = Regex.Match(message, @"user (.*?) for", RegexOptions.IgnoreCase);
                if (userMatch.Success) ev.UserName = userMatch.Groups[1].Value;

                var reasonMatch = Regex.Match(message, @"reason: (.*?)(\n|\r|$)", RegexOptions.IgnoreCase);
                if (reasonMatch.Success) ev.Reason = reasonMatch.Groups[1].Value.Trim();

                // Try to extract hex reason code
                var codeMatch = Regex.Match(message, "0x[0-9a-fA-F]+", RegexOptions.IgnoreCase);
                if (codeMatch.Success && uint.TryParse(codeMatch.Value.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out uint code))
                {
                    var reasonTip = _diagnosticService.GetTipByReasonCode(code);
                    if (!string.IsNullOrEmpty(reasonTip)) ev.DiagnosticTip = reasonTip;
                }

                if (message.Contains("restart", StringComparison.OrdinalIgnoreCase)) ev.Type = ShutdownType.Restart;
                else if (message.Contains("shutdown", StringComparison.OrdinalIgnoreCase)) ev.Type = ShutdownType.Shutdown;
            }
            else if (entry.Id == 6008)
            {
                ev.Reason = "Внезапное выключение системы.";
                ev.RelatedEvent = "Kernel-Power (код 41)";
            }

            // Append general recommendations if it's a critical error
            var generalRec = _diagnosticService.GetGeneralRecommendation(entry.Id);
            if (!string.IsNullOrEmpty(generalRec))
            {
                ev.DiagnosticTip = $"{ev.DiagnosticTip}\n\n{generalRec}";
            }

            return ev;
        }
    }
}

