namespace Training.Lessons.Scenario.Interface
{
    public interface IAgentState: IReadOnlyAgentState
    {
        /// <summary>
        /// Сбрасывает состояние агента перед новым эпизодом.
        /// </summary>
        void Reset();

        /// <summary>
        /// Отмечает, что агент достиг цели сценария. Повторный вызов не увеличивает счётчик.
        /// </summary>
        void MarkTargetReached();

        /// <summary>
        /// Отмечает, что агент пойман и больше не участвует в эпизоде.
        /// </summary>
        void MarkCaught();
    }
}
