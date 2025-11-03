using Logger.Core.Model;

namespace Logger.Core.Abstractions
{
    public interface ILogFormatter
    {
        string Format(LogEvent evt);
    }
}
