using System;
using System.Collections.Generic;
using System.Diagnostics;
using Logger.Core.Abstractions;
using Logger.Core.Model;

namespace Logger.Core.Infrastructure
{
    public class Logger : ILogger
    {
        private readonly ILogSink _sink;
        private readonly string _defaultSource;
        private readonly string _appVersion;
        private readonly int _processId = Process.GetCurrentProcess().Id;
        private readonly string _machine = Environment.MachineName;

        public Logger(ILogSink sink, string defaultSource = null, string appVersion = null)
        {
            _sink = sink;
            _defaultSource = defaultSource ?? "App";
            _appVersion = appVersion;
        }

        public void Log(LogLevel level, string message, Exception ex = null, int? eventId = null,
                        string source = null, Dictionary<string, object> properties = null,
                        string traceId = null, string spanId = null)
        {
            var evt = new LogEvent
            {
                TimestampUtc = DateTimeOffset.UtcNow,
                Level = level,
                Source = source ?? _defaultSource,
                EventId = eventId,
                Message = message,
                Exception = ExceptionInfo.FromException(ex),
                TraceId = traceId,
                SpanId = spanId,
                ThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId,
                ProcessId = _processId,
                Machine = _machine,
                AppVersion = _appVersion,
                Properties = properties ?? new Dictionary<string, object>()
            };

            _sink.Emit(evt);
        }

        // Упрощённые методы
        public void Trace(string m, Dictionary<string, object> p = null) => Log(LogLevel.Trace, m, properties: p);
        public void Debug(string m, Dictionary<string, object> p = null) => Log(LogLevel.Debug, m, properties: p);
        public void Info(string m, Dictionary<string, object> p = null) => Log(LogLevel.Information, m, properties: p);
        public void Warn(string m, Dictionary<string, object> p = null) => Log(LogLevel.Warning, m, properties: p);
        public void Error(string m, Exception ex = null, Dictionary<string, object> p = null) => Log(LogLevel.Error, m, ex, properties: p);
        public void Critical(string m, Exception ex = null, Dictionary<string, object> p = null) => Log(LogLevel.Critical, m, ex, properties: p);
    }
}
