using System.Linq;
using Logging.Interfaces;
using Training.Lessons.Rewards.Events;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Negative_Rewards;
using Training.Lessons.Rewards.Positive_Rewards.Events;
using Zenject;

namespace Training.Lessons.Rewards.Subscriptions
{
    /// <summary>
    /// Подписывает контроллер наград агента на события сценария только для тех
    /// стратегий, которые перечислены в RewardProfile.
    /// </summary>
    public class SeekerRewardSubscriptionManager: IRewardSubscriptionManager
    {
        [Inject] private readonly IRewardController _rewardController;
        [Inject] private readonly IRewardStrategyRegistry _registry;
        [Inject] private readonly ScenarioRewardEventCaller _eventCaller;
        [Inject] private readonly ILogger _logger;

        private bool _subscribedToTarget;
        private bool _subscribedToCollision;
        
        public void ApplyProfile(RewardProfile profile)
        {
            UnSubscribeAll();
            if (profile == null)
                return;

            Subscribe<TargetReachedEvent>(_eventCaller, profile, () => _subscribedToTarget = true);
            Subscribe<CollisionEvent>(_eventCaller, profile, () => _subscribedToCollision = true);
        }

        public void UnSubscribeAll()
        {
            if (_subscribedToTarget)
                _eventCaller.TargetReached -= _rewardController.Handle;
            if (_subscribedToCollision)
                _eventCaller.Collided -= _rewardController.Handle;

            _subscribedToTarget = false;
            _subscribedToCollision = false;
        }

        private void Subscribe<TEvent>(
            ScenarioRewardEventCaller eventCaller,
            RewardProfile profile,
            System.Action markSubscribed)
        {
            var strategies = _registry.GetStrategies<TEvent>();
            if (strategies == null)
            {
                _logger.LogWarning(this,
                    $"В регистре нет стратегий для события [{typeof(TEvent).Name}]");
                return;
            }

            var eventStrategyIds = profile.EventStrategies
                .Select(definition => definition.Strategy)
                .ToHashSet();

            bool profileUsesEvent = strategies.Any(strategy => eventStrategyIds.Contains(strategy.ID));
            if (!profileUsesEvent)
                return;

            if (typeof(TEvent) == typeof(TargetReachedEvent))
                eventCaller.TargetReached += _rewardController.Handle;
            else if (typeof(TEvent) == typeof(CollisionEvent))
                eventCaller.Collided += _rewardController.Handle;

            markSubscribed();
        }
    }
}
