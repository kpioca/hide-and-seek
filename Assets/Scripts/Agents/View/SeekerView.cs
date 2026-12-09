using Agents.Agents;
using Agents.Facade;
using UnityEngine;

namespace Agents
{
    public class SeekerView: MonoBehaviour, ISeekerView
    {
        public EntityFacade Facade { get; private set; }
    }
}