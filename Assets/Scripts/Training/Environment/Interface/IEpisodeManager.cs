namespace Training.Environment.Interface
{
    public interface IEpisodeManager
    {
        void BeginEpisode();
        void HidersWon();
        void SeekersWon();
        void TimeExpired();
    }
}