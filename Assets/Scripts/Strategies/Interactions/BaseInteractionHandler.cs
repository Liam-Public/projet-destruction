using Player;

namespace Strategies.Interactions
{
    public abstract class  BaseInteractionHandler 
    {
        public readonly PlayerManager playerManager = PlayerManager.instance;
        protected readonly PlayerInputActions playerActions = new PlayerInputActions();

        public abstract void Enable();
        public abstract void Disable();

        public abstract void HandleInputs();
    }
}
