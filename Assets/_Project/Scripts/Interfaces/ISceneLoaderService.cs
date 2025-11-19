using Cysharp.Threading.Tasks;
using MiniITTest.Enums;

namespace MiniITTest.Interfaces
{
    public interface ISceneLoaderService
    {
        public UniTask GoToScene(CurrentScene scene);
    }
}