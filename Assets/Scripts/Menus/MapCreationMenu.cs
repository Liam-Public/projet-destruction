using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Menus
{
    /// <summary>
    /// The menu shown when creating a new map.
    /// </summary>
    public class MapCreationMenu : MonoBehaviour
    {
        [Header("Attributes")]
        [SerializeField] private TMP_InputField worldNameField;
        [SerializeField] private Button createWorldButton;
        [SerializeField] private TextMeshProUGUI errorText;

        [Header("Template")]
        [SerializeField] private TMP_Dropdown templateDropdown;
        [SerializeField] private Toggle templateToggle;

        [Header("World Dimension")]
        [SerializeField] private Button smallWorldButton;
        [SerializeField] private Button mediumWorldButton;
        [SerializeField] private Button largeWorldButton;

        [SerializeField] private MapSelection mapSelection;
        [SerializeField] private MenuController menuController;

        //Private attributes
        private int worldDimension = 100;

        public void SetWorldDimension(int value) => worldDimension = value;

        public void CreateWorld()
        {
            string worldPath = Application.persistentDataPath + "/worlds/" + worldNameField.text.Replace(' ', '_').ToLower();

            if (worldNameField.text != "" && !Directory.Exists(worldPath))
            {
                WorldHeader worldHeader = new WorldHeader()
                {
                    world_name = worldNameField.text,
                    time_played = 0,
                    creation_date = DateTime.Now.ToString("dd-MM-yyyy"),
                    is_generated = templateToggle.isOn,
                    world_dimension = worldDimension
                };

                // Create directory, data and header
                Directory.CreateDirectory(worldPath);

                string worldHeaderJson = JsonUtility.ToJson(worldHeader, true);
                File.WriteAllText(worldPath + "/header.json", worldHeaderJson);

                // Generate new world or use template
                if (templateToggle.isOn)
                {
                    File.Copy(Application.streamingAssetsPath + "/maps/" + templateDropdown.options[templateDropdown.value].text + "/data.pd", worldPath + "/data.pd");
                }

                mapSelection.LoadAllWorlds();
                menuController.SelectMenu(mapSelection.gameObject);

                errorText.enabled = false;
                templateToggle.isOn = false;
                worldNameField.text = "";
                worldDimension = 100;
            }
            else
            {
                errorText.enabled = true;
            }
        }


        public void WorldNameFieldOnValueChanged(string text)
        {
            if (text.Length == 0)
                return;

            char lastChar = text[^1];
            if (char.IsLetterOrDigit(lastChar) || lastChar == ' ' || lastChar == '_' || lastChar == '-')
                return;

            worldNameField.text = text.Substring(0, text.Length - 1);
        }



        public void DisableDimensionButtons(bool state)
        {
            smallWorldButton.interactable = !state;
            mediumWorldButton.interactable = !state;
            largeWorldButton.interactable = !state;
        }
    }
}
