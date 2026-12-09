namespace Training.Lessons.Scenario.Termination.Interface
{
    /// <summary>
    /// Высчитывает результат сценария в зависимости от контекста (расчет должен вызываться после конца сценария)
    /// </summary>
    public interface IScenarioResultEvaluator
    {
        ScenarioResult Evaluate(ScenarioContext context);
    }
}