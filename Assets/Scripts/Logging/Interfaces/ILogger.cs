using System.Collections.Generic;

namespace Logging.Interfaces
{
    public interface ILogger
    {
        public void Log<T>(T source, string message, LogTag logTag = LogTag.GENERAL) where T : class;
        public void Log<T1, T2>(T1 source, string message, IEnumerable<T2> collection, LogTag logTag = LogTag.GENERAL) where T1 : class;
        public void LogError<T>(T source, string message, LogTag logTag = LogTag.GENERAL) where T : class;
        public void LogWarning<T>(T source, string message, LogTag logTag = LogTag.GENERAL) where T : class;
    }
}