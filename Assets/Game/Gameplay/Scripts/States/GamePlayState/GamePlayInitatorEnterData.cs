
using Core.Initiator.Base;

namespace Gameplay.GamePlayState
{
    public class GamePlayInitatorEnterData : IInitiatorEnterData
    {
        public int LevelNumberToEnter;

        public GamePlayInitatorEnterData(int levelNumberToEnter)
        {
            LevelNumberToEnter = levelNumberToEnter;
        }
    }
}
