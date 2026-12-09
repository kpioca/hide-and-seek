using System.Collections.Generic;
using UnityEngine;

namespace Logging
{
    [CreateAssetMenu(fileName = "LogSettings", menuName = "HideAndSeek/New LogSettings")]
    public class LogSettings: ScriptableObject
    {
        [SerializeField] private LogChannel[] _logChannels;

        public Dictionary<LogTag, LogChannel> LogChannels
        {
            get
            {
                if (_logChannels != null)
                {
                    Dictionary<LogTag, LogChannel> logDict = new();
                    foreach (var logChannel in _logChannels)
                        logDict[logChannel.Tag] = logChannel;
                    return logDict;
                }
                return null;
            }
        }
    }
}