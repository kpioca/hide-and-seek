using System;
using System.Collections.Generic;
using Training.Lessons.Scenario.Observations.Enum;
using UnityEngine;

namespace Training.Lessons.Scenario.Observations.Data
{
    /// <summary>
    /// Набор ID использующихся на данный момент наблюдений
    /// </summary>
    [Serializable]
    public sealed class ObservationProfile
    {
        [SerializeField] private List<ObservationID> _observations = new();
        public IReadOnlyList<ObservationID> Observations =>
            _observations ??= new List<ObservationID>();
        
        public ObservationProfile(List<ObservationID> observations)
        {
            _observations = observations;
        }   
    }
}
