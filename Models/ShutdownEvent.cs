using System;

namespace WinShutdownMonitor.Models
{
    public enum ShutdownType
    {
        Planned,
        Unexpected,
        Restart,
        Shutdown,
        Unknown
    }

    public class ShutdownEvent
    {
        public DateTime Time { get; set; }
        public int EventId { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string ProcessName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public ShutdownType Type { get; set; }
        public string RawMessage { get; set; } = string.Empty;
        public string DiagnosticTip { get; set; } = string.Empty;
        public string RelatedEvent { get; set; } = string.Empty;
    }
}
