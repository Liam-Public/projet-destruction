using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Mesh
{
    /// <summary>
    /// Class used to show the tutorial to the player
    /// </summary>
    public class TutorialScript : MonoBehaviour
    {
        [SerializeField] private Image pane;
        [SerializeField] private TextMeshProUGUI visualText;
        [SerializeField] private GameObject nextButton;
        [SerializeField] private GameObject skipButton;
        [SerializeField] private TextMeshProUGUI hideText;

        private string[] currentTexts;

        private readonly string[] texts1 =
        {
            "Welcome to Projet Destruction !",
            "In this project, you will be able to build structures, and test their resistance.",
            "Then, you can DESTROY them with a hammer and bombs.",
            "First, check the \"Tutorial\" tab. There's the controls there. Don't panic, I will remind you of the keys when they are needed. Just take a look at them.",
            "You can also check the [More] button if you want to take a look at the description of the more \"advanced\" features. We will test those together though.",
            "Press [Next] when you're done.",
            "Ok ! It's finally time to play ! Hit the \"play\" tab.",
            "First, name your world with the dedicated field.",
            "Then, you can chose a template. We'll start with an empty world. Go ahead and enable the template. Then, click on it and select \"vide\" on the dropdown and create the world.",
            "Click \"create\" and then, select it from the world selection and hit play !"
        };

        private readonly string[] texts2 =
        {
            "As you can see, you start with a hammer in the hands. This is called \"play mode\" We'll start by building something. That's done in \"edit mode\".",
            "Press [Esc] to open the pause menu and click tne [Edit] button.",
            "You are now in  \"edit mode\". We'll build a structure. ",
            "Press [E] to access your inventory and head to the \"Structures\" tab. Enter a name and create the structure.",
            "You'll build using [RIGHT CLICK] and destroy using [LEFT CLICK].",
            "Before you start building, place your first voxel with [ALT] + [RIGHT CLICK] to make it an anchor. That's what defines the base of the structure.",
            "You must have seen the voxel menu when visiting the inventory. You can change the blocks you place there.",
            "Once you're done experimenting, I'll teach you a trick for building faster.",
            "This technique is used to build boxes. Simply place the two opposite corners of the box you want to build.",
            "Then, press [M] to enter Mass Build Mode� and drag click with [LEFT CLICK].",
            "Once the desired area is selected, press [B] to build !",
            "That's it for now. Go back to the main menu using \"Save & Exit\" in the pause menu once you're done. There's just one small thing left."
        };

        private readonly string[] texts3 =
        {
            "Now that you have done it once, you can do it again. Create a world, but this time, with the template \"maisonette\". We'll meet again in the world."
        };

        private readonly string[] texts4 =
        {
            "We'll explode this house. Using the scroll wheel, select the bombs. Then, press [Z] to enter slow motion.",
            "Aim at the house, and SHOOT !",
            "If it didn't make an impressive explosion, do it again.",
            "That's it ! To exit the tutorial, return to the main menu or press the skip button. It will not come back unless you press the button in the \"Tutorial\" tab."
        };

        private float delay;
        private int dialogIndex;
        private float reset;

        // Start is called before the first frame update
        void Start()
        {
            bool activate = true;
            if (PlayerPrefs.GetInt("TutoPlay2Done") == 1) activate = false;
            else if (PlayerPrefs.GetInt("TutoMenu2Done") == 1) {
                PlayerPrefs.SetInt("TutoPlay2Done", 1);
                currentTexts = texts4;
            }
            else if (PlayerPrefs.GetInt("TutoPlay1Done") == 1) {
                PlayerPrefs.SetInt("TutoMenu2Done", 1);
                currentTexts = texts3;
            }
            else if (PlayerPrefs.GetInt("TutoMenu1Done") == 1) {
                PlayerPrefs.SetInt("TutoPlay1Done", 1);
                currentTexts = texts2;
            }
            else if (PlayerPrefs.GetInt("TutoMenu1Done") == 0) {
                PlayerPrefs.SetInt("TutoMenu1Done", 1);
                currentTexts = texts1;
            }
            if (currentTexts.IsUnityNull()) currentTexts = texts1;
            delay = CalculateDelay(currentTexts[dialogIndex]);
            gameObject.SetActive(activate);
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.N)) Next();
            if (Input.GetKeyDown(KeyCode.H)) Hide();
            if (visualText.enabled) visualText.text = currentTexts[dialogIndex].Substring(0, Mathf.Min((int)Mathf.Round((Time.timeSinceLevelLoad - reset) / delay), currentTexts[dialogIndex].Length));
        }

        private float CalculateDelay(string str)
        {
            return Mathf.Max(5f / str.Length, 0.03f);
        }

        public void Next()
        {
            if (dialogIndex >= currentTexts.Length - 1) return;
            dialogIndex++;
            CalculateDelay(currentTexts[dialogIndex]);
            reset = Time.timeSinceLevelLoad;
        }

        public void Hide()
        {
            pane.enabled = !pane.enabled;
            visualText.enabled = !visualText.enabled;
            nextButton.SetActive(!nextButton.activeSelf);
            skipButton.SetActive(!skipButton.activeSelf);
            hideText.text = pane.enabled ? "Hide (H)" : "Show tutorial (H)";
        }

        public void DoTutorial()
        {
            PlayerPrefs.SetInt("TutoMenu1Done", 1);
            PlayerPrefs.SetInt("TutoPlay1Done", 0);
            PlayerPrefs.SetInt("TutoMenu2Done", 0);
            PlayerPrefs.SetInt("TutoPlay2Done", 0);
            currentTexts = texts1;
            dialogIndex = 0;
            gameObject.SetActive(true);
        }

        public void SkipTutorial()
        {
            PlayerPrefs.SetInt("TutoMenu1Done", 1);
            PlayerPrefs.SetInt("TutoPlay1Done", 1);
            PlayerPrefs.SetInt("TutoMenu2Done", 1);
            PlayerPrefs.SetInt("TutoPlay2Done", 1);
            gameObject.SetActive(false);
        }
    }
}
