using Agents.Actions.Enum;
using Agents.Agents;
using Agents.Facade;
using Unity.MLAgents.Actuators;
using UnityEngine;

namespace Agents
{
    public class SeekerView: AgentView, ISeekerView
    {
        /// <summary>
        /// Ручное управление для отладки без модели и внешнего тренера:
        /// WASD/стрелки — движение, Q/E — поворот. При обучении используется политика ML-Agents.
        /// </summary>
        public override void Heuristic(in ActionBuffers actionsOut)
        {
            var continuous = actionsOut.ContinuousActions;
            float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) -
                      (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
            float z = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) -
                      (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
            float turn = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);

            continuous[0] = x;
            continuous[1] = z;
            continuous[2] = turn;
            continuous[3] = Mathf.Abs(x) + Mathf.Abs(z) > 0f ? 1f : 0f;

            var discrete = actionsOut.DiscreteActions;
            if (discrete.Length > 0)
                discrete[0] = 0;
        }

        public override void OnEpisodeBegin()
        {
            base.OnEpisodeBegin();
            _episodeManager.BeginEpisode();
        }

        public override void WriteDiscreteActionMask(IDiscreteActionMask actionMask)
        {
            _scenarioContext.ActionProfile?.WriteMask(actionMask);
        }
    }
}
