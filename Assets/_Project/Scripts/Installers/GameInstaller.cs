using MiniITTest.Area;
using MiniITTest.Interfaces;
using MiniITTest.Items;
using MiniITTest.Other;
using MiniITTest.Services;
using MiniITTest.UI;
using MiniITTest.UI.Presenters;
using UnityEngine;
using Zenject;

namespace MiniITTest.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private UIHub _uiHub;
        [SerializeField] private Transform _itemsParent;
        
        public override void InstallBindings()
        {
            BindCamera();
            BindUI();
            BindContainerFactory();
            BindUserInput();
            BindAreaCreator();
            BindGridGenerator();
            BindInputRayCaster();
            BindItemsUnifier();
            BindItemTaker();
            BindAreaItemsFiller();
            BindItemsService();
            BindAudioService();
            BindPresenters();
            BindGameEntryPoint();
        }

        private void BindCamera()
        {
            Container
                .BindInstance(_camera)
                .AsSingle();
        }

        private void BindUI()
        {
            var ui = Container.InstantiatePrefabForComponent<UIHub>(_uiHub);
            
            Container
                .BindInstance(ui)
                .AsSingle();
        }

        private void BindContainerFactory()
        {
            Container
                .Bind<IObjectFactory>()
                .To<ContainerFactory>()
                .AsSingle();
        }

        private void BindUserInput()
        {
            Container
                .Bind<UserInput>()
                .AsSingle();
        }

        private void BindAreaCreator()
        {
            Container
                .Bind<AreaCreator>()
                .AsSingle();
        }

        private void BindGridGenerator()
        {
            Container
                .Bind<GridGenerator>()
                .AsSingle();
        }

        private void BindInputRayCaster()
        {
            Container
                .Bind<InputRayCaster>()
                .AsSingle();
        }

        private void BindItemsUnifier()
        {
            Container
                .Bind<MergeService>()
                .AsSingle();
        }

        private void BindItemTaker()
        {
            Container
                .Bind<ItemsMover>()
                .AsSingle();
        }

        private void BindAreaItemsFiller()
        {
            Container
                .Bind<AreaItemsSpawner>()
                .AsSingle()
                .WithArguments(_itemsParent);
        }

        private void BindItemsService()
        {
            Container
                .Bind<ItemsService>()
                .AsSingle();
        }

        private void BindAudioService()
        {
            Container
                .Bind<AudioService>()
                .AsSingle();
        }

        private void BindPresenters()
        {
            Container
                .Bind<GameWindowPresenter>()
                .AsSingle();
        }

        private void BindGameEntryPoint()
        {
            Container
                .BindInterfacesAndSelfTo<GameEntryPoint>()
                .AsSingle()
                .NonLazy();
        }
    }
}
