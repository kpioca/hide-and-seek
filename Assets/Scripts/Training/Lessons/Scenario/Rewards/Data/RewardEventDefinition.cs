using System;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using UnityEngine;

namespace Training.Lessons.Rewards
{
    /// <summary>
    /// ID и вес награды, которая дается при вызове события (вес - значение награды)
    /// </summary>
    [Serializable]
    public struct RewardEventDefinition
    {
        [field: SerializeField] public RewardStrategyEventID Strategy { get; private set; }
        [field: SerializeField] public float Weight { get; private set; }
        
        public RewardEventDefinition(RewardStrategyEventID strategy, float weight)
        {
            Strategy = strategy;
            Weight = weight;
        }
    }
}