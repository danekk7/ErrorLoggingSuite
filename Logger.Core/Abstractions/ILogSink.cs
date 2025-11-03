using Logger.Core.Model;

namespace Logger.Core.Abstractions
{
    public interface ILogSink
    {
        void Emit(LogEvent evt); // записывает одно событие
        void Flush();            // сброс буфера на диск
    }
}
