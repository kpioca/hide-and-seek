using System;
using Agents.Agents;
using Training.Lessons.Rewards.Positive_Rewards.Events;
using Training.Lessons.Scenario;
using Training.Lessons.Scenario.Interface;
using UnityEngine;
using Zenject;

namespace Agents.Triggers
{
    public sealed class SeekerCatchTrigger: MonoBehaviour, ICatchTrigger
    {
        [Inject] private IReadOnlyScenarioContext _context;
        
        public event Action<TargetReachedEvent> TargetReached;
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.TryGetComponent(out HiderView hiderAgent))
            {
                hiderAgent.Facade.State.MarkCaught();

                var seeker = GetComponentInParent<AgentView>();
                Guid agentId = seeker != null ? seeker.Facade.State.ID : Guid.Empty;
                TargetReached?.Invoke(new TargetReachedEvent(agentId, Time.time - _context.TimeStart));
            }
        }
    }
}
