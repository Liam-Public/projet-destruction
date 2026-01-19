using Strategies.Interactions;

namespace Strategies.Tools
{
    public abstract class BaseToolHandler
    {
        protected readonly PlayingModeInteractionHandler interactionHandler;

        protected BaseToolHandler(PlayingModeInteractionHandler interactionHandler)
        {
            this.interactionHandler = interactionHandler;
        }

        public abstract void Enable();
        public abstract void Disable();

        public abstract void MouseDown();
        public abstract void MouseUp();
        public abstract void MouseHold();
    }
}
