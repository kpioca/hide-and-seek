using Agents.Agents;
using Agents.Facade;
using UnityEngine;

namespace Agents
{
    public class HiderView: MonoBehaviour, IHiderView
    {
        public EntityFacade Facade { get; private set; }
    }
}