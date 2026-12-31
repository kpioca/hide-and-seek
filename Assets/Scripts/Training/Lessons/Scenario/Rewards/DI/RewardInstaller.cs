using System;
using System.Collections.Generic;
using Logging.Interfaces;
using Training.Lessons.Rewards.Enum;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Rewards.Negative_Rewards;
using Training.Lessons.Rewards.Positive_Rewards;
using Training.Lessons.Rewards.Positive_Rewards.Events;
using Zenject;

namespace Training.Lessons.Rewards.DI
{
    public class RewardInstaller: Installer<RewardInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<RewardStrategyRegistry>().FromMethod((ctx) =>
            {
                Dictionary<RewardStrategyID, IRewardStrategy> rewardDict = new()
                {
                    { RewardStrategyID.DistanceProgress, new DistanceProgressReward() },
                    { RewardStrategyID.StepPenalty, new StepPenalty() },
                    { RewardStrategyID.StuckPenalty, new StuckPenalty() }
                };

                var targetReachedReward = new TargetReachedReward();
                var collisionPenalty = new CollisionPenalty();
                Dictionary<RewardStrategyEventID, IRewardEventStrategy> rewardEventDict = new()
                {
                    { RewardStrategyEventID.TargetReached, targetReachedReward },
                    { RewardStrategyEventID.CollisionPenalty, collisionPenalty }
                };

                Dictionary<Type, object> rewardTypeDict = new()
                {
                    { typeof(TargetReachedEvent), new IRewardEventStrategy<TargetReachedEvent>[] { targetReachedReward } },
                    { typeof(CollisionEvent), new IRewardEventStrategy<CollisionEvent>[] { collisionPenalty } }
                };
                
                return new RewardStrategyRegistry(ctx.Container.Resolve<ILogger>(), rewardDict, rewardEventDict, rewardTypeDict);
            });
        }
    }
}
