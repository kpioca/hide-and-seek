namespace Training.Generation.Corridor_Generator.Strategy.AStar
{
    public readonly struct AStarSettings
    {
        /// <summary>
        /// Величина расширения области поиска со всех сторон от начальной области
        /// </summary>
        public int SearchAreaIncrease { get; }
        public readonly int TurnPenalty;

        public AStarSettings(
            int searchAreaIncrease,
            int turnPenalty)
        {
            SearchAreaIncrease = searchAreaIncrease;
            TurnPenalty = turnPenalty;
        }
    }
}