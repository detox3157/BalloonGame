using UnityEngine;

namespace GameStates.GameState.Mvc.Balloon
{
    [CreateAssetMenu(fileName = "BalloonsConfiguration", menuName = "Game/BalloonsConfiguration")]
    public class BalloonsConfiguration : ScriptableObject
    {
        public int PopScore = 5;
        public Color[] BalloonsColorPalette;
    }
}
