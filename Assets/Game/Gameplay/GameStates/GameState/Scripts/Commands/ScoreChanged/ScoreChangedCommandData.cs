namespace GameStates.GameState.Commands.ScoreChanged
{
    public class ScoreChangedCommandData
    {
        public float ScoreAdded;

        public ScoreChangedCommandData(float scoreAdded)
        {
            ScoreAdded = scoreAdded;
        }
    }
}
