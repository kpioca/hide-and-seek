using System;
using System.Collections.Generic;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public sealed class RewardStrategyRegistry: IRewardStrategyRegistry
    {
        private readonly IReadOnlyDictionary<RewardStrategyID, IRewardStrategy> _strategies;
        private readonly IReadOnlyDictionary<RewardStrategyEventID, IRewardEventStrategy> _eventStrategies;
        private readonly IReadOnlyDictionary<Type, IReadOnlyList<IRewardEventStrategy>> _eventTypeDictionary;

        public RewardStrategyRegistry(IReadOnlyDictionary<RewardStrategyID, IRewardStrategy> strategies, 
            IReadOnlyDictionary<RewardStrategyEventID, IRewardEventStrategy> eventStrategies, 
            IReadOnlyDictionary<Type, IReadOnlyList<IRewardEventStrategy>> eventTypeDictionary)
        {
            _strategies = strategies;
            _eventStrategies = eventStrategies;
            _eventTypeDictionary = eventTypeDictionary;
        }

        public IRewardStrategy GetStrategy(RewardStrategyID id)
        {
            if(_strategies == null)
                throw new NullReferenceException(nameof(_strategies));
            if(_strategies.TryGetValue(id, out var strategy))
                return strategy;
            throw new KeyNotFoundException();
        }

        public IRewardEventStrategy GetStrategy(RewardStrategyEventID id)
        {
            if(_eventStrategies == null)
                throw new NullReferenceException(nameof(_eventStrategies));
            if(_eventStrategies.TryGetValue(id, out var strategy))
                return strategy;
            throw new KeyNotFoundException();
        }

        public IEnumerable<IRewardEventStrategy<TEvent>> GetStrategies<TEvent>()
        {
            if(_eventTypeDictionary == null)
                throw new NullReferenceException(nameof(_eventTypeDictionary));
            if (_eventTypeDictionary.TryGetValue(typeof(TEvent), out var strategies))
                return (IEnumerable<IRewardEventStrategy<TEvent>>)strategies;
            throw new KeyNotFoundException();
        }
    }
}