using System;
using Agents.Agents;
using Settings;
using UnityEngine;
using Zenject;

namespace Agents
{
    public class AgentGrabSystem: IAgentGrabSystem
    {
        [Inject] private readonly IAgentView _view;
        [Inject] private readonly AgentSettings _agentSettings;
        
        private float _grabRange = 1.5f;
        
        private InteractableObject _grabbedObj;
        
        public bool TryGrab()
        {
            if (_grabbedObj != null) return false;
            RaycastHit hit;
            if (Physics.Raycast(_view.Facade.Transform.position, _view.Facade.Transform.forward, out hit, _grabRange, _agentSettings.GrabLayer) &&
                hit.collider.TryGetComponent(out InteractableObject interactable))
            {
                if (interactable.StartMove(_view))
                {
                    _grabbedObj = interactable;
                    return true;
                }
            }
            return false;
        }

        public void Release()
        {
            if (_grabbedObj != null && _grabbedObj.StopMove())
                _grabbedObj = null;
        }

        #region Subscribe Methods
        #endregion

        #region Event Handlers

        #endregion
    }
}