using System;
using Agents.Interface;
using Unity.MLAgents;
using UnityEngine;

namespace Agents.Facade
{
    public class EntityFacade
    {
        public Guid ID { get; }
        public Transform Transform { get; }
        
        public Agent Agent { get; }
        public ICatchable Catchable { get; }
        
        public EntityFacade(Agent agent, ICatchable catchable, Transform transform)
        {
            ID = Guid.NewGuid();
            Agent = agent;
            Catchable = catchable;
            Transform = transform;
        }
    }
}