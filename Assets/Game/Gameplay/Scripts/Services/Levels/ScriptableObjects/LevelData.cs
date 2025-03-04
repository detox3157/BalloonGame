using UnityEngine;

namespace Gameplay.Services.Levels.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Level", menuName = "Gameplay/Levels/Level")]
    public class LevelData : ScriptableObject
    {
        public int ScoreGoal = 100;
        public string TrackAddress;
    }
}