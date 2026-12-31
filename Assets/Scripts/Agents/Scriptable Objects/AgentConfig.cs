using UnityEngine;

namespace Agents.Scriptable_Objects
{
    [CreateAssetMenu(fileName = "AgentConfig", menuName = "HideAndSeek/New AgentConfig")]
    public class AgentConfig: ScriptableObject
    {
        [field: SerializeField] public float MaxSpeedMovement { get; private set; }
        [field: SerializeField] public float RotationSpeedDegrees { get; private set; } = 180f;
        [field: SerializeField] public int AmountUsesAbility { get; private set; }
        [field: SerializeField] public float TimeAbilityExecution { get; private set; }
    }
}
