using UnityEngine;

namespace Managers
{
    /// <summary>
    /// A class just for holding the different materials requiered by the different meshes
    /// </summary>
    public class MaterialManager : MonoBehaviour
    {
        public static MaterialManager instance { get; private set; }

        public Material voxelMaterial;
        public Material grayScaleMaterial;
        public Material previewMaterial;

        public void Awake() => instance = this;
    }
}