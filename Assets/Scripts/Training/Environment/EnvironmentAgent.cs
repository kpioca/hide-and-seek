using Unity.MLAgents;
using Zenject;

namespace Training.Environment
{
    public sealed class EnvironmentAgent: Agent
    {
        [Inject] private EpisodeManager _episodeManager;

        public override void OnEpisodeBegin()
        {
            _episodeManager.BeginEpisode();
        }
    }
}