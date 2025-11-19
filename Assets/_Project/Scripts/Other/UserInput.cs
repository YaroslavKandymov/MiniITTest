using System;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;

namespace MiniITTest.Other
{
    public class UserInput : IDisposable
    {
        public Observable<Unit> MouseDownClicked => _mouseDownSubject;
        public Observable<Unit> MouseUpClicked => _mouseUpSubject;

        private readonly CompositeDisposable _compositeDisposable = new();
        private readonly Subject<Unit> _mouseDownSubject = new();
        private readonly Subject<Unit> _mouseUpSubject = new();

        public async UniTask Initialize()
        {
            Observable
                .EveryUpdate()
                .Subscribe(Work)
                .AddTo(_compositeDisposable);

            await UniTask.CompletedTask;
        }

        void IDisposable.Dispose()
        {
            _compositeDisposable?.Dispose();
        }

        private void Work(Unit unit)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _mouseDownSubject?.OnNext(Unit.Default);
            }

            if (Input.GetMouseButtonUp(0))
            {
                _mouseUpSubject?.OnNext(Unit.Default);
            }
        }
    }
}