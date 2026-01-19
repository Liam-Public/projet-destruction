using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;
using Cursor = UnityEngine.Cursor;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine;
using Managers;
using System;
using Menus;
using TMPro;


namespace Player
{
    public class PlayerGUI : MonoBehaviour
    {
        [Header("Menus")]
        [SerializeField] private GameObject settingsMenu;
        [SerializeField] private GameObject playerGUI;
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject gameMenu;
        
        [Header("Other Attributes")]
        [SerializeField] private Image gammaOverlay;
        [SerializeField] private Button playButton;
        [SerializeField] private TextMeshProUGUI playEditButton;

        private GameObject currentMenu;
        private PlayerInputActions playerActions;


        private void Awake()
        {
            Settings.instance.onGammaChanged.AddListener(newGamma => gammaOverlay.color = new Color(0f, 0f, 0f, 1 - newGamma));

            playerActions = new PlayerInputActions();
            currentMenu = playerGUI;

            playerGUI.SetActive(true);
            settingsMenu.SetActive(false);
            pauseMenu.SetActive(false);
            gameMenu.SetActive(false);
        }


        private void OnEnable()
        {
            playerActions.UI.Pause.performed += _ => OnPause();
            playerActions.UI.Pause.Enable();
            playerActions.UI.Cancel.performed += _ => 
            {
                if (!InGameMode()) OnPause();
            };
            playerActions.UI.Cancel.Enable();

            playerActions.UI.ControlPanel.performed += _ =>
            {
                // Jank mais pas le temps de faire mieux
                if(PlayerManager.instance.GetCurrentMode() != PlayModes.Play)
                    ToggleMenu(gameMenu);
            };

            playerActions.UI.ControlPanel.Enable();
        }

        private void OnDisable()
        {
            playerActions.UI.Pause.Disable();
            playerActions.UI.ControlPanel.Disable();
        }



        //--------------------| CALLBACKS |--------------------//

        public void OnPause() => ToggleMenu(pauseMenu);
        public void OnResume() => CloseMenu();
        public void OnSettings() => SelectMenu(settingsMenu);
        public void OnExit()
        {
            Time.timeScale = 1;
            WorldManager.instance.SaveToFile(true);
            SceneManager.LoadScene(0);
        }

        public void OnSave()
        {
            WorldManager.instance.SaveToFile(true);
        }

        public void SwitchPlayEdit()
        {
            switch (PlayerManager.instance.GetCurrentMode())
            {
                case PlayModes.Play: // Enter Edit Mode
                    playEditButton.text = "Play";
                    PlayerManager.instance.SwitchMode(PlayModes.Edit);
                    WorldManager.instance.RefreshAllMaterials();
                    WorldManager.instance.LoadFromFile();
                break;

                default: // Enter Play Mode
                    playEditButton.text = "Edit";
                    WorldManager.instance.SaveToFile(false);
                    PlayerManager.instance.SwitchMode(PlayModes.Play);
                    WorldManager.instance.RefreshAllMaterials();
                    WorldManager.instance.PerformAllSplitChecks();
                break;
            }

            PlayerManager.instance.Respawn();
            CloseMenu();
        }



        //--------------------| MENU SELECTORS |--------------------//
        /// <summary>
        /// <br/> Toggles a specific menu, if a menu is already open, we close it to open ours.
        /// <br/> 
        /// <br/> Doesn't matter if you are in Game mode or Menu mode
        /// </summary>
        /// <exception cref="Exception">Thrown when you toggle the player gui</exception>
        private void ToggleMenu(GameObject menu, bool typingCheck = true)
        {
            GameObject gameObjectSelection = EventSystem.current.currentSelectedGameObject;
            if (typingCheck && gameObjectSelection != null && gameObjectSelection.GetComponent<TMP_InputField>() != null)
                return;
            
            if (menu.Equals(playerGUI))
                throw new Exception("Why are you toggling the player gui...");
        
            if (currentMenu.Equals(menu))
            {
                CloseMenu();
                return;
            }
            OpenMenu(menu);
        }
    
        /// <summary>
        /// <br/> Opens a menu from the Game mode into Menu mode.
        /// <br/> If Menu mode is already used, uses SelectMenu.
        /// <br/> 
        /// <br/> Safer than directly using SelectMenu.
        /// </summary>
        private void OpenMenu(GameObject menu)
        {
            if (InGameMode())
            {// If we're in game mode, will have to change to have multiple GUIS
                currentMenu.SetActive(false);
                SelectMenu(menu);
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0;
                PlayerManager.instance.DisableInputs();
                return;
            }
            SelectMenu(menu);
        }
    
        /// <summary>
        /// Closes the current Menu and properly sets the stuff back into game mode.
        /// </summary>
        private void CloseMenu()
        {
            currentMenu.SetActive(false);
            SelectMenu(playerGUI);

            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1;
            PlayerManager.instance.EnableInputs();
        }

        /// <summary>
        /// Selects the passed menu and shows it to the player.
        /// <br/> Needs to be used FROM Menu mode TO Menu mode to work properly.
        /// <br/> Game -> Menu = OpenMenu
        /// <br/> Menu -> Game = CloseMenu
        /// <br/> 
        /// <br/> Only use if you know you're in Menu mode.
        /// </summary>
        private void SelectMenu(GameObject menu)
        {
            currentMenu.SetActive(false);
            currentMenu = menu;
            currentMenu.SetActive(true);
            playButton.Select();
        }

        /// <summary>
        ///  Checks if we're in game mode by checking if the current menu is the player GUI
        /// </summary>
        private bool InGameMode()
        {
            return currentMenu.Equals(playerGUI);
        }
    }
}
