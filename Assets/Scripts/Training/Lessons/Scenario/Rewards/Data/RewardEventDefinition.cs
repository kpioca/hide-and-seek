using System;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using UnityEngine;

namespace Training.Lessons.Rewards
{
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