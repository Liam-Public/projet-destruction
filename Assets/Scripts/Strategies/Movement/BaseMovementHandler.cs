using Player;

namespace Strategies.Movement
{
    public abstract class BaseMovementHandler
    {
        protected readonly PlayerManager playerManager = PlayerManager.instance;
        protected readonly PlayerInputActions playerActions = new PlayerInputActions();

        public abstract void Enable();
        public abstract void Disable();

        public abstract void HandleInputs();

        public abstract bool CollisionsEnabled();
    }
}
