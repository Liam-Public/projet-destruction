using System;
using Managers;
using Menus;
using Mesh;
using Rendering;
using Strategies.Interactions;
using Strategies.Movement;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Voxels;

namespace Player
{
    [RequireComponent(typeof(CameraController))]
    public class PlayerManager : MonoBehaviour
    {
        [NonSerialized] public static PlayerManager instance;
    
        [Header("General Settings")]
        public Gradient cursorGradient;
        public float maxInteractionDistance = 30f;
        public GameObject playerCamera;
        public GameObject hand;

        [Header("General Attributes")]
        public CharacterController characterController;
        public PlayerAnimation playerAnimation;

        public Button saveButton;


        [Header("Playing Mode Settings")]
        public float playerStrength;
        public float playWalkSpeed;
        public float playRunSpeed;
        public float playJumpForce;
        public float crouchHeightMultiplier;

        public float bombThrowStrength;
        public float handToolStrength;

        [Header("Playing Mode Attributes")]

        public GameObject bomb;
        public GameObject hammer;
        public GameObject throwingBomb;

        public TextMeshProUGUI currentToolNameText;
        public GameObject toolPanel;
        public Image hammerSelected;
        public Image handSelected;
        public Image bombSelected;

        public GameObject currentVoxelDisplay;
        public TextMeshProUGUI currentVoxelName;
        public RawImage currentVoxelImage;


        [Header("Edit Mode Settings")]
        public float editWalkSpeed;
        public float editRunSpeed;

        [Header("MBM Settings")] 
        public MeshFilter mbmFilter;


        //Hidden
        [NonSerialized] private bool isHoldingSpeed;
        [NonSerialized] public bool isSpeeding;
        [NonSerialized] private int speedingMode;
        [NonSerialized] public Voxel currentVoxel;

        //Private
        // ReSharper disable once InconsistentNaming
        private bool RGBCursor;
        private PlayModes currentMode;
        private BaseInteractionHandler interactionHandler;
        private BaseMovementHandler movementHandler;
        private PlayerInputActions playerActions;

        private void Awake()
        {
            instance = this;

            playerActions = new PlayerInputActions();
            Settings.instance.onSprintModeChanged.AddListener(speedMode => speedingMode = speedMode);
            Settings.instance.onRGBCursorChanged.AddListener(state => RGBCursor = state);

            // Select foundation by default
            // PlayerSelection.instance.SelectVoxelObject(WorldManager.instance.foundationObject);

            // Initialize current voxel GUI display
            PreviewRenderer.onPreviewsRendered.AddListener(() =>
            {
                currentVoxelImage.texture = PreviewRenderer.voxelTextures[currentVoxel.type];
                currentVoxelName.text = currentVoxel.name;
            });
        
            // Default play mode
            SwitchMode(PlayModes.Play);   
        }
    


        private void Start()
        {
            currentVoxel = VoxelData.FetchVoxelByType(Voxel.Type.Stone);
            Respawn();
        }
    


        private void Update()
        {
            PlayerSelection selection = PlayerSelection.instance;

            if (gameObject.transform.position.y <= -500)
                Respawn();

            selection.UpdateSelection(playerCamera.transform.position, playerCamera.transform.forward, maxInteractionDistance);
            WorldManager.instance.RefreshAllMaterials();

            // Activate MBM
            if (Input.GetKeyDown(KeyCode.M) && (currentMode == PlayModes.Edit || currentMode == PlayModes.MBM))
                SwitchMode(currentMode == PlayModes.MBM ? PlayModes.Edit : PlayModes.MBM);      

            // Debug features
            if (Input.GetKeyDown(KeyCode.R))
                LineManager.instance.renderLines = !LineManager.instance.renderLines;


            // cursor
            if(selection.isValid)
            {
                // if (selection.selectedVoxelObject.transform.rotation.normalized.Equals(selection.chunkMesh.voxelObject.transform.rotation.normalized) || currentMode == PlayModes.Play)
                Color color = RGBCursor ? cursorGradient.Evaluate(((float)Math.Sin(Time.time * 2) + 1f) / 2f) : Color.white;
                LineManager.instance.DrawSquare(selection.chunkMesh.voxelObject.WorldToClosestVoxelCenter(selection.positionIn),
                    selection.normal, color, LineObject.LineState.EphemeralImmortal, selection.chunkMesh.transform.rotation);
            }

            interactionHandler.HandleInputs();
            movementHandler.HandleInputs();
        }



        //--------------------| GENERAL |--------------------//

        public void Respawn()
        {
            Vector3Int worldDimension = WorldManager.instance.worldDimension;

            float playerRadius = characterController.radius;
            Vector3 spawnPosition = Vector3.zero;

            for (int x = -1; x <= 1; ++x)
            for (int z = -1; z <= 1; ++z)
            {
                Vector3 raycastOrigin = worldDimension / 2
                                        + new Vector3(playerRadius * x, 0f, playerRadius * z);

                Physics.Raycast(raycastOrigin, Vector3.down, out RaycastHit hit, raycastOrigin.y);

                if(hit.collider)
                {
                    Vector3 hitPosition = hit.point + hit.normal * 0.01f;
                    if (hitPosition.y > spawnPosition.y)
                        spawnPosition = hitPosition;
                }
            }

            if (spawnPosition == Vector3.zero)
                spawnPosition = new Vector3(worldDimension.x / 2f, worldDimension.y, worldDimension.z / 2f);

            characterController.Move(Vector3.zero);
            characterController.enabled = false;
            gameObject.transform.position = spawnPosition;
            characterController.enabled = true;
        }



        //--------------------| PLAY MODE HANDLING |--------------------//
        public bool IsCurrentMode(PlayModes modeToCheck) => currentMode == modeToCheck;
        public PlayModes GetCurrentMode() => currentMode;

        public void SwitchMode(PlayModes mode)
        {
            DisableInputs();

            currentMode = mode;
            switch (mode)
            {
                case PlayModes.Play:
                    interactionHandler = new PlayingModeInteractionHandler();
                    movementHandler = new PlayingModeMovementHandler();
                    break;
                case PlayModes.Edit:
                    interactionHandler = new EditModeInteractionHandler();
                    movementHandler = new EditModeMovementHandler();
                    break;
                case PlayModes.MBM:
                    interactionHandler = new MBMInteractionHandler();
                    movementHandler = new EditModeMovementHandler();
                    break;
                default:
                    Debug.LogError("Mode invalide: " + mode); 
                    break;
            }

            // Jank
            bool isPlayMode = currentMode == PlayModes.Play;
            saveButton.interactable = !isPlayMode;

            EnableInputs();
        }



        //--------------------| ENABLE / DISABLE |--------------------//

        public void EnableInputs()
        {
            interactionHandler?.Enable();
            movementHandler?.Enable();
        }
    
        public void DisableInputs()
        {
            interactionHandler?.Disable();
            movementHandler?.Disable();
        }



        private void OnEnable()
        {
            playerActions.Player.Run.performed += OnSpeeding;
            playerActions.Player.Run.Enable();

            interactionHandler.Enable();
            movementHandler.Enable();
        }

        private void OnDisable()
        {
            playerActions.Player.Run.Disable();

            interactionHandler.Disable();
            movementHandler.Enable();
        }



        //--------------------| CALLBACKS |--------------------//

        private void OnSpeeding(InputAction.CallbackContext context)
        {
            isHoldingSpeed = !isHoldingSpeed;

            if(speedingMode == 0) // Toggle
                isSpeeding = isHoldingSpeed ? !isSpeeding : isSpeeding;
            else if(speedingMode == 1) // Hold
                isSpeeding = isHoldingSpeed;
        }



        //--------------------| HELPER |--------------------//

        /// <summary>
        ///     Casts a ray from the player to point B using a direction, but actually returns a voxel
        /// </summary>
        public Voxel RaycastVoxel(Vector3 direction)
        {
            Physics.Raycast(playerCamera.transform.position, direction, out RaycastHit hit, maxInteractionDistance);
            if (hit.collider)
            {
                hit.collider.TryGetComponent(out ChunkMesh chunkMesh);
                if (chunkMesh)
                {
                    chunkMesh.voxelObject.GetVoxel(
                        chunkMesh.voxelObject.WorldToObjectRelative(hit.point + direction * 0.25f), 
                        out Voxel voxel);
                    return voxel;
                }
            }
        
            return VoxelData.FetchVoxelByType(Voxel.Type.Air);
        }
    }
}
