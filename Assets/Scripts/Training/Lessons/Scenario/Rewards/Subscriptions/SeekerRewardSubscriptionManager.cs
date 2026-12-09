using System;
using System.Collections.Generic;
using Agents.Triggers;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Positive_Rewards.Events;
using Zenject;

namespace Training.Lessons.Rewards.Subscriptions
{
    public class SeekerRewardSubscriptionManager: IRewardSubscriptionManager
    {
        [Inject] private readonly IRewardController _rewardController;
        [Inject] private readonly ICatchTrigger _catchTrigger;
        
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
            if (profile.EventStrategies.ContainsKey(typeof(TEvent)))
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