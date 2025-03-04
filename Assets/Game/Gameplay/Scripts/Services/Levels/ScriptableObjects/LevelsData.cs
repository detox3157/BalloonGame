using UnityEngine;

namespace Gameplay.Services.Levels.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Levels", menuName = "Gameplay/Levels/Levels")]
    public class LevelsData : ScriptableObject
    {
        public LevelData[] LevelsByOrder;
    }
}
