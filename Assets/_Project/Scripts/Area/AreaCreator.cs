using Cysharp.Threading.Tasks;
using MiniITTest.Interfaces;
using MiniITTest.StaticData;
using MiniITTest.StringFields;
using UnityEngine;

namespace MiniITTest.Area
{
    public class AreaCreator
    {
        private readonly IObjectFactory _areaFactory;
        private readonly AreaData _areaData;

        public AreaCreator(IObjectFactory areaFactory, AreaData areaData)
        {
            _areaFactory = areaFactory;
            _areaData = areaData;
        }

        public async UniTask Initialize()
        {
            var view = _areaFactory.Create(_areaData.FloorView);
            
            await InitializeView(view);
        }

        private async UniTask InitializeView(FloorView view)
        {
            var transform = view.transform;

            transform.localScale = new Vector3(
                _areaData.Size.x, 
                _areaData.Size.y,
                transform.localScale.z);

            var textureScale = new Vector2(_areaData.Size.x / _areaData.AreaMaterialData.CellsCount, 
                _areaData.Size.y / _areaData.AreaMaterialData.CellsCount);
            
            view.Renderer.material.SetTextureScale(MaterialFields.MainTex, textureScale);

            await UniTask.CompletedTask;
        }
    }
}