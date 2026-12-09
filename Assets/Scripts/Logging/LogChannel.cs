using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Logging
{
    [Serializable]
    public class LogChannel
    {
        [field: SerializeField] public LogTag Tag { get; private set; }
        [field: SerializeField] public bool IsEnabled { get; private set; } = true;

        public LogChannel(LogTag tag, bool isEnabled)
        {
            Tag = tag;
            IsEnabled = isEnabled;
        }

        public void SetEnabled(bool enabled)
        {
            IsEnabled = enabled;
        }
        
        //Conditional вырезает все использования методов при неудовлетворении условий
        //работает по принципу "или"
        
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [Conditional("LOGS_ENABLED")]
        public void Log<T>(T source, string message) where T: class
        {
            if(!IsEnabled) return;
            
            if (source is MonoBehaviour mono)
            {
                Debug.Log($"[{Tag.ToString()}] ({source.GetType().Name}) | {message}", mono);
            }
            else Debug.Log($"[{Tag.ToString()}] ({source.GetType().Name}) | {message}");
        }
        
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [Conditional("LOGS_ENABLED")]
        public void Log<T1, T2>(T1 source, string message, IEnumerable<T2> collection) where T1 : class
        {
            if(!IsEnabled) return;
            
            string log;
            log = $"[{Tag.ToString()}] ({source.GetType().Name}) | {message}";
            int n = 0;
            foreach (var el in collection)
            {
                n++;
                log += $"\n{n}. | {el} |";
            }
            Debug.Log(log);
        }
        
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [Conditional("LOGS_ENABLED")]
        public void LogError<T>(T source, string message) where T : class
        {
            if(!IsEnabled) return;
            
            if (source is MonoBehaviour mono)
            {
                Debug.LogError($"[{Tag.ToString()}] ({source.GetType().Name}) | {message}", mono);
            }
            else Debug.LogError($"[{Tag.ToString()}] ({source.GetType().Name}) | {message}");
        }
        
        [Conditional("UNITY_EDITOR")]
        [Conditional("DEVELOPMENT_BUILD")]
        [Conditional("LOGS_ENABLED")]
        public void LogWarning<T>(T source, string message) where T : class
        {
            if(!IsEnabled) return;
            
            if (source is MonoBehaviour mono)
            {
                Debug.LogWarning($"[{Tag.ToString()}] ({source.GetType().Name}) | {message}", mono);
            }
            else Debug.LogWarning($"[{Tag.ToString()}] ({source.GetType().Name}) | {message}");
        }
    }
}