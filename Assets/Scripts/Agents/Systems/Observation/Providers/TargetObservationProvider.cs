using System;
using System.Collections.Generic;
using Agents;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Enum;
using Unity.MLAgents.Sensors;
using UnityEngine;

namespace Training.Lessons.Scenario.Observations.Providers
{
    /// <summary>
    /// Наблюдения об активной цели сценария в локальной системе координат агента.
    /// </summary>
    public sealed class TargetObservationProvider : IObservationProvider
    {
        private readonly AgentView _agent;
        private readonly IReadOnlyScenarioContext _context;
        private readonly HashSet<ObservationID> _activeObservations = new();

        public TargetObservationProvider(AgentView agent, IReadOnlyScenarioContext context)
        {
            _agent = agent ?? throw new ArgumentNullException(nameof(agent));
            _context = context ?? throw new ArgumentNullException(nameof(context));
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
            bool hasTarget = _context.HasActiveTarget;
            sensor.AddObservation(_activeObservations.Contains(ObservationID.HasActiveTarget) && hasTarget ? 1f : 0f);
            sensor.AddObservation(
                _activeObservations.Contains(ObservationID.TargetType) && hasTarget
                    ? (float)ScenarioTargetType.Navigation
                    : 0f);

            Vector3 localTargetPosition = Vector3.zero;
            if (hasTarget)
            {
                Vector3 worldDelta = _context.ActiveTargetPosition - _agent.transform.position;
                localTargetPosition = _agent.transform.InverseTransformDirection(worldDelta);
            }

            bool usePosition = _activeObservations.Contains(ObservationID.TargetRelativePosition) && hasTarget;
            sensor.AddObservation(usePosition ? localTargetPosition.x : 0f);
            sensor.AddObservation(usePosition ? localTargetPosition.z : 0f);
        }
    }
}
