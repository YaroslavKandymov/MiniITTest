using MiniITTest.Enums;
using MiniITTest.Interfaces;
using Zenject;

namespace MiniITTest.Other
{
    public class GameLoader : IInitializable
    {
        private readonly ISceneLoaderService _sceneLoaderService;

        public GameLoader(ISceneLoaderService sceneLoaderService)
        {
            _sceneLoaderService = sceneLoaderService;
        }

        void IInitializable.Initialize()
        {
            _sceneLoaderService.GoToScene(CurrentScene.Game);
        }
    }
}