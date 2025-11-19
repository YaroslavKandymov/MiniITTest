using MiniITTest.Interfaces;
using MiniITTest.Services;
using Zenject;

namespace MiniITTest.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindSceneLoader();
        }

        private void BindSceneLoader()
        {
            Container
                .Bind<ISceneLoaderService>()
                .To<SceneLoaderService>()
                .AsSingle();
        }
    }
}