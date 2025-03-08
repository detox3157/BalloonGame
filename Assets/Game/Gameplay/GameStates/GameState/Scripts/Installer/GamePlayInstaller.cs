using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace GameStates.GameState.Installer
{
    public class GamePlayInstaller : MonoInstaller
    {
        [SerializeField] private Volume _postProcessVolume;

        public override void InstallBindings()
        {
            BindServices();
            BindControllers();
        }

        private void BindServices()
        {
            
        }

        private void BindControllers()
        {
            
        }
    }
}