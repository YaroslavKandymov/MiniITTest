using UnityEngine;

namespace MiniITTest.Interfaces
{
    public interface IObjectFactory
    {
        public T Create<T>(T concrete) where T : MonoBehaviour;
        public T Create<T>(T concrete, Transform parent) where T : MonoBehaviour;
    }
}