using System;
using System.Collections.Generic;
using Training.Lessons.Scenario.Observations.Enum;
using UnityEngine;

namespace Training.Lessons.Scenario.Observations.Data
{
    [Serializable]
    public sealed class ObservationProfile
    {
        [SerializeField] private List<ObservationID> _observations;
        public IReadOnlyList<ObservationID> Observations => _observations;
        
        public ObservationProfile(List<ObservationID> observations)
        {
            _observations = observations;
        }   
    }
}