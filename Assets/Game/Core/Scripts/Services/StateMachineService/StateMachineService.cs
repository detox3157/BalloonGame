using System;
using System.Threading;
using Core.Services.Logger.Base;
using UnityEngine;

namespace Core.Services.StateMachineService
{
    public class StateMachineService : IStateMachineService
    {
        private IGameState _currentGameState;

        public IGameState CurrentState()
        {
            return _currentGameState;
        }

        public async Awaitable EnterInitialGameState(IGameState initialState, CancellationTokenSource cancellationTokenSource)
        {
            _currentGameState = initialState;
            await _currentGameState.LoadState(cancellationTokenSource);
            await _currentGameState.StartState(cancellationTokenSource);
        }

        public void SwitchState(IGameState newState)
        {
            _ = SwitchStateAsync(newState);
        }

        private async Awaitable SwitchStateAsync(IGameState newState)
        {
            try
            {
                var cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(Application.exitCancellationToken);

                if (_currentGameState == null)
                {
                    LogService.LogError("No state to switch from, need to initialize a game state first!");
                    return;
                }
                
                await _currentGameState.ExitState(cancellationTokenSource);
                _currentGameState = newState;
                await _currentGameState.LoadState(cancellationTokenSource);
                await _currentGameState.StartState(cancellationTokenSource);
            }
            catch (OperationCanceledException)
            {
                LogService.Log("Switching state operation was cancelled");
            }
            catch (Exception e)
            {
                LogService.LogError(e.Message);
                throw;
            }
        }
    }
}