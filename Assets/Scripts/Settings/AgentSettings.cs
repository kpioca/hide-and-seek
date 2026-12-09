using UnityEngine;

namespace Settings
{
    [CreateAssetMenu(fileName = "AgentSettings", menuName = "HideAndSeek/Settings/New AgentSettings")]
    public class AgentSettings: ScriptableObject
    {
        [Header("Interaction Settings")]
        [field: SerializeField] public LayerMask GrabLayer { get; set; }
    }
}