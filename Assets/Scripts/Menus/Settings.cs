using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine;
using Managers;
using System;
using TMPro;


namespace Menus
{
    /// <summary>
    /// Holds the different settings that are to be saved in the player prefs for persistant storage
    /// </summary>
    public class Settings : MonoBehaviour
    {
        [SerializeField] private GameObject defaultSelection;

        [Header("First selected")]
        [SerializeField] private Selectable firstGameplayElement;
        [SerializeField] private Selectable firstVideoElement;
        [SerializeField] private Selectable firstAudioElement;
        [SerializeField] private Selectable firstControlsElement;

        [Header("Gameplay Components")]
        [SerializeField] private TMP_Dropdown sprintModeDropdown;
        // ReSharper disable once InconsistentNaming
        [SerializeField] private Toggle RGBCursorToggle;
        [SerializeField] private Slider stressOpacitySlider;

        [Header("Video Components")]
        [SerializeField] private TMP_Dropdown qualityDropdown;
        //[SerializeField] private TMP_Dropdown resolutionDropdown;
        //[SerializeField] private TMP_Dropdown refreshRateDropdown;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Slider gammaSlider;
        [SerializeField] private Slider fovSlider;
        [SerializeField] private Toggle particleEnabledToggle;

        [Header("Audio Components")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider gameSlider;

        [Header("Attributes")]
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private Slider mouseSensitivitySlider;

        [SerializeField] private GameObject[] tabs;

        // Settings callbacks
        [NonSerialized] public readonly UnityEvent<float> onMouseSensitivityChanged = new UnityEvent<float>();
        [NonSerialized] public readonly UnityEvent<float> onGammaChanged = new UnityEvent<float>();
        [NonSerialized] public readonly UnityEvent<float> onFOVChanged = new UnityEvent<float>(); 
        [NonSerialized] public readonly UnityEvent<int> onSprintModeChanged = new UnityEvent<int>();
        [NonSerialized] public readonly UnityEvent<bool> onRGBCursorChanged = new UnityEvent<bool>();
        [NonSerialized] private readonly UnityEvent<bool> onParticleEnabled = new UnityEvent<bool>();

        // Private attributes
        private GameObject selectedTab;
        //private Resolution[] resolutions;
        //private int refreshRatesCount;

        private PlayerInputActions playerActions;
        private InputAction cycleThroughAction;
        private bool isCycling;

        private int currentTabIndex;

        private float mouseSensitivity;
        private float gamma;
        private float fov;
        private int sprintModeIndex;
        // ReSharper disable once InconsistentNaming
        private bool RGBCursor;
        private bool particleEnabled;

        private readonly int stressOpacityHandle = Shader.PropertyToID("_StressOpacity");
        private float stressOpacity;

        public static Settings instance { private set; get; }



        public void Initialize()
        {
            playerActions = new PlayerInputActions();
            SelectTab(defaultSelection);

            if (instance == null)
                instance = this;

            Load();
        }

        public void Update()
        {
            if (!isCycling && cycleThroughAction.inProgress)
            {
                int tabIdOffset = (int)Mathf.Clamp(cycleThroughAction.ReadValue<float>(), -1f, 1f);

                int tabCount = tabs.Length;
                currentTabIndex = ((currentTabIndex + tabIdOffset) % tabCount + tabCount) % tabCount;
                SelectTab(tabs[currentTabIndex]);

                isCycling = true;
            }
            else if (!cycleThroughAction.inProgress)
            {
                isCycling = false;
            }
        }

        private void OnEnable()
        {
            Load();

            cycleThroughAction = playerActions.UI.CycleThrough;
            cycleThroughAction.Enable();
        }

        private void OnDisable()
        {
            Save();
            Apply();
        }



        //--------------------| GENERAL |--------------------//

        /// <summary>
        ///     Applies the settings to the game
        /// </summary>
        public void Apply()
        {
            // Gameplay
            onSprintModeChanged.Invoke(PlayerPrefs.GetInt("sprintModeIndex", 0));
            onRGBCursorChanged.Invoke(PlayerPrefs.GetInt("RGBCursor", 0) == 1);

            MaterialManager.instance?.voxelMaterial.SetFloat(stressOpacityHandle, PlayerPrefs.GetFloat("stressOpacity", 0f));

            // Video 
            SetQuality(PlayerPrefs.GetInt("quality", 2));
            SetFullscreen(PlayerPrefs.GetInt("fullscreen", 1) == 1);
            onGammaChanged.Invoke(PlayerPrefs.GetFloat("gamma", 1f));
            onFOVChanged.Invoke(PlayerPrefs.GetFloat("fov", 60f));

            SetParticleEnabled(PlayerPrefs.GetInt("particleEnabled", 1) == 1);
            onParticleEnabled.Invoke(particleEnabled);

            // Audio
            SetMasterVolume(PlayerPrefs.GetFloat("mastervolume", 1f));
            SetMusicVolume(PlayerPrefs.GetFloat("musicvolume", 1f));
            SetGameVolume(PlayerPrefs.GetFloat("gamevolume", 1f));

            // Controls
            onMouseSensitivityChanged.Invoke(PlayerPrefs.GetFloat("sensitivity", 15f));
        }



        /// <summary>
        ///     Loads the settings visually in the settings menu
        /// </summary>
        private void Load() 
        {
            // Gameplay
            sprintModeIndex = PlayerPrefs.GetInt("sprintModeIndex", 0);
            sprintModeDropdown.value = sprintModeIndex;

            RGBCursor = PlayerPrefs.GetInt("RGBCursor", 0) == 1;
            RGBCursorToggle.isOn = RGBCursor;

            stressOpacity = PlayerPrefs.GetFloat("stressOpacity", 0f);
            stressOpacitySlider.value = stressOpacity;


            // Video 
            qualityDropdown.value = PlayerPrefs.GetInt("quality", 2);
            fullscreenToggle.isOn = PlayerPrefs.GetInt("fullscreen", 1) == 1;

            gamma = PlayerPrefs.GetFloat("gamma", 1f);
            gammaSlider.value = gamma;

            fov = PlayerPrefs.GetFloat("fov", 60f);
            fovSlider.value = fov;

            particleEnabledToggle.isOn = PlayerPrefs.GetInt("particleEnabled", 1) == 1;


            // Audio
            masterSlider.value = PlayerPrefs.GetFloat("mastervolume", 1f);
            musicSlider.value = PlayerPrefs.GetFloat("musicvolume", 1f);
            gameSlider.value = PlayerPrefs.GetFloat("gamevolume", 1f);


            // Controls
            mouseSensitivity = PlayerPrefs.GetFloat("sensitivity", 15f);
            mouseSensitivitySlider.value = mouseSensitivity;
        }



        /// <summary>
        ///     Saves the value set in the menu with PlayerPrefs
        /// </summary>
        private void Save()
        {
            // Gameplay
            PlayerPrefs.SetInt("sprintModeIndex", sprintModeIndex);
            PlayerPrefs.SetInt("RGBCursor", RGBCursor ? 1 : 0);
            PlayerPrefs.SetFloat("stressOpacity", stressOpacity);

            // Video 
            PlayerPrefs.SetInt("quality", qualityDropdown.value);
            PlayerPrefs.SetInt("fullscreen", fullscreenToggle.isOn ? 1 : 0);
            PlayerPrefs.SetFloat("gamma", gammaSlider.value);
            PlayerPrefs.SetFloat("fov", fov);
            PlayerPrefs.SetInt("particleEnabled", particleEnabled ? 1 : 0);

            // Audio 
            PlayerPrefs.SetFloat("mastervolume", masterSlider.value);
            PlayerPrefs.SetFloat("musicvolume", musicSlider.value);
            PlayerPrefs.SetFloat("gamevolume", gameSlider.value);

            // Controls 
            PlayerPrefs.SetFloat("sensitivity", mouseSensitivity);
        }



        //--------------------| GETTERS |--------------------//

        public bool IsParticleEnabled() => particleEnabled;


        //--------------------| GAMEPLAY CALLBACKS |--------------------//

        public void SetSprintMode(int sprintModeIndex) => this.sprintModeIndex = sprintModeIndex;
        public void SetRGBCursor(bool state) => RGBCursor = state;


        //--------------------| VIDEO CALLBACKS |--------------------//

        public void SetQuality(int qualityIndex) => QualitySettings.SetQualityLevel(qualityIndex);
        public void SetFullscreen(bool state) => Screen.fullScreen = state;
        public void SetGamma(float gamma) => this.gamma = gamma;
        public void SetFOV(float fov) => this.fov = fov;

        public void SetStressOpacity(float opacity) => stressOpacity = opacity;
        public void SetParticleEnabled(bool state) => particleEnabled = state;


        //--------------------| AUDIO CALLBACKS |--------------------//

        public void SetMasterVolume(float volume) => audioMixer.SetFloat("masterVolume", Mathf.Log10(volume) * 20);
        public void SetMusicVolume(float volume) => audioMixer.SetFloat("musicVolume", Mathf.Log10(volume) * 20);
        public void SetGameVolume(float volume) => audioMixer.SetFloat("gameVolume", Mathf.Log10(volume) * 20);
        


        //--------------------| CONTROLS  CALLBACKS |--------------------//

        public void SetMouseSensitivity(float mouseSensitivity) => this.mouseSensitivity = mouseSensitivity;


        public void SelectTab(GameObject tab)
        {
            if (selectedTab != null)
                selectedTab.SetActive(false);

            selectedTab = tab;
            selectedTab.SetActive(true);

            switch (currentTabIndex)
            {
                case 0: firstGameplayElement.Select();
                    break;
                case 1: firstVideoElement.Select();
                    break;
                case 2: firstAudioElement.Select();
                    break;
                case 3: firstControlsElement.Select();
                    break;
            }
        }
    }
}