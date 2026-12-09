using System;
using UnityEngine;

namespace Agents.Facade
{
    public class EntityReference
    {
        public Guid ID { get; }
        public EntityFacade Facade { get; }
        
        public EntityReference(EntityFacade entityFacade)
        {
            ID = Guid.NewGuid();
            Facade = entityFacade;
        }
    }
}