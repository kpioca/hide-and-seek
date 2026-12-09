using System;
using System.Collections.Generic;
using Agents.Actions.Enum;
using Unity.MLAgents.Actuators;

namespace Training.Lessons.Actions
{
    public sealed class ActionProfile
    {
        public readonly IReadOnlyDictionary<int, IReadOnlyList<int>> _discreteActions;

        public void WriteMask<TEnum>(IDiscreteActionMask mask) where TEnum:Enum
        {
            // В маске для всех веток должен быть активен хотя бы 1 индекс
            foreach (var action in Enum.GetValues(typeof(TEnum)))
                mask.SetActionEnabled((int)action, 0, true);
                
            foreach (var action in _discreteActions)
                foreach (var actionIndex in action.Value)
                    mask.SetActionEnabled(action.Key, actionIndex, true);
        }
    }
}