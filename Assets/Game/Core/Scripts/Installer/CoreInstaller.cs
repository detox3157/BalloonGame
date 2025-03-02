using Core.Audio;
using Core.MVC.LoadingScreen;
using Core.MVC.UICamera;
using Core.MVC.WorldCamera;
using Core.Services;
using Core.Services.AddressablesLoader;
using Core.Services.AudioService;
using Core.Services.CommandFactory;
using Core.Services.DataPersistence;
using Core.Services.Logger;
using Core.Services.ResourcesLoaderService;
using Core.Services.SceneService;
using Core.Services.Serializers.Serializer;
using Core.Services.StateMachineService;
using Core.Services.UpdateService;
using UnityEngine;
using Zenject;

namespace Core.Installer
{
    public class CoreInstaller : MonoInstaller
    {
        [SerializeField] private CoreAudioClipsScriptableObject _coreAudioClipsScriptableObject;
        [SerializeField] private UpdateSubscriptionService _updateSubscriptionService;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private LoadingScreenView _loadingScreenView;
        [SerializeField] private UICameraView _uiCameraView;
        [SerializeField] private WorldCameraView _worldCameraView;

        public override void InstallBindings()
        {
            Container.BindInterfacesTo<UnityLogger>().AsSingle().NonLazy();
            Container.BindInterfacesTo<SceneLoaderService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<AddressablesLoaderService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<ResourcesLoaderService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<StateMachineService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<UpdateSubscriptionService>().FromInstance(_updateSubscriptionService).AsSingle().NonLazy();
            Container.BindInterfacesTo<AudioService>().FromInstance(_audioService).AsSingle().NonLazy();
            Container.BindInterfacesTo<SerializerService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<PlayerPrefsDataPersistence>().AsSingle().NonLazy();
            Container.BindInterfacesTo<SceneInitiatorsService>().AsSingle().NonLazy();
            Container.BindInterfacesTo<CommandFactory>().AsSingle().CopyIntoAllSubContainers().NonLazy();
            Container.BindInterfacesTo<LoadingScreenController>().AsSingle().WithArguments(_loadingScreenView).NonLazy();
            Container.BindInterfacesTo<UICameraController>().AsSingle().WithArguments(_uiCameraView).NonLazy();
            Container.BindInterfacesTo<WorldCameraController>().AsSingle().WithArguments(_worldCameraView).NonLazy();
            Container.Bind<CoreAudioClipsScriptableObject>().FromScriptableObject(_coreAudioClipsScriptableObject).AsSingle().NonLazy();
            Container.Bind<GameInputActions>().AsSingle().NonLazy();
        }
    }
}
