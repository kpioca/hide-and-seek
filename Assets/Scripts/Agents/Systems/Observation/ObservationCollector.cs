using System;
using System.Collections.Generic;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Interface;
using Training.Lessons.Scenario.Observations.Providers;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations
{
    public class ObservationCollector: IObservationCollector
    {
        private readonly IEnumerable<IObservationProvider> _observationProviders;

        public ObservationCollector(IEnumerable<IObservationProvider> observationProviders)
        {
            _observationProviders = observationProviders;
        }

        public void ApplyProfile(ObservationProfile profile)
        {
            if(_observationProviders == null) throw new NullReferenceException(nameof(_observationProviders));
            
            foreach (var provider in _observationProviders)
                provider.ApplyProfile(profile);
        }

        public void AddObservations(VectorSensor sensor)
        {
            if(_observationProviders == null) throw new NullReferenceException(nameof(_observationProviders));
            
            foreach (var provider in _observationProviders)
                provider.AddObservationsToSensor(sensor);
        }
    }
}