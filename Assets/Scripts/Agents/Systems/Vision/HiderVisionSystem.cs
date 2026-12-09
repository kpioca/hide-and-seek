using Agents;
using Agents.Systems.Vision;
using UnityEngine;
using Zenject;

public class HiderVisionSystem : AgentVisionSystem
{
    private void Update()
    {
        Raycast<SeekerView>();
    }
}
