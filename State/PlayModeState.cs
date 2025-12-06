using System;
using System.Collections.Generic;
using UnityEngine;
using DuneArena.Buildings;

namespace DuneArena.State
{
    /// <summary>
    /// Normal gameplay state where buildings produce resources.
    /// Players can observe their base and enter build mode.
    /// </summary>
    public class PlayModeState : IGameState
    {
        private const string StateNameValue = "Play Mode";

        private readonly List<IBuilding> activeBuildings;
        private readonly Action onEnterBuildMode;

        public string StateName => StateNameValue;

        public PlayModeState(List<IBuilding> buildings, Action enterBuildModeCallback)
        {
            activeBuildings = buildings ?? new List<IBuilding>();
            onEnterBuildMode = enterBuildModeCallback;
        }

        public void Enter()
        {
            Debug.Log("Entered Play Mode");
        }

        public void Exit()
        {
            Debug.Log("Exited Play Mode");
        }

        public void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                onEnterBuildMode?.Invoke();
            }
        }

        public void UpdateState(float deltaTime)
        {
        }
    }
}
