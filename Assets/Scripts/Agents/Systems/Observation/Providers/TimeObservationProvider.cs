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
    /// Нормированное оставшееся время эпизода в диапазоне [0, 1].
    /// </summary>
    public sealed class TimeObservationProvider : IObservationProvider
    {
        private readonly IReadOnlyScenarioContext _context;
        private bool _active;

        public TimeObservationProvider(IReadOnlyScenarioContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void ApplyProfile(ObservationProfile profile)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));
            _active = profile.Observations.Contains(ObservationID.RemainingTime);
        }

        public void AddObservationsToSensor(VectorSensor sensor)
        {
            sensor.AddObservation(_active ? _context.RemainingTimeNormalized : 0f);
        }
    }
}
