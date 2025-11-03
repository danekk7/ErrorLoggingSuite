using System;
using System.Collections.Generic;
using Logger.Core.Model;

namespace Logger.Core.Abstractions
{
    public interface ILogger
    {
        void Log(LogLevel level, string message, Exception ex = null, int? eventId = null,
                 string source = null, Dictionary<string, object> properties = null,
                 string traceId = null, string spanId = null);

        // Упрощённые методы
        void Trace(string message, Dictionary<string, object> props = null);
        void Debug(string message, Dictionary<string, object> props = null);
        void Info(string message, Dictionary<string, object> props = null);
        void Warn(string message, Dictionary<string, object> props = null);
        void Error(string message, Exception ex = null, Dictionary<string, object> props = null);
        void Critical(string message, Exception ex = null, Dictionary<string, object> props = null);
    }
}
