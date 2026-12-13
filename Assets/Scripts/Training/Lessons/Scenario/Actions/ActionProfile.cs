using System;
using System.Collections.Generic;
using System.Linq;
using Agents.Actions.Enum;
using Assets.Scripts.EnumTypeSelector;
using JetBrains.Annotations;
using Unity.MLAgents.Actuators;
using UnityEngine;

namespace Training.Lessons.Actions
{
    [Serializable]
    public sealed class ActionProfile
    {
        [SerializeField] private EnumTypeSelector[] _discreteActions;
        
        /// <summary>
        /// Ограничивает действия только выбранными
        /// </summary>
        /// <param name="mask"></param>
        public void WriteMask(IDiscreteActionMask mask)
        {
            // В маске для всех веток должен быть активен хотя бы 1 индекс
            foreach (var branch in Enum.GetValues(typeof(ActionDiscrete.ID)))
            {
                mask.SetActionEnabled((int)branch, 0, true);
                foreach (var actionEnum in _discreteActions)
                    foreach (var action in Enum.GetValues(actionEnum.EnumType))
                        mask.SetActionEnabled((int)branch, (int)action, true);
            }
        }
    }
}