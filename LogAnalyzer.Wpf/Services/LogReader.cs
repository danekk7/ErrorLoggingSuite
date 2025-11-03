using System;
using System.Collections.Generic;
using System.IO;
using Logger.Core.Model;
using Newtonsoft.Json;

namespace LogAnalyzer.Wpf.Services
{
    public class LogReader
    {
        public IEnumerable<LogEvent> ReadFolder(string folder)
        {
            if (!Directory.Exists(folder))
                yield break;

            foreach (var file in Directory.EnumerateFiles(folder, "*.log", SearchOption.TopDirectoryOnly))
            {
                foreach (var evt in ReadFile(file))
                    yield return evt;
            }
        }

        public IEnumerable<LogEvent> ReadFile(string path)
        {
            foreach (var line in File.ReadLines(path))
            {
                LogEvent evt = null;

                try
                {
                    evt = JsonConvert.DeserializeObject<LogEvent>(line);
                }
                catch
                {
                    // Игнорируем повреждённые строки
                }

                if (evt != null)
                    yield return evt;
            }
        }
    }
}
