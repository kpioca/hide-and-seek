using System;
using System.Collections.Generic;
using Training.Lessons.Rewards.Enum;
using UnityEngine;

namespace Training.Lessons.Rewards
{
    [Serializable]
    public sealed class RewardProfile
    {
        [SerializeField] private List<RewardDefinition> _strategies;
        public IReadOnlyList<RewardDefinition> Strategies => _strategies;
        [SerializeField] private List<RewardEventDefinition> _eventStrategies;
        public List<RewardEventDefinition> EventStrategies => _eventStrategies;
    }
}