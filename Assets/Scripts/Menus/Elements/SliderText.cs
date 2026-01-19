using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menus.Elements
{
    /// <summary>
    /// A convenience class to have a slider updating the text of a text field.
    /// </summary>
    public class SliderText : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float displayMultiplier = 1;
        [SerializeField] private string valueUnit;

        [Header("Attributes")]
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private Slider slider;

        private void Start() => UpdateText(slider.value);
        public void UpdateText(float value) => valueText.text = (value * displayMultiplier).ToString("N1") + " " + valueUnit;
    }
}
