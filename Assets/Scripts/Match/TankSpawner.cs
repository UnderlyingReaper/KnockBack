using System;
using System.Collections.Generic;
using Kickback.Core.Data;
using Kickback.Input;
using Kickback.Visuals;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kickback.Match
{
    /// <summary>
    /// Spawns tank prefabs at runtime and pairs each spawned tank with a specific
    /// InputDevice, Control Scheme, Spawn Point, and TankColor.
    /// </summary>
    public class TankSpawner : MonoBehaviour
    {
        [Header("Prefab & Arena")]
        [SerializeField] private GameObject tankPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField, Range(1, 4)] private int maxPlayers = 4;

        public IReadOnlyList<GameObject> SpawnedTanks => _spawnedTanks;

        private readonly List<GameObject> _spawnedTanks = new List<GameObject>();
        private readonly HashSet<Gamepad> _assignedGamepads = new HashSet<Gamepad>();
        private bool _keyboardP1Assigned;
        private bool _keyboardP2Assigned;

        /// <summary>
        /// Context menu action to spawn Player 1 on the shared Keyboard using the KeyboardP1 scheme.
        /// </summary>
        [ContextMenu("Spawn Keyboard P1")]
        public void SpawnKeyboardP1()
        {
            SpawnKeyboardPlayer(ref _keyboardP1Assigned, ControlSchemeOption.KeyboardP1);
        }

        /// <summary>
        /// Context menu action to spawn Player 2 on the shared Keyboard using the KeyboardP2 scheme.
        /// </summary>
        [ContextMenu("Spawn Keyboard P2")]
        public void SpawnKeyboardP2()
        {
            SpawnKeyboardPlayer(ref _keyboardP2Assigned, ControlSchemeOption.KeyboardP2);
        }

        /// <summary>
        /// Context menu action to find the first unassigned Gamepad in Gamepad.all and spawn a tank bound exclusively to it.
        /// </summary>
        [ContextMenu("Spawn Next Gamepad")]
        public void SpawnNextGamepad()
        {
            if (!Application.isPlaying) return;

            for (int i = 0; i < Gamepad.all.Count; i++)
            {
                Gamepad pad = Gamepad.all[i];
                if (_assignedGamepads.Contains(pad))
                    continue;

                if (SpawnTank(pad, ControlSchemeOption.Gamepad.ToString()) != null)
                    _assignedGamepads.Add(pad);

                return;
            }

            Debug.LogError($"[{nameof(TankSpawner)}] No unassigned Gamepad connected.", this);
        }

        /// <summary>
        /// Destroys all runtime-spawned tanks and resets keyboard/gamepad assignment tracking.
        /// </summary>
        [ContextMenu("Clear Spawned Tanks")]
        public void ClearSpawnedTanks()
        {
            if (!Application.isPlaying) return;

            foreach (GameObject obj in _spawnedTanks)
            {
                GameEvents.CallOnTankRemoved(obj);
                Destroy(obj);
            }

            _spawnedTanks.Clear();
            _assignedGamepads.Clear();
            _keyboardP1Assigned = false;
            _keyboardP2Assigned = false;
        }

        /// <summary>
        /// Instantiates a tank at the next spawn point, configures its LocalTankInput device + control scheme,
        /// and assigns its next TankColor.
        /// </summary>
        public GameObject SpawnTank(InputDevice device, string controlScheme)
        {
            if (!Application.isPlaying || _spawnedTanks.Count >= maxPlayers)
                return null;

            Transform spawnPoint = GetNextSpawnPoint();
            GameObject tank = Instantiate(tankPrefab, spawnPoint.position, spawnPoint.rotation);
            tank.name = $"Tank_P{_spawnedTanks.Count + 1}_{controlScheme}";

            tank.GetComponent<LocalTankInput>().Initialize(device, controlScheme);
            tank.GetComponent<TankColorizer>().SetColor(GetNextTankColor());

            _spawnedTanks.Add(tank);
            GameEvents.CallOnTankSpawned(tank);
            return tank;
        }

        private void SpawnKeyboardPlayer(ref bool assignedFlag, ControlSchemeOption scheme)
        {
            if (!Application.isPlaying || assignedFlag)
                return;

            if (SpawnTank(Keyboard.current, scheme.ToString()) != null)
                assignedFlag = true;
        }

        /// <summary>
        /// Selects the Transform to place the next spawned tank at.
        /// </summary>
        private Transform GetNextSpawnPoint()
        {
            return spawnPoints[_spawnedTanks.Count % spawnPoints.Length];
        }

        /// <summary>
        /// Maps the current player index (_spawnedTanks.Count) to the next TankColor (Red, Green, Blue, Yellow).
        /// </summary>
        private TankColor GetNextTankColor()
        {
            return (TankColor)(_spawnedTanks.Count % 4);
        }
    }
}
