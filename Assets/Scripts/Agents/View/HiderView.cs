using Agents.Actions.Enum;
using Agents.Agents;
using Agents.Facade;
using Unity.MLAgents.Actuators;
using UnityEngine;

namespace Agents
{
    public class HiderView: AgentView, IHiderView
    {
        public override void WriteDiscreteActionMask(IDiscreteActionMask actionMask)
        {
            _scenarioContext.ActionProfile?.WriteMask(actionMask);
        }
    }
}
