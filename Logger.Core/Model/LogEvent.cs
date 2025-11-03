using System;
using System.Collections.Generic;

namespace Logger.Core.Model
{
    public class LogEvent
    {
        public DateTimeOffset TimestampUtc { get; set; }
        public LogLevel Level { get; set; }
        public string Source { get; set; }        // Класс/модуль/категория
        public int? EventId { get; set; }
        public string Message { get; set; }
        public ExceptionInfo Exception { get; set; }

        // Диагностика
        public string TraceId { get; set; }
        public string SpanId { get; set; }
        public int? ThreadId { get; set; }
        public int? ProcessId { get; set; }
        public string Machine { get; set; }
        public string AppVersion { get; set; }

        // Дополнительные структурированные данные
        public Dictionary<string, object> Properties { get; set; } = new Dictionary<string, object>();
    }
}
