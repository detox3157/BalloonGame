using UnityEngine;

namespace GameStates.GameState.Mvc.ScoreFX
{
    public interface IScoreFXController
    {
        void InitEntryPoint();
        void ShowArrowJumpBurstFX(Vector3 positon, int scoreGained);
    }
}