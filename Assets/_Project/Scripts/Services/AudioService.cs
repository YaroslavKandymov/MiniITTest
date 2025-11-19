using System;
using Cysharp.Threading.Tasks;
using MiniITTest.Interfaces;
using MiniITTest.Items;
using MiniITTest.Sound;
using MiniITTest.StaticData;
using R3;
using UnityEngine;

namespace MiniITTest.Services
{
    public class AudioService : IDisposable
    {
        private readonly IObjectFactory _objectFactory;
        private readonly SoundData _soundData;
        private readonly MergeService _mergeService;
        private readonly CompositeDisposable _disposables = new();
        
        private SoundCollection _soundCollection;

        public AudioService(IObjectFactory objectFactory, SoundData soundData, MergeService mergeService)
        {
            _objectFactory = objectFactory;
            _soundData = soundData;
            _mergeService = mergeService;
        }

        public async UniTask Initialize()
        {
            _soundCollection = _objectFactory.Create(_soundData.SoundCollection);
            
            Observable.EveryUpdate()
                .Where(_ => Input.GetMouseButtonDown(0))
                .Subscribe(_ => PlayClickSound())
                .AddTo(_disposables);
            
            _mergeService.Merged
                .Subscribe(_ => PlayMergeSound())
                .AddTo(_disposables);

            await UniTask.CompletedTask;
        }

        void IDisposable.Dispose()
        {
            _disposables?.Dispose();
        }

        private void PlayClickSound()
        {
            _soundCollection.ClickSound.Play();
        }

        private void PlayMergeSound()
        {
            _soundCollection.MergeSound.Play();
        }
    }
}