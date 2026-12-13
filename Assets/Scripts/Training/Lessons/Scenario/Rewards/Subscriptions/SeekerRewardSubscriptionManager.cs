using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Agents.Triggers;
using Logging.Interfaces;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Positive_Rewards.Events;
using Zenject;

namespace Training.Lessons.Rewards.Subscriptions
{
    public class SeekerRewardSubscriptionManager: IRewardSubscriptionManager
    {
        [Inject] private readonly IRewardController _rewardController;
        [Inject] private readonly IRewardStrategyRegistry _registry;
        [Inject] private readonly ICatchTrigger _catchTrigger;
        [Inject] private readonly ILogger _logger;
        
        public void ApplyProfile(RewardProfile profile)
        {
            UnSubscribeAll();
            SubscribeAll(profile);
        }

        public void UnSubscribeAll()
        {
            UnSubscribe(_catchTrigger);
        }

        private void SubscribeAll(RewardProfile profile)
        {
            Subscribe(_catchTrigger, profile);
        }

        private void Subscribe<TEvent>(IRewardEventCaller<TEvent> eventCaller, RewardProfile profile)
        {
            var strategies = _registry.GetStrategies<TEvent>();
            if (strategies == null)
            {
                _logger.LogWarning(this,
                    $"В регистре нет стратегий, которые относятся к событию [{typeof(TEvent).Name}])]");
                return;
            }
            
            
            var strategyIds = profile.EventStrategies
                .Select(definition => definition.Strategy)
                .ToHashSet();
            //Берем только те стратегии, чьи ID есть в profile
            strategies = strategies
                .Where(strategy => strategyIds.Contains(strategy.ID));
            
            if (strategies.Any(strategy => strategy.EventType == typeof(TEvent)))
            {
                eventCaller.RewardCalled += _rewardController.Handle;
            }
        }
        
        private void UnSubscribe<TEvent>(IRewardEventCaller<TEvent> eventCaller)
        {
            eventCaller.RewardCalled -= _rewardController.Handle;
        }
    }
}