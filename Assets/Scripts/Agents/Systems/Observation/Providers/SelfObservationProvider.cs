using System;
using System.Collections.Generic;
using System.Linq;
using Agents;
using Training.Lessons.Scenario.Observations.Data;
using Training.Lessons.Scenario.Observations.Enum;
using Unity.MLAgents.Sensors;

namespace Training.Lessons.Scenario.Observations.Providers
{
    /// <summary>
    /// Сбор наблюдений, которые связаны напрямую с самим агентом
    /// </summary>
    public sealed class SelfObservationProvider: IObservationProvider
    {
        private readonly AgentView _agent;

        private List<ObservationID> _allObservations = new()
        {
            ObservationID.LocalSpeedX, ObservationID.LocalSpeedZ
        };
        
        private List<ObservationID> _activeObservations;
        
        public SelfObservationProvider(AgentView agent)
        {
            if(agent == null)
                throw new ArgumentNullException(nameof(agent));
            _agent = agent;
        }
        

        public void ApplyProfile(ObservationProfile profile)
        {
            if (profile.Observations == null)
                throw new NullReferenceException("Observation profile is null");
         
            _activeObservations = new();
                        
            foreach (var observation in _allObservations)
                if(profile.Observations.Contains(observation))
                    _activeObservations.Add(observation);
        }

        public void AddObservationsToSensor(VectorSensor sensor)
        {
            if(_activeObservations == null) return;
            
            foreach (var observation in _activeObservations)
            {
                sensor.AddObservation(GetObservation(observation, _agent));
            }
        }

        private float GetObservation(ObservationID observation, AgentView agent)
        {
            switch (observation)
            {
                case ObservationID.LocalSpeedX:
                    return agent.Rigidbody.linearVelocity.x;
                case ObservationID.LocalSpeedZ:
                    return agent.Rigidbody.linearVelocity.z;
                default:
                    return 0;
            }
        }
    }
}