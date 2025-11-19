using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using MiniITTest.Other;
using MiniITTest.UI.Views;
using ObservableCollections;
using R3;

namespace MiniITTest.UI.Presenters
{
    public class GameWindowPresenter : UIScreenPresenter<GameWindowView>
    {
        private readonly GridGenerator _gridGenerator;
        
        private CancellationTokenSource _cancellationTokenSource;
        
        public GameWindowPresenter(UIHub hub, GridGenerator gridGenerator) : base(hub)
        {
            _gridGenerator = gridGenerator;
        }

        public override async UniTask Initialize()
        {
            _gridGenerator.CollisionsMatrix.ObserveReplace()
                .Subscribe(count => UpdateNonNullCount())
                .AddTo(Disposables);
            
            await UniTask.CompletedTask;
        }

        private void UpdateNonNullCount()
        {
            _cancellationTokenSource?.Cancel();
            var count = _gridGenerator.CollisionsMatrix.Count(pair => pair.Value != null);
            
            _cancellationTokenSource = new CancellationTokenSource();
            
            View.SetCount(count.ToString(), _cancellationTokenSource.Token);
        }
    }
}