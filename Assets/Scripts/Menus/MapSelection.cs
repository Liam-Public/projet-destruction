using System;
using System.IO;
using Menus.Elements;
using TMPro;
using UnityEngine;
using Utils;

namespace Menus
{
    /// <summary>
    /// The menu shown to select an already created map to play
    /// </summary>
    public class MapSelection : MonoBehaviour
    {
        [SerializeField] private GameObject worldUIObject;
        [SerializeField] private GameObject mapScrollViewContent;
        [SerializeField] private TMP_InputField worldNameField;



        private void Awake() => LoadAllWorlds();

        public void LoadAllWorlds()
        {
            // Clear scroll view
            for (int i = 0; i < mapScrollViewContent.transform.childCount; i++)
                Destroy(mapScrollViewContent.transform.GetChild(i).gameObject);

            // Populate scroll view
            string worldsDir = Application.persistentDataPath + "/worlds";
            if (Directory.Exists(worldsDir))
            {
                string[] worldsPath = Directory.GetDirectories(worldsDir);
                foreach (string currentWorldPath in worldsPath)
                {
                    try
                    {
                        // Create World Object in scroll view
                        WorldHeader worldHeader =
                            JsonUtility.FromJson<WorldHeader>(File.ReadAllText(currentWorldPath + "/header.json"));
                        GameObject instance = Instantiate(worldUIObject, mapScrollViewContent.transform);
                        instance.name = worldHeader.world_name;

                        // Load data to World Object
                        WorldObject worldObjectScript = instance.GetComponent<WorldObject>();
                        worldObjectScript.Initialize(worldHeader, currentWorldPath);
                    } catch (Exception e)
                    {
                        Debug.LogError(e);
                    }
                }
            }
        }
    }
}
