using Core.Extensions;
using Core.Services.CommandFactory;
using Core.Services.Logger.Base;
using GameStates.GameState.Commands.PopBubbleCommand;
using UnityEngine;

namespace GameStates.GameState.Mvc.Bubble
{
    public class BubblesController : IBubblesController
    {
        public int BubblesPopScore => _bubblesConfiguration.PopScore;
        
        private readonly ICommandFactory _commandFactory;
        private readonly BubblesConfiguration _bubblesConfiguration;

        public BubblesController(ICommandFactory commandFactory, BubblesConfiguration bubblesConfiguration)
        {
            _commandFactory = commandFactory;
            _bubblesConfiguration = bubblesConfiguration;
        }

        public void SetupBubbles(BubblesView[] bubblesViews)
        {
            if (bubblesViews.IsNullOrEmpty())
            {
                return;
            }
            
            foreach (var bubblesView in bubblesViews)
            {
                bubblesView.Setup(OnBubblePopTriggered);
            }
        }
    
        private void OnBubblePopTriggered(Vector3 position)
        {
            LogService.LogTopic($"Poped bubble in position : {position}", LogTopicType.Bubble);
            _commandFactory.CreateCommandVoid<PopBubbleCommand>().SetData(new PopBubbleCommandData(position)).Execute();
        }
    }
}
