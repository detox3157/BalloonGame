using Core.Helpers.Pools;
using Zenject;

namespace GameStates.GameState.Mvc.ScoreFX
{
    public class ScoreGainedFXPool : PrefabsPool<ScoreGainedFXView>
    {
        public ScoreGainedFXPool(PoolData poolData, DiContainer diContainer, ScoreGainedFXView scoreGainedFXViewPrefab) : base(poolData, diContainer, scoreGainedFXViewPrefab)
        {
        }

        protected override string ParentGameObjectName => "ScoreGainedFXParent";
    }
}
