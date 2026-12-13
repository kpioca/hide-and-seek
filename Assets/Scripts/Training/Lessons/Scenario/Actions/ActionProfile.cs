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
        /// 
        /// </summary>
        /// <param name="mask"></param>
        /// <typeparam name="BranchesEnum">Перечисление для веток</typeparam>
        public void WriteMask<BranchesEnum>(IDiscreteActionMask mask) where BranchesEnum : Enum
        {
            // В маске для всех веток должен быть активен хотя бы 1 индекс
            foreach (var branch in Enum.GetValues(typeof(BranchesEnum)))
            {
                mask.SetActionEnabled((int)branch, 0, true);
                foreach (var actionEnum in _discreteActions)
                    foreach (var action in Enum.GetValues(actionEnum.EnumType))
                        mask.SetActionEnabled((int)branch, (int)action, true);
            }
        }
    }
}