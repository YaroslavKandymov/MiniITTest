using MiniITTest.Interfaces;
using UnityEngine;
using Zenject;

namespace MiniITTest.Area
{
    public class ContainerFactory : IObjectFactory
    {
        private readonly DiContainer _diContainer;

        public ContainerFactory(DiContainer diContainer)
        {
            _diContainer = diContainer;
        }

        public T Create<T>(T concrete) where T : MonoBehaviour
        {
            return _diContainer.InstantiatePrefabForComponent<T>(concrete);
        }

        public T Create<T>(T concrete, Transform parent) where T : MonoBehaviour
        {
            return _diContainer.InstantiatePrefabForComponent<T>(concrete, parent);
        }
    }
}