namespace Agents
{
    public interface IAgentGrabSystem
    {
        bool TryGrab();
        void Release();
    }
}