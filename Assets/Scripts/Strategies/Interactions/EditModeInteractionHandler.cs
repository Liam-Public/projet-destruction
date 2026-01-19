using Managers;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;
using Voxels;

namespace Strategies.Interactions
{
    public class EditModeInteractionHandler : BaseInteractionHandler
    {
        

        public override void Enable()
        {
            // Bind and Enable the callbacks of the player inputs
            playerActions.Player.Break.performed += OnBreakVoxel;
            playerActions.Player.Break.Enable();

            playerActions.Player.Place.performed += OnPlaceVoxel;
            playerActions.Player.Place.Enable();
        }

        public override void Disable()
        {
            // Disable the callbacks of the player inputs
            playerActions.Player.Break.Disable();
            playerActions.Player.Place.Disable();
        }


        public override void HandleInputs()
        {

        }



        private void OnBreakVoxel(InputAction.CallbackContext context)
        {
            if (!PlayerSelection.instance.IsSelecting())
                return;

            PlayerSelection.instance.selectedVoxelObject.SetVoxel(
                PlayerSelection.instance.selectedVoxelObject.WorldToObjectRelative(PlayerSelection.instance.positionIn),
                VoxelData.FetchVoxelByType(Voxel.Type.Air), 
                SetVoxelState.UpdateMesh
            );
        }

        private void OnPlaceVoxel(InputAction.CallbackContext context)
        {
            if (!PlayerSelection.instance.isValid)
                return;

            playerManager.currentVoxel.isAnchored = Input.GetKey(KeyCode.LeftAlt) 
                || PlayerSelection.instance.IsLookingAt(WorldManager.instance.foundationObject);

            PlayerSelection.instance.selectedVoxelObject.SetVoxel(
                PlayerSelection.instance.selectedVoxelObject.WorldToObjectRelative(PlayerSelection.instance.positionOut),
                playerManager.currentVoxel,
                SetVoxelState.UpdateMesh
            );
        }
    }
}