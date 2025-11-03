using Logger.Core.Abstractions;
using Logger.Core.Model;
using Newtonsoft.Json;

namespace Logger.Core.Formatters
{
    public class JsonLinesFormatter : ILogFormatter
    {
        private readonly JsonSerializerSettings _settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Newtonsoft.Json.Formatting.None // 👈 добавили уточнение
        };

        public string Format(LogEvent evt)
        {
            return JsonConvert.SerializeObject(evt, _settings);
        }
    }
}

