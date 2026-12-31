using System;
using System.Collections.Generic;
using Agents;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Enum;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace Training.Lessons.Scenario.Observations.Providers
{
    /// <summary>
    /// Сбор наблюдений, которые связаны напрямую с самим агентом.
    /// </summary>
    public sealed class SelfObservationProvider: IObservationProvider
    {
        private readonly AgentView _agent;
        private readonly HashSet<ObservationID> _activeObservations = new();
        
        public SelfObservationProvider(AgentView agent)
        {
            _agent = agent ?? throw new ArgumentNullException(nameof(agent));
        }
        
        public void ApplyProfile(ObservationProfile profile)
        {
            _activeObservations.Clear();
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));

            foreach (var observation in profile.Observations)
                _activeObservations.Add(observation);
        }

        public void AddObservationsToSensor(VectorSensor sensor)
        {
            Vector3 localVelocity = _agent != null ? _agent.LocalVelocity : Vector3.zero;

            sensor.AddObservation(_activeObservations.Contains(ObservationID.LocalSpeedX) ? localVelocity.x : 0f);
            sensor.AddObservation(_activeObservations.Contains(ObservationID.LocalSpeedZ) ? localVelocity.z : 0f);
        }
    }
}
