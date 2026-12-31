using System;
using System.Collections.Generic;
using Logging.Interfaces;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;

namespace Training.Lessons.Rewards
{
    public sealed class RewardStrategyRegistry: IRewardStrategyRegistry
    {
        private readonly ILogger _logger;
        private readonly IReadOnlyDictionary<RewardStrategyID, IRewardStrategy> _strategies;
        private readonly IReadOnlyDictionary<RewardStrategyEventID, IRewardEventStrategy> _eventStrategies;
        private readonly IReadOnlyDictionary<Type, object> _eventTypeDictionary;

        public RewardStrategyRegistry(ILogger logger,
            IReadOnlyDictionary<RewardStrategyID, IRewardStrategy> strategies, 
            IReadOnlyDictionary<RewardStrategyEventID, IRewardEventStrategy> eventStrategies, 
            IReadOnlyDictionary<Type, object> eventTypeDictionary)
        {
            _logger = logger;
            _strategies = strategies;
            _eventStrategies = eventStrategies;
            _eventTypeDictionary = eventTypeDictionary;
        }

        public IRewardStrategy GetStrategy(RewardStrategyID id)
        {
            if (_strategies == null)
            {
                _logger.LogError(this, "Strategies is null");
                return null;
            }
            if(_strategies.TryGetValue(id, out var strategy))
                return strategy;
            _logger.LogError(this, $"Стратегия с ID [{id}] не найдена");
            return null;
        }

        public IRewardEventStrategy GetStrategy(RewardStrategyEventID id)
        {
            if (_eventStrategies == null)
            {
                _logger.LogError(this, "Event Strategies is null");
                return null;
            }
            if(_eventStrategies.TryGetValue(id, out var strategy))
                return strategy;
            _logger.LogError(this, $"Событийная стратегия с ID [{id}] не найдена");
            return null;
        }

        public IEnumerable<IRewardEventStrategy<TEvent>> GetStrategies<TEvent>()
        {
            if (_eventTypeDictionary == null)
            {
                _logger.LogError(this, "Event Type Dictionary is null");
                return null;
            }
            if (_eventTypeDictionary.TryGetValue(typeof(TEvent), out var strategies) &&
                strategies is IEnumerable<IRewardEventStrategy<TEvent>> typedStrategies)
                return typedStrategies;

            _logger.LogError(this, $"Событийная стратегия для [{typeof(TEvent)}] отсутствует или имеет неверный тип");
            return null;
        }
    }
}
