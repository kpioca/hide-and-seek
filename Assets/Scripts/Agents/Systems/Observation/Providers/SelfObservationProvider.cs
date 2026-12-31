using System;
using System.Collections.Generic;
using Agents;
using Agents.Model.Interface;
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
        private readonly IAgentModel _model;
        private readonly HashSet<ObservationID> _activeObservations = new();
        
        public SelfObservationProvider(AgentView agent, IAgentModel model)
        {
            _agent = agent ?? throw new ArgumentNullException(nameof(agent));
            _model = model ?? throw new ArgumentNullException(nameof(model));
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
            float maxSpeed = _model.MaxSpeed.Value;
            Vector3 normalizedVelocity = maxSpeed > 0f
                ? Vector3.ClampMagnitude(localVelocity / maxSpeed, 1f)
                : Vector3.zero;

            sensor.AddObservation(
                _activeObservations.Contains(ObservationID.LocalSpeedX) ? normalizedVelocity.x : 0f);
            sensor.AddObservation(
                _activeObservations.Contains(ObservationID.LocalSpeedZ) ? normalizedVelocity.z : 0f);
        }
    }
}
