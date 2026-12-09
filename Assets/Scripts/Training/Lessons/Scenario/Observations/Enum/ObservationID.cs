namespace Training.Lessons.Scenario.Observations.Enum
{
    public enum ObservationID
    {
        /// <summary>
        /// Локальная скорость по X
        /// </summary>
        LocalSpeedX,
        /// <summary>
        /// Локальная скорость по Z
        /// </summary>
        LocalSpeedZ,
        /// <summary>
        /// Количество живых союзников
        /// </summary>
        AmountAliveAllies,
        /// <summary>
        /// Количество живых оппонентов
        /// </summary>
        AmountAliveEnemies,
        /// <summary>
        /// Есть ли конкретная цель с позицией?
        /// </summary>
        HasActiveTarget,
        /// <summary>
        /// Тип цели (навигация, оппонент, интерактивный объект и т.д)
        /// </summary>
        TargetType,
        /// <summary>
        /// Позиция цели относительно агента
        /// </summary>
        TargetRelativePosition,
        /// <summary>
        /// Оставшееся время игры
        /// </summary>
        RemainingTime
    }
}