using MiniITTest.StaticData;
using UnityEngine;
using Zenject;

namespace MiniITTest.Installers
{
    [CreateAssetMenu(fileName = "new ConfigsInstaller", menuName = "StaticData/ConfigsInstaller", order = 0)]
    public class ConfigsInstaller : ScriptableObjectInstaller
    {
        [SerializeField] private AreaData _areaData;
        [SerializeField] private ItemMoverData _itemMoverData;
        [SerializeField] private ItemsHierarchy _itemsHierarchy;
        [SerializeField] private SpawnerData _spawnerData;
        [SerializeField] private InputSystemData _inputSystemData;
        [SerializeField] private SoundData _soundData;
        
        public override void InstallBindings()
        {
            BindAreaData();
            BindItemTakerData();
            BindItemsHierarchy();
            BindSpawnerData();
            BindInputSystemData();
            BindSoundData();
        }

        private void BindAreaData()
        {
            Container
                .BindInstance(_areaData)
                .AsSingle();
        }
        
        private void BindItemTakerData()
        {
            Container
                .BindInstance(_itemMoverData)
                .AsSingle();
        }
        
        private void BindItemsHierarchy()
        {
            Container
                .BindInstance(_itemsHierarchy)
                .AsSingle();
        }
        
        private void BindSpawnerData()
        {
            Container
                .BindInstance(_spawnerData)
                .AsSingle();
        } 
        
        private void BindInputSystemData()
        {
            Container
                .BindInstance(_inputSystemData)
                .AsSingle();
        } 
        
        private void BindSoundData()
        {
            Container
                .BindInstance(_soundData)
                .AsSingle();
        }
    }
}