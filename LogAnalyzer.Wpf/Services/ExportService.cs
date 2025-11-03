using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Logger.Core.Model;
using Newtonsoft.Json;

namespace LogAnalyzer.Wpf.Services
{
    public class ExportService
    {
        private static readonly string[] SensitiveKeys =
        {
            "email", "mail", "phone", "login", "username", "user", "password"
        };

        // ✅ Маскировка чувствительных данных
        private LogEvent Sanitize(LogEvent evt)
        {
            var clone = JsonConvert.DeserializeObject<LogEvent>(
                JsonConvert.SerializeObject(evt)); // глубокая копия

            foreach (var key in SensitiveKeys)
            {
                var kv = clone.Properties
                    .FirstOrDefault(p =>
                        p.Key != null &&
                        p.Key.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0);

                if (!string.IsNullOrEmpty(kv.Key))
                    clone.Properties[kv.Key] = "***";
            }

            return clone;
        }

        // ✅ Экспорт в JSON
        public void ExportToJson(IEnumerable<LogEvent> eventsList, string path)
        {
            var sanitized = eventsList.Select(Sanitize).ToList();
            var json = JsonConvert.SerializeObject(sanitized, Formatting.Indented);
            File.WriteAllText(path, json, Encoding.UTF8);
        }

        // ✅ Экспорт в CSV
        public void ExportToCsv(IEnumerable<LogEvent> eventsList, string path)
        {
            var sanitized = eventsList.Select(Sanitize).ToList();
            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.WriteLine("TimestampUtc,Level,Source,Message");

                foreach (var evt in sanitized)
                {
                    var msg = evt.Message?.Replace(",", ";").Replace("\r", "").Replace("\n", " ");
                    sw.WriteLine($"{evt.TimestampUtc:u},{evt.Level},{evt.Source},{msg}");
                }
            }
        }
    }
}
