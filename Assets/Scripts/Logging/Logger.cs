using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Debug = UnityEngine.Debug;
using ILogger = Logging.Interfaces.ILogger;

namespace Logging
{
    using ILogger = Interfaces.ILogger;

    public class Logger : ILogger
    {
        private LogSettings _logSettings;
        private Dictionary<LogTag, LogChannel> _logChannels;
        
        [Inject]
        private void Construct(LogSettings logSettings)
        {
            _logSettings = logSettings;
            _logChannels = logSettings.LogChannels;
        }
        
        public void Log<T>(T source, string message, LogTag logTag = LogTag.GENERAL) where T : class
        {
            if (_logChannels.TryGetValue(logTag, out LogChannel channel))
            {
                channel.Log(source, message);
            }
            else ErrorFindChannel(logTag);
        }

        public void Log<T1, T2>(T1 source, string message, IEnumerable<T2> collection,
            LogTag logTag = LogTag.GENERAL) where T1 : class
        {
            if (_logChannels.TryGetValue(logTag, out LogChannel channel))
            {
                channel.Log(source, message, collection);
            }
            else ErrorFindChannel(logTag);
        }

        public void LogError<T>(T source, string message, LogTag logTag = LogTag.GENERAL) where T : class
        {
            if (_logChannels.TryGetValue(logTag, out LogChannel channel))
            {
                channel.LogError(source, message);
            }
            else ErrorFindChannel(logTag);
        }

        public void LogWarning<T>(T source, string message, LogTag logTag = LogTag.GENERAL) where T : class
        {
            if (_logChannels.TryGetValue(logTag, out LogChannel channel))
            {
                channel.LogWarning(source, message);
            }
            else ErrorFindChannel(logTag);
        }

        private void ErrorFindChannel(LogTag logTag)
        {
            Debug.LogError($"[[LOGGER]] Log Channel with this Log Tag not found {logTag.ToString()}");
        }
    }
}