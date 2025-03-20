namespace GameStates.GameState.Mvc.Bubble
{
    public interface IBubblesController
    {
        int BubblesPopScore { get; }
        void SetupBubbles(BubblesView[] bubbles);
    }
}