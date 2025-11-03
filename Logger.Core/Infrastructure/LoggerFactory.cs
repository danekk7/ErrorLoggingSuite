using System;
using System.IO;
using Logger.Core.Abstractions;
using Logger.Core.Formatters;
using Logger.Core.Sinks;

namespace Logger.Core.Infrastructure
{
    public static class LoggerFactory
    {
        public static ILogger CreateDefault(string appName, string appVersion = null, string baseDirectory = null, long maxBytes = 10 * 1024 * 1024)
        {
            if (baseDirectory == null)
                baseDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            var sink = new FileLogSink(baseDirectory, appName, maxBytes, new JsonLinesFormatter());
            return new Logger(sink, defaultSource: appName, appVersion: appVersion);
        }
    }
}
