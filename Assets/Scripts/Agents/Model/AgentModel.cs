using System.Collections.Generic;
using Agents.Model.Interface;
using Agents.Scriptable_Objects;
using Assets.Scripts.Gameplay.Characteristics;
using Gameplay.Characteristics;
using UniRx;

public class AgentModel: IAgentModel
{
    #region Stats

    private Dictionary<StatTypeNum, StatNum> _statsNum = new();
    private Dictionary<StatTypeNum, StatPermanentNum> _statsPermanentNum = new();

    public IReadOnlyReactiveProperty<float> Speed => _statsNum[StatTypeNum.speedMovement].ValueReactive;
    public IReadOnlyReactiveProperty<float> MaxSpeed => _statsPermanentNum[StatTypeNum.maxSpeedMovement].ValueReactive;
    public IReadOnlyReactiveProperty<float> RemainingUsesAbility => _statsNum[StatTypeNum.remainingUsesAbility].ValueReactive;
    public IReadOnlyReactiveProperty<float> MaxUsesAbility => _statsPermanentNum[StatTypeNum.amountUsesAbility].ValueReactive;
    public IReadOnlyReactiveProperty<float> TimeAbilityExecution => _statsPermanentNum[StatTypeNum.timeAbilityExecution].ValueReactive;
    
    #endregion
    
    public AgentModel(AgentConfig config)
    {
        InitializeStats(config);
    }
    
    private void InitializeStats(AgentConfig config)
    {
        _statsPermanentNum[StatTypeNum.maxSpeedMovement] = 
            new StatPermanentNum(config.MaxSpeedMovement, StatTypeNum.maxSpeedMovement);
        _statsNum[StatTypeNum.speedMovement] = 
            new StatNum(0, StatTypeNum.speedMovement, _statsPermanentNum[StatTypeNum.maxSpeedMovement]);
        _statsPermanentNum[StatTypeNum.amountUsesAbility] = 
            new StatPermanentNum(config.AmountUsesAbility, StatTypeNum.amountUsesAbility);
        _statsNum[StatTypeNum.remainingUsesAbility] = 
            new StatNum(
            _statsPermanentNum[StatTypeNum.amountUsesAbility].Value, StatTypeNum.remainingUsesAbility,
            _statsPermanentNum[StatTypeNum.amountUsesAbility]);
        _statsPermanentNum[StatTypeNum.timeAbilityExecution] =
            new StatPermanentNum(config.TimeAbilityExecution, StatTypeNum.timeAbilityExecution);
    }
    
}
