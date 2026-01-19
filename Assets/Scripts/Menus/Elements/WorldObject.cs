using System.IO;
using Managers;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utils;

namespace Menus.Elements
{
    /// <summary>
    /// Represents the metadata shown on the map creation screen for each map (time played, creation date, etc.)
    /// </summary>
    public class WorldObject : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI creationDateText;
        [SerializeField] private TextMeshProUGUI timePlayedText;

        private string worldPath;

        public void Initialize(WorldHeader worldHeader, string worldPath)
        {
            nameText.text = worldHeader.world_name;
            creationDateText.text = "created on: " + worldHeader.creation_date;


            int seconds = worldHeader.time_played;

            int days = Mathf.FloorToInt(seconds / (60f * 60 * 24));
            seconds -= days * 60 * 60 * 24;

            int hours = Mathf.FloorToInt(seconds / (60f * 60));
            seconds -= hours * 60 * 60;

            int minutes = Mathf.FloorToInt(seconds / 60f);
            seconds -= minutes * 60;

            timePlayedText.text = days + ":" + hours + ":" + minutes + ":" + seconds;

            this.worldPath = worldPath;
        }

        public void LoadWorld()
        {
            WorldManager.worldPathToLoad = worldPath;
            SceneManager.LoadScene(1);
        }



        public void DeleteWorld()
        {
            Directory.Delete(worldPath, true);
            Destroy(gameObject);
        }
    }
}
