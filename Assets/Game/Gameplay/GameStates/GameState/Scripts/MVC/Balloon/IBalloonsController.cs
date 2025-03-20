namespace GameStates.GameState.Mvc.Balloon
{
    public interface IBalloonsController
    {
        int BalloonPopScore { get; }
        void SetupBalloons(BalloonView[] balloonViews);
    }
}