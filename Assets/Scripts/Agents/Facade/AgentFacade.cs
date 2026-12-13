using System;
using Agents.Controller.Interface;
using Agents.Enum;
using Agents.Interface;
using Training.Lessons.Actions;
using Training.Lessons.Rewards;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Interface;
using Unity.MLAgents;
using UnityEngine;

namespace Agents.Facade
{
    public class AgentFacade: IAgentState
    {
        public Guid ID { get; }
        public Team Team { get; }
        public bool IsAlive { get; set; }
        public bool IsTargetReached { get; set; }
        public int AmountReachedTargets { get; set; }
        
        public Transform Transform { get; }
        
        public Agent Agent { get; }
        public ICatchable Catchable { get; }
        
        private IObservationCollector _observationCollector;
        private IAgentController _agentController;
        
        public AgentFacade(Agent agent, ICatchable catchable, IObservationCollector observationCollector,
            Transform transform)
        {
            ID = Guid.NewGuid();
            Agent = agent;
            Catchable = catchable;
            _observationCollector = observationCollector;
            
            Transform = transform;
        }

        public void ApplyObservationProfile(ObservationProfile profile)
        {
            if(_observationCollector == null) throw new NullReferenceException(nameof(_observationCollector));
            
            _observationCollector.ApplyProfile(profile);
        }

        public void ApplyRewardProfile(RewardProfile profile)
        {
            
        }

        public void SetReward(float reward)
        {
            Agent.SetReward(reward);
        }
        public void AddReward(float increment)
        {
            Agent.AddReward(increment);
        }
    }
}