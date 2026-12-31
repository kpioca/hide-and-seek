using System;
using UnityEngine;

namespace Training.Environment.Interface
{
    public interface IEpisodeManager
    {
        void BeginEpisode();
        void HidersWon();
        void SeekersWon();
        void TimeExpired();
        bool TryCompleteByAgent(Guid agentId, Vector3 position);
    }
}
