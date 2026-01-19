using UnityEngine.UI;
using UnityEngine;
using Rendering;
using Managers;
using Menus.Elements;
using Voxels;
using Player;

namespace Menus
{
    /// <summary>
    /// The inventory/structure panel in the game
    /// </summary>
    public class GameMenu : MonoBehaviour
    {
        [Header("Menu Tabs")]
        [SerializeField] private GameObject inventoryTab;
        [SerializeField] private GameObject structuresTab;

        [Header("ContentPanes")]
        [SerializeField] private GameObject inventoryPane;
        [SerializeField] private GameObject structurePane;

        [Header("Prefabs")]
        [SerializeField] private GameObject inventoryObject;
        [SerializeField] private GameObject structureObject;

        // Private attributes
        private GameObject selectedTab;
        private string structureName;
        private VoxelObject toggledStructure;

        // Selection;
        private CurrentWindow currentWindow;
        private StructureObject selectedStructure;
        private InventoryObject selectedVoxel;

        private static GameMenu instance { set; get; }

        private void Awake() => Initialize();

        private void Initialize()
        {
            if (instance == null)
                instance = this;

            currentWindow = CurrentWindow.Inventory;
            PopulateVoxels();
            LoadCurrentWindow();
        }


        public void OnBecameVisible() => LoadCurrentWindow();

        private void LoadCurrentWindow()
        {
            switch (currentWindow)
            {
                case CurrentWindow.Inventory:
                    OnInventoryTab();
                    break;
                case CurrentWindow.Structure:
                    OnStructuresTab();
                    RefreshStructureTab();
                    break;
            }
        }

        private void OnEnable()
        {
            RefreshStructureTab();
        }

        private void PopulateVoxels()
        {
            KillAllChildren(inventoryPane);

            for (int i = 0; i < VoxelData.GetVoxelCount(); i++)
            {
                Voxel voxel = VoxelData.GetVoxelAtIndex(i);
                InitInventoryObject(voxel);
            }
        }

        private void InitInventoryObject(Voxel voxel)
        {
            PlayerManager playerManager = PlayerManager.instance;
            
            // Create voxel item
            GameObject currentVoxelItem = Instantiate(inventoryObject, inventoryPane.transform);
            currentVoxelItem.name = voxel.name;

            // Assign voxel preview 
            InventoryObject inventoryObjectScript = currentVoxelItem.GetComponent<InventoryObject>();
            inventoryObjectScript.InitObject(voxel.name, PreviewRenderer.voxelTextures[voxel.type]);

            Toggle voxelToggle = currentVoxelItem.GetComponent<Toggle>();
            voxelToggle.onValueChanged.AddListener((selected) =>
            {
                if (selected)
                {
                    playerManager.currentVoxel = voxel;

                    // Handle selection visuals
                    if (selectedVoxel != null)
                        selectedVoxel.Select(false);

                    // Update current voxel display
                    PlayerManager.instance.currentVoxelName.text = voxel.name;
                    PlayerManager.instance.currentVoxelImage.texture = PreviewRenderer.voxelTextures[voxel.type];

                    selectedVoxel = inventoryObjectScript;
                    selectedVoxel.Select(true);
                }
            });

            if (playerManager.currentVoxel == voxel)
            {
                selectedVoxel = inventoryObjectScript;
                selectedVoxel.Select(true);
            }

        }

        

        private void InitStructure(VoxelObject voxelObject)
        {

            // Create structure item
            GameObject currentStructureItem = Instantiate(structureObject, structurePane.transform);
            currentStructureItem.name = voxelObject.name;

            // Initialize structure object
            StructureObject structureObjectScript = currentStructureItem.GetComponent<StructureObject>();
            structureObjectScript.Initialize(voxelObject.name);

            // Assign callbacks
            Toggle structureToggle = currentStructureItem.GetComponent<Toggle>();
            structureToggle.onValueChanged.AddListener((selected) =>
            {
                if (selected)
                {
                    // Select new
                    PlayerSelection.instance.SelectVoxelObject(voxelObject);

                    toggledStructure = voxelObject;

                    // Handle selection visuals
                    if (selectedStructure != null)
                        selectedStructure.Select(false);

                    selectedStructure = structureObjectScript;
                    selectedStructure.Select(true);
                }
            });

            Button deleteButton = currentStructureItem.GetComponentInChildren<Button>();

            if (voxelObject.isFoundation)
                Destroy(deleteButton.gameObject);
            else 
            {
                deleteButton.onClick.AddListener(() => {
                    WorldManager.instance.RemoveObjectFromWorld(voxelObject);
                    RefreshStructureTab();
                });
            }

            if(PlayerSelection.instance.IsSelecting(voxelObject))
            {
                selectedStructure = structureObjectScript;
                selectedStructure.Select(true);
            }
        }



        private void RefreshStructureTab()
        {
            KillAllChildren(structurePane);
            InitStructure(WorldManager.instance.foundationObject);
            foreach (var voxelObject in WorldManager.instance.voxelObjects)
            {
                InitStructure(voxelObject);
            }
        }



        //--------------------| TABS CALLBACKS |--------------------//

        /// <summary>
        ///     Called when the inventory tab is loaded
        /// </summary>
        public void OnInventoryTab()
        {
            currentWindow = CurrentWindow.Inventory;

            SelectTab(inventoryTab);
        }

        /// <summary>
        ///     Called when the Structure tab is loaded
        /// </summary>
        public void OnStructuresTab()
        {
            currentWindow = CurrentWindow.Structure;

            SelectTab(structuresTab);
            RefreshStructureTab();
        }



        public void OnFillStructureName(string structureName) => this.structureName = structureName;

        public void OnAddStructure()
        {
            if (string.IsNullOrEmpty(structureName)) return;
            WorldManager.instance.AddObjectToWorld(structureName, WorldManager.instance.foundationObject.transform.position, null);
            RefreshStructureTab();
        }

        public void OnRenameStructure()
        {
            if (string.IsNullOrEmpty(structureName)) return;
            toggledStructure.name = structureName;
            RefreshStructureTab();
        }



        //--------------------| HELPERS |--------------------//

        private void SelectTab(GameObject tab)
        {
            if (selectedTab != null)
                selectedTab.SetActive(false);

            selectedTab = tab;
            selectedTab.SetActive(true);
        }

        private void KillAllChildren(GameObject parent)
        {
            foreach (Transform child in parent.transform)     
                Destroy(child.gameObject);
        }

        private enum CurrentWindow
        {
            Inventory,
            Structure
        }
    }
}