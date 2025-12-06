using UnityEngine;
using UnityEngine.UI;
using DuneArena.Buildings;
using DuneArena.Core;
using DuneArena.State;

namespace DuneArena.UI
{
    /// <summary>
    /// UI component for the building selection menu.
    /// Displays available buildings and their costs.
    /// </summary>
    public class BuildMenuUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private Button harvesterButton;
        [SerializeField] private Button windTrapButton;
        [SerializeField] private Button refineryButton;
        [SerializeField] private Button barracksButton;

        [Header("Button Text")]
        [SerializeField] private Text harvesterText;
        [SerializeField] private Text windTrapText;
        [SerializeField] private Text refineryText;
        [SerializeField] private Text barracksText;

        private IBuildingFactory buildingFactory;
        private GameStateController stateController;

        private void Start()
        {
            InitializeReferences();
            SetupButtonListeners();
            UpdateButtonText();
        }

        private void Update()
        {
            UpdateMenuVisibility();
            UpdateButtonInteractability();
        }

        private void InitializeReferences()
        {
            var gameManager = GameManager.Instance;
            if (gameManager != null)
            {
                buildingFactory = gameManager.BuildingFactory;
                stateController = gameManager.StateController;
            }
        }

        private void SetupButtonListeners()
        {
            SetupButton(harvesterButton, BuildingType.SpiceHarvester);
            SetupButton(windTrapButton, BuildingType.WindTrap);
            SetupButton(refineryButton, BuildingType.Refinery);
            SetupButton(barracksButton, BuildingType.Barracks);
        }

        private void SetupButton(Button button, BuildingType type)
        {
            if (button != null)
            {
                button.onClick.AddListener(() => OnBuildingButtonClicked(type));
            }
        }

        private void OnBuildingButtonClicked(BuildingType type)
        {
            if (stateController == null)
            {
                return;
            }

            if (stateController.CurrentState is BuildModeState buildState)
            {
                buildState.SelectBuilding(type);
            }
        }

        private void UpdateMenuVisibility()
        {
            if (menuPanel == null || stateController == null)
            {
                return;
            }

            bool isInBuildMode = stateController.IsInState<BuildModeState>();
            menuPanel.SetActive(isInBuildMode);
        }

        private void UpdateButtonInteractability()
        {
            if (buildingFactory == null)
            {
                return;
            }

            UpdateButtonState(harvesterButton, BuildingType.SpiceHarvester);
            UpdateButtonState(windTrapButton, BuildingType.WindTrap);
            UpdateButtonState(refineryButton, BuildingType.Refinery);
            UpdateButtonState(barracksButton, BuildingType.Barracks);
        }

        private void UpdateButtonState(Button button, BuildingType type)
        {
            if (button != null)
            {
                button.interactable = buildingFactory.CanAffordBuilding(type);
            }
        }

        private void UpdateButtonText()
        {
            if (buildingFactory == null)
            {
                return;
            }

            UpdateBuildingButtonText(harvesterText, "Harvester", BuildingType.SpiceHarvester);
            UpdateBuildingButtonText(windTrapText, "Wind Trap", BuildingType.WindTrap);
            UpdateBuildingButtonText(refineryText, "Refinery", BuildingType.Refinery);
            UpdateBuildingButtonText(barracksText, "Barracks", BuildingType.Barracks);
        }

        private void UpdateBuildingButtonText(Text textComponent, string buildingName, BuildingType type)
        {
            if (textComponent == null)
            {
                return;
            }

            int spiceCost = buildingFactory.GetBuildingSpiceCost(type);
            int powerCost = buildingFactory.GetBuildingPowerCost(type);

            string costText = FormatCostText(spiceCost, powerCost);
            textComponent.text = $"{buildingName}\n{costText}";
        }

        private string FormatCostText(int spiceCost, int powerCost)
        {
            if (spiceCost == 0 && powerCost == 0)
            {
                return "Free";
            }

            string result = "";
            if (spiceCost > 0)
            {
                result += $"{spiceCost} Spice";
            }
            if (powerCost > 0)
            {
                if (result.Length > 0)
                {
                    result += ", ";
                }
                result += $"{powerCost} Power";
            }

            return result;
        }
    }
}
