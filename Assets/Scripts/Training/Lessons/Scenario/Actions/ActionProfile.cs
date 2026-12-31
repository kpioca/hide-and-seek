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
    /// <summary>
    /// Список доступных в сценарии действий, задается через маску
    /// </summary>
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
            if (mask == null)
                throw new ArgumentNullException(nameof(mask));

            // Первый сценарий использует одну дискретную ветку взаимодействия:
            // 0 = None, 1 = Grab, 2 = Ability. Активный профиль может разрешить
            // дополнительные действия; None всегда обязан остаться доступным.
            const int branch = 0;
            // Ветка содержит три действия: None (0), Grab (1), Ability (2).
            // По умолчанию неактивное действие должно быть запрещено, а не
            // оставлено включённым: маска ML-Agents стартует со всех разрешённых.
            const int actionCount = 3;
            bool[] enabled = new bool[actionCount];
            enabled[0] = true;

            if (_discreteActions != null)
            {
                foreach (var actionEnum in _discreteActions)
                {
                    if (actionEnum == null || !actionEnum.IsValid)
                        continue;

                    foreach (var action in Enum.GetValues(actionEnum.EnumType))
                    {
                        int index = Convert.ToInt32(action);
                        if (index >= 0 && index < actionCount)
                            enabled[index] = true;
                    }
                }
            }

            for (int action = 0; action < actionCount; action++)
                mask.SetActionEnabled(branch, action, enabled[action]);
        }
    }
}
