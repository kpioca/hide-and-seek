using System;
using Agents.Agents;
using Training.Lessons.Rewards.Positive_Rewards.Events;
using Training.Lessons.Scenario;
using UnityEngine;
using Zenject;

namespace Agents.Triggers
{
    public sealed class SeekerCatchTrigger: MonoBehaviour, ICatchTrigger
    {
        [Inject] private ScenarioContext _context;
        
        public event Action<TargetReachedEvent> TargetReached;
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.TryGetComponent(out HiderView hiderAgent))
            {
                hiderAgent.Facade.Catchable.GetCaught();
                TargetReached?.Invoke(new TargetReachedEvent(Time.time - _context.TimeStartEpisode));
            }
        }
    }
}