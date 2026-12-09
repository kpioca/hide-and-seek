using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.Characteristics;
using TMPro;
using UnityEngine;

namespace Gameplay.Scripts.Characteristics
{
    [CreateAssetMenu(fileName = "StatDatabase", menuName = "TEFA/New StatDatabase")]
    public class StatDatabase: ScriptableObject
    {
        [SerializeField] private StatIcon<StatTypeNum>[] _numStatIcons;
        public Dictionary<StatTypeNum, Sprite> NumStatIcons
        {
            get
            {
                Dictionary<StatTypeNum, Sprite> dict = new();
                foreach (StatIcon<StatTypeNum> statIcon in _numStatIcons)
                    dict[statIcon.Stat] = statIcon.Icon;
                return dict;
            }
        }
        
        [SerializeField] private StatIcon<StatTypeBool>[] _boolStatIcons;
        public Dictionary<StatTypeBool, Sprite> BoolStatIcons
        {
            get
            {
                Dictionary<StatTypeBool, Sprite> dict = new();
                foreach (StatIcon<StatTypeBool> statIcon in _boolStatIcons)
                    dict[statIcon.Stat] = statIcon.Icon;
                return dict;
            }
        }
        
        [Serializable]
        public class StatIcon<T> where T: Enum
        {
            [field: SerializeField] public T Stat { get; private set; }
            [field: SerializeField] public Sprite Icon { get; private set; }
        }
    }
}