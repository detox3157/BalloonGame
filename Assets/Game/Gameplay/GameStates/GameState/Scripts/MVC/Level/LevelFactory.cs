using System.Threading;
using Core.Services.AddressablesLoader;
using GameStates.GameState.Mvc.Track;
using UnityEngine;

namespace GameStates.GameState.Mvc.Level
{
   public class LevelFactory
   {
      private readonly IAddressablesLoaderService _addressablesLoaderService;

      public LevelFactory(IAddressablesLoaderService addressablesLoaderService)
      {
         _addressablesLoaderService = addressablesLoaderService;
      }

      public async Awaitable<LevelTrackView> CreateLevelTrack(string trackAddress, CancellationTokenSource cancellationTokenSource)
      {
         var levelTrack = (await _addressablesLoaderService.LoadAsync<LevelTrackView>(trackAddress, cancellationTokenSource));
         return Object.Instantiate(levelTrack);
      }

      public void ReleaseTrackFromMemory(string trackAddress)
      {
         _addressablesLoaderService.Release(trackAddress);
      }
   }
}
