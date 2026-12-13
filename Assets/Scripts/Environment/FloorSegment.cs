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
        
    }

    #region Subscribe Methods

    protected void SubscribeToGameStart()
    {
        UnSubscribeFromGameStart();
    }

    protected void UnSubscribeFromGameStart()
    {
    }

    #endregion

    #region Event Handlers

    protected void OnGameStart()
    {
        _isAchieved = false;
    }

    #endregion
}
