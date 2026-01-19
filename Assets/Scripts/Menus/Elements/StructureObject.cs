using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menus.Elements
{
    /// <summary>
    /// The button in the inventory on which you click to select a structure
    /// </summary>
    public class StructureObject : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI structureNameText;
        [SerializeField] private Image border;

        public void Initialize(string name) => structureNameText.text = name;

        public void Select(bool state) => border.color = state ? new Color32(33, 191, 75, 255) : Color.white;
    }
}
