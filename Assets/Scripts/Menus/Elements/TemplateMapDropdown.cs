using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Menus.Elements
{
    /// <summary>
    /// The dropdown that appears in the map creation menu to suggest a map template
    /// </summary>
    public class TemplateMapDropdown : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;

        private void Awake()
        {
            dropdown.options.Clear();
            
            string worldsDir = Application.streamingAssetsPath + "/maps";
            if (Directory.Exists(worldsDir))
            {
                string[] worldsPath = Directory.GetDirectories(worldsDir);
                foreach (string currentWorldPath in worldsPath)
                {
                    try
                    {
                        // Create World Object in scroll view
                        dropdown.options.Add(new TMP_Dropdown.OptionData(currentWorldPath.Split("/").Last().Split("\\").Last()));

                    } catch (Exception e)
                    {
                        Debug.LogError(e);
                    }
                }
            }
        }

    }
}