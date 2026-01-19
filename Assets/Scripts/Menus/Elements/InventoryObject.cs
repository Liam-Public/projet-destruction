using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menus.Elements
{
    /// <summary>
    /// The button in the inventory on which you click to select a voxel
    /// </summary>
    public class InventoryObject : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI voxelNameText;
        [SerializeField] private RawImage previewImage;
        [SerializeField] private Image border;

        public void InitObject(string objectName, Texture2D previewTexture)
        {
            voxelNameText.text = objectName;
            previewImage.texture = previewTexture;
        }

        public void Select(bool state) => border.color = state ? new Color32(33, 191, 75, 255) : Color.white;
    }
}
