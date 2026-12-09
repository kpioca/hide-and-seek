using System;
using System.Collections.Generic;

namespace Training.Lessons.Rewards
{
    public sealed class RewardProfile
    {
        public IReadOnlyList<RewardDefinition> Strategies { get; }
        /// <summary>
        /// Ключ - тип события
        /// </summary>
        public IReadOnlyDictionary<Type, IReadOnlyList<RewardEventDefinition>> EventStrategies { get; }
        
        
        public RewardProfile(IReadOnlyList<RewardDefinition> strategies, 
            IReadOnlyDictionary<Type, IReadOnlyList<RewardEventDefinition>> eventStrategies)
        {
            Strategies = strategies;
            EventStrategies = eventStrategies;
        }
    }
}