using UnityEngine;
using UnityEngine.SceneManagement;

namespace Menus
{
    /// <summary>
    /// Used to switch menu in the MainMenu scene. This class holds a reference to the active menu and hides it when another menu is selected
    /// </summary>
    public class MenuController : MonoBehaviour
    {
        public GameObject defaultSelection;
        private GameObject currentSelection;

        private void Awake() => SelectMenu(defaultSelection);

        public void QuitGame() => Application.Quit();
        public void LoadScene(int sceneIndex) => SceneManager.LoadScene(sceneIndex);

        public void SelectMenu(GameObject menu)
        {
            if (currentSelection != null)
                currentSelection.SetActive(false);

            currentSelection = menu;
            currentSelection.SetActive(true);
        }
    }
}
