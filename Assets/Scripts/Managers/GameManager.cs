using UnityEngine.SceneManagement;
using UnityEngine;
using Rendering;
using Voxels;
using Menus;
using Player;

namespace Managers
{
    /// <summary>
    /// The class responsible for applying settings and starting the game
    /// </summary>
    [RequireComponent(typeof(WorldManager))]
    public class GameManager : MonoBehaviour
    {
        public static GameManager instance { private set; get; }

        [Header("Settings")]
        [SerializeField] public float tensileGradientStrength = 0.5f;
        [SerializeField] public float compressiveGradientStrength = 0.5f;

        [Header("Attributes")]
        [SerializeField] private WorldManager worldManager;
        [SerializeField] private Settings settings;

        private void Awake()
        {
            instance = this;

            PlayerSelection.InitializeInstance();

            if(PreviewRenderer.voxelTextures.Count == 0)
                SceneManager.LoadScene("CubeRender", LoadSceneMode.Additive);

            VoxelData.InitVoxels();
            worldManager.Initialize();
            settings.Initialize();
        }

        private void Start()
        {
            settings.Apply();
        }
    }
}