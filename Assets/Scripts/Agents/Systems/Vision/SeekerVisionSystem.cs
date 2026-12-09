using Agents;
using Agents.Systems.Vision;
using UnityEngine;

public class SeekerVisionSystem : AgentVisionSystem
{
    private void Update()
    {
        Raycast<HiderView>();
    }
}
