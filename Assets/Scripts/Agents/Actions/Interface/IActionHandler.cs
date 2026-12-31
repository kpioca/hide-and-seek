
using Agents.Actions.Enum;

namespace Agents.Actions.Interface
{
    public interface IActionHandler
    {
        void Execute(AgentAction action);
        void Stop();
    }
}
