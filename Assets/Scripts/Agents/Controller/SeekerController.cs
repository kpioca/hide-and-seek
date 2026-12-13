using Agents.Agents;
using Agents.Model.Interface;
using Training.Lessons.Scenario.Observations.Interface;

namespace Agents.Controller
{
    public class SeekerController: AgentController
    {
        public SeekerController(IAgentModel model, IAgentView view, IObservationCollector observationCollector) : base(model, view, observationCollector)
        {
        }
    }
}