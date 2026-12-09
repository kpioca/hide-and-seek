namespace Training.Lessons.Scenario.Termination_Conditions.Interface
{
    /// <summary>
    /// Проверяет условие окончания сценария
    /// </summary>
    public interface IScenarioTerminationCondition
    {
        bool IsCompleted(ScenarioContext context);
    }
}