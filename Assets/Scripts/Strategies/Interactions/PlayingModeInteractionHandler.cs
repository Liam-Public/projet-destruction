using UnityEngine.InputSystem;
using UnityEngine;
using System;
using Strategies.Tools;
using Utils;

namespace Strategies.Interactions
{
    public class PlayingModeInteractionHandler : BaseInteractionHandler
    {

        private InputAction cycleThrough;
        private InputAction breakAction;

        private bool isCycling;
        private float timelapse;

        private Tool currentTool;
        private BaseToolHandler toolHandler;


        public PlayingModeInteractionHandler()
        {
            currentTool = Tool.Hammer;
            SwitchTool(currentTool);
        }


        private void SwitchTool(Tool newTool) {
            toolHandler?.Disable();

            switch (newTool)
            {
                case Tool.Hand:
                    toolHandler = new HandHandler(this);
                    break;
                case Tool.Hammer:
                    toolHandler = new HammerHandler(this);
                    break;
                case Tool.Bomb:
                    toolHandler = new BombHandler(this);
                    break;
            }

            toolHandler?.Enable();
        }

        public override void Enable()
        {
            // Bind and Enable the callbacks of the player input
            breakAction = playerActions.Player.Break;
            breakAction.performed += (_) => toolHandler.MouseDown();
            breakAction.canceled += (_) => toolHandler.MouseUp();
            breakAction.Enable();

            cycleThrough = playerActions.Player.CycleThrough;
            cycleThrough.Enable();

            playerManager.hand.SetActive(true);
            toolHandler?.Enable();
        }

        public override void Disable()
        {
            // Disable the callbacks of the player inputs
            breakAction.Disable();
            cycleThrough.Disable();

            // Other
            playerManager.toolPanel.SetActive(false);
            playerManager.hand.SetActive(false);
            toolHandler?.Disable();
        }



        public override void HandleInputs() {

            timelapse += Time.deltaTime;

            if (!isCycling && cycleThrough.inProgress)
            {
                timelapse = 0;
                playerManager.toolPanel.SetActive(true);
                RemoveToolSelections();

                int toolIdOffset = (int)Mathf.Clamp(cycleThrough.ReadValue<float>(), -1f, 1f);
                currentTool = (Tool)(MathPD.Mod((int)currentTool + toolIdOffset, Enum.GetValues(typeof(Tool)).Length));

                switch (currentTool)
                {
                    case Tool.Hand:
                        playerManager.handSelected.enabled = true;
                        playerManager.currentToolNameText.text = "Hand";
                        break;

                    case Tool.Hammer:
                        playerManager.hammerSelected.enabled = true;
                        playerManager.currentToolNameText.text = "Hammer";
                        break;

                    case Tool.Bomb:
                        playerManager.bombSelected.enabled = true;
                        playerManager.currentToolNameText.text = "Bomb";
                        break;
                }

                isCycling = true;
            }
            else if (!cycleThrough.inProgress)
            {
                isCycling = false;
            }

            if (playerManager.toolPanel.activeSelf && timelapse > .75f)
            {
                playerManager.toolPanel.SetActive(false);

                SwitchTool(currentTool);
            }

            if (breakAction.inProgress)
                toolHandler.MouseHold();
        }



        private void RemoveToolSelections()
        {
            playerManager.hammerSelected.enabled = false;
            playerManager.bombSelected.enabled = false;
            playerManager.handSelected.enabled = false;
        }
    }

    public enum Tool
    {
        Hand,
        Hammer,
        Bomb
    }
}
