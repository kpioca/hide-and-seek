using System;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using UnityEngine;

namespace Training.Lessons.Rewards
{
    [Serializable]
    public struct RewardDefinition
    {
        [field: SerializeField] public RewardStrategyID Strategy { get; private set; }
        [field: SerializeField] public float Weight { get; private set; }
        
        public RewardDefinition(RewardStrategyID strategy, float weight)
        {
            Strategy = strategy;
            Weight = weight;
        }
    }
}