using Agents.Facade;
using UnityEngine;

namespace Agents.Agents
{
    public interface IAgentView
    {
        public LayerMask GrabLayer { get; }
        public EntityFacade Facade { get; }
    }
}