using Core.MVC.LoadingScreen;
using Core.Services;
using Core.Services.CommandFactory;
using Core.Services.Logger;
using Core.Services.SceneService;
using Core.Services.StateMachineService;
using Core.Services.UpdateService;
using UnityEngine;
using Zenject;

namespace Core.Installer
{
    public class CoreInstaller : MonoInstaller
    {
        [SerializeField] private UpdateSubscriptionService _updateSubscriptionService;
        [SerializeField] private LoadingScreenView _loadingScreenView;

        public override void InstallBindings()
        {
            
            Container.BindInterfacesTo<UnityLogger>().AsSingle().NonLazy();
            Container.BindInterfacesTo<SceneLoaderService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<StateMachineService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<UpdateSubscriptionService>().FromInstance(_updateSubscriptionService).AsSingle().NonLazy();
            Container.BindInterfacesTo<SceneInitiatorsService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<LoadingScreenController>().AsSingle().WithArguments(_loadingScreenView).NonLazy();
            Container.BindInterfacesTo<CommandFactory>().AsSingle().CopyIntoAllSubContainers().NonLazy();
        }
    }
}
