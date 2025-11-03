using System;
using System.Collections.Generic;

namespace Logger.Core.Model
{
    public class ExceptionInfo
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public ExceptionInfo Inner { get; set; }
        public Dictionary<string, string> Data { get; set; }

        public static ExceptionInfo FromException(Exception ex)
        {
            if (ex == null) return null;
            return new ExceptionInfo
            {
                Type = ex.GetType().FullName,
                Message = ex.Message,
                StackTrace = ex.StackTrace,
                Data = ToDictionary(ex.Data),
                Inner = FromException(ex.InnerException)
            };
        }

        private static Dictionary<string, string> ToDictionary(System.Collections.IDictionary data)
        {
            var dict = new Dictionary<string, string>();
            if (data == null) return dict;
            foreach (var key in data.Keys)
                dict[key?.ToString() ?? "null"] = data[key]?.ToString();
            return dict;
        }
    }
}
