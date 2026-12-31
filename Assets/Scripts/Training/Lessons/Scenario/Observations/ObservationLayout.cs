namespace Training.Lessons.Scenario.Observations
{
    /// <summary>
    /// Постоянная раскладка векторного сенсора. Провайдеры всегда пишут свои блоки
    /// целиком, подставляя нули для выключенных профилем признаков.
    /// </summary>
    public static class ObservationLayout
    {
        public const int SelfBlockSize = 2;      // LocalSpeedX, LocalSpeedZ
        public const int TargetBlockSize = 4;    // HasActiveTarget, TargetType, TargetRelativePosition (X, Z)
        public const int TeamBlockSize = 2;      // AmountAliveAllies, AmountAliveEnemies
        public const int TimeBlockSize = 1;      // RemainingTime
        public const int TotalVectorObservationSize =
            SelfBlockSize + TargetBlockSize + TeamBlockSize + TimeBlockSize;
    }
}
