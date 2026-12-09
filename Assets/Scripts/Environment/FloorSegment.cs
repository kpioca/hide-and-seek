using UnityEngine;

public class FloorSegment : MonoBehaviour
{
    protected bool _isAchieved = false;

    private void OnEnable()
    {
        SubscribeToGameStart();
    }

    private void OnDisable()
    {
        UnSubscribeFromGameStart();
    }

    private void OnDestroy()
    {
        UnSubscribeFromGameStart();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<SeekerAgent> (out SeekerAgent agent))
        {
            agent.AddReward(typeof(FloorSegment), !_isAchieved);
            if (!_isAchieved)
            {
                //Debug.Log("Seeker achieved new floor segment");
                _isAchieved = true;
            }
        }
    }

    #region Subscribe Methods

    protected void SubscribeToGameStart()
    {
        UnSubscribeFromGameStart();
        AgentModel.GameStarted += OnGameStart;
    }

    protected void UnSubscribeFromGameStart()
    {
        AgentModel.GameStarted -= OnGameStart;
    }

    #endregion

    #region Event Handlers

    protected void OnGameStart()
    {
        _isAchieved = false;
    }

    #endregion
}
