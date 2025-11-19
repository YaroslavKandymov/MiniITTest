using Cysharp.Threading.Tasks;
using MiniITTest.Area;
using MiniITTest.Items;
using MiniITTest.Other;
using MiniITTest.Services;
using MiniITTest.UI.Presenters;
using Zenject;

namespace MiniITTest
{
    public class GameEntryPoint : IInitializable
    {
        private readonly AreaCreator _areaCreator;
        private readonly GridGenerator _gridGenerator;
        private readonly AreaItemsSpawner _areaItemsSpawner;
        private readonly ItemsService _itemsService;
        private readonly ItemsMover _itemsMover;
        private readonly UserInput _userInput;
        private readonly AudioService _audioService;
        private readonly GameWindowPresenter _gameWindowPresenter;

        public GameEntryPoint(
            AreaCreator areaCreator,
            GridGenerator gridGenerator, 
            AreaItemsSpawner areaItemsSpawner,
            ItemsService itemsService,
            ItemsMover itemsMover,
            UserInput userInput,
            AudioService audioService,
            GameWindowPresenter gameWindowPresenter)
        {
            _areaCreator = areaCreator;
            _gridGenerator = gridGenerator;
            _areaItemsSpawner = areaItemsSpawner;
            _itemsService = itemsService;
            _itemsMover = itemsMover;
            _userInput = userInput;
            _audioService = audioService;
            _gameWindowPresenter = gameWindowPresenter;
        }

        void IInitializable.Initialize()
        {
            Start().Forget();
        }

        private async UniTaskVoid Start()
        {
            await _areaCreator.Initialize();
            await _gridGenerator.Initialize();
            await _itemsService.Initialize();
            await _itemsMover.Initialize();
            await _audioService.Initialize();
            await _userInput.Initialize();
            await _gameWindowPresenter.Initialize();
            await _areaItemsSpawner.StartWork();
            
            _gameWindowPresenter.Enable().Forget();
        }
    }
}