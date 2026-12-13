using System;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using UnityEngine;

namespace Training.Lessons.Rewards
{
    [Serializable]
    public struct RewardDefinition
    {
        [field: SerializeField] public RewardStrategyID StrategyID { get; private set; }
        [field: SerializeField] public float Weight { get; private set; }
        
        public RewardDefinition(RewardStrategyID strategyID, float weight)
        {
            StrategyID = strategyID;
            Weight = weight;
        }
    }
}