using System;
using System.Collections.Generic;
using System.Linq;
using Training.Lessons.Scenario.Interface;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Enum;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations.Providers
{
    /// <summary>
    /// Количество живых союзников и оппонентов для текущего агента.
    /// </summary>
    public sealed class TeamObservationProvider : IObservationProvider
    {
        private readonly IReadOnlyScenarioContext _context;
        private readonly IAgentState _self;
        private readonly HashSet<ObservationID> _activeObservations = new();

        public TeamObservationProvider(IReadOnlyScenarioContext context, IAgentState self)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _self = self ?? throw new ArgumentNullException(nameof(self));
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
            var agents = _context.Agents;
            int allies = agents.Count(agent => agent.IsAlive && agent.Team == _self.Team);
            int enemies = agents.Count(agent => agent.IsAlive && agent.Team != _self.Team);

            sensor.AddObservation(
                _activeObservations.Contains(ObservationID.AmountAliveAllies) ? allies : 0f);
            sensor.AddObservation(
                _activeObservations.Contains(ObservationID.AmountAliveEnemies) ? enemies : 0f);
        }

    }
}
