using UnityEngine;
using UnityEngine.UI;
using DuneArena.Core;
using DuneArena.State;

namespace DuneArena.UI
{
    /// <summary>
    /// Controls the main game HUD.
    /// Manages state display and mode switching buttons.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text gameModeText;
        [SerializeField] private Button buildModeButton;
        [SerializeField] private Text instructionsText;

        [Header("Instructions")]
        [SerializeField] private string playModeInstructions = "Press B to enter Build Mode";
        [SerializeField] private string buildModeInstructions = "1-4: Select Building | Click: Place | B/Esc: Exit";

        private GameStateController stateController;

        private void Start()
        {
            InitializeReferences();
            SetupButtonListeners();
            SubscribeToStateChanges();
        }

        private void OnDestroy()
        {
            UnsubscribeFromStateChanges();
        }

        private void InitializeReferences()
        {
            var gameManager = GameManager.Instance;
            if (gameManager != null)
            {
                stateController = gameManager.StateController;
            }
        }

        private void SetupButtonListeners()
        {
            if (buildModeButton != null)
            {
                buildModeButton.onClick.AddListener(OnBuildModeButtonClicked);
            }
        }

        private void SubscribeToStateChanges()
        {
            if (stateController != null)
            {
                stateController.OnStateChanged += OnGameStateChanged;
                UpdateDisplay(stateController.CurrentState);
            }
        }

        private void UnsubscribeFromStateChanges()
        {
            if (stateController != null)
            {
                stateController.OnStateChanged -= OnGameStateChanged;
            }
        }

        private void OnBuildModeButtonClicked()
        {
            var gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                return;
            }

            if (stateController.IsInState<PlayModeState>())
            {
                gameManager.EnterBuildMode();
            }
            else
            {
                gameManager.EnterPlayMode();
            }
        }

        private void OnGameStateChanged(IGameState newState)
        {
            UpdateDisplay(newState);
        }

        private void UpdateDisplay(IGameState currentState)
        {
            UpdateGameModeText(currentState);
            UpdateInstructionsText(currentState);
            UpdateBuildModeButton(currentState);
        }

        private void UpdateGameModeText(IGameState state)
        {
            if (gameModeText == null || state == null)
            {
                return;
            }

            gameModeText.text = state.StateName;
        }

        private void UpdateInstructionsText(IGameState state)
        {
            if (instructionsText == null)
            {
                return;
            }

            if (state is PlayModeState)
            {
                instructionsText.text = playModeInstructions;
            }
            else if (state is BuildModeState)
            {
                instructionsText.text = buildModeInstructions;
            }
        }

        private void UpdateBuildModeButton(IGameState state)
        {
            if (buildModeButton == null)
            {
                return;
            }

            Text buttonText = buildModeButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = state is PlayModeState ? "Build" : "Cancel";
            }
        }
    }
}
