using Agents.Actions.Enum;
using Agents.Actions.Interface;
using Agents.Agents;
using Agents.Model.Interface;
using Training.Lessons.Actions;
using Training.Lessons.Rewards.Interface;
using Training.Lessons.Scenario.Observations.Interface;

namespace Agents.Controller
{
    public class SeekerController: AgentController
    {
        public SeekerController(IAgentModel model, IAgentView view) : base(model, view)
        {
        }
        
    }
}