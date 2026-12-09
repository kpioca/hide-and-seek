using Training.Lessons.Scenario.Interface;

namespace Training.Environment.Interface
{
    public interface IEnvironmentController
    {
        void BeginEpisode(IScenario scenario);
        void EndEpisode();
    }
}