using System.Collections.Generic;
using UnityEngine;
using XFootyTactics.Core;

namespace XFootyTactics.Field
{
    /// <summary>
    /// Configuration values for the 7v7 hex pitch, stamina rules and match pacing.
    /// Values lean towards arcade pacing to keep matches short for mobile.
    /// </summary>
    [CreateAssetMenu(fileName = "FieldConfig", menuName = "X-Football/Field Config", order = 0)]
    public class FieldConfig : ScriptableObject
    {
        [Header("Pitch Layout")]
        [SerializeField] private int halfWidth = 6;
        [SerializeField] private int halfHeight = 4;
        [SerializeField] private float hexSize = 1.1f;
        [SerializeField] private float cellElevation = 0.02f;

        [Header("Match Loop")]
        [SerializeField] private int actionsPerTurn = 3;
        [SerializeField] private int turnsPerHalf = 6;
        [SerializeField] private int staminaRegenPerTurn = 12;
        [SerializeField] private int staminaMoveCost = 6;
        [SerializeField] private int staminaPassCost = 5;
        [SerializeField] private int staminaShootCost = 8;
        [SerializeField] private int staminaTackleCost = 7;

        [Header("Morale")] 
        [SerializeField] private int moraleGainOnSuccess = 5;
        [SerializeField] private int moraleLossOnFail = 6;
        [SerializeField] private int moraleMax = 100;
        [SerializeField] private int moraleMin = 0;

        public int HalfWidth => halfWidth;
        public int HalfHeight => halfHeight;
        public float HexSize => hexSize;
        public float CellElevation => cellElevation;

        public int ActionsPerTurn => actionsPerTurn;
        public int TurnsPerHalf => turnsPerHalf;
        public int StaminaRegenPerTurn => staminaRegenPerTurn;
        public int StaminaMoveCost => staminaMoveCost;
        public int StaminaPassCost => staminaPassCost;
        public int StaminaShootCost => staminaShootCost;
        public int StaminaTackleCost => staminaTackleCost;

        public int MoraleGainOnSuccess => moraleGainOnSuccess;
        public int MoraleLossOnFail => moraleLossOnFail;
        public int MoraleMax => moraleMax;
        public int MoraleMin => moraleMin;

        /// <summary>
        /// Creates an in-memory instance that uses the default serialized values. This allows
        /// the game to bootstrap itself without requiring an asset to be present in the project.
        /// </summary>
        public static FieldConfig CreateRuntimeInstance()
        {
            var config = CreateInstance<FieldConfig>();
            config.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return config;
        }

        public IEnumerable<HexCoordinate> EnumeratePitch()
        {
            for (var q = -halfWidth; q <= halfWidth; q++)
            {
                for (var r = -halfHeight; r <= halfHeight; r++)
                {
                    var s = -q - r;
                    if (Mathf.Abs(s) <= halfWidth)
                    {
                        yield return new HexCoordinate(q, r);
                    }
                }
            }
        }

        public bool IsInsidePitch(HexCoordinate coordinate)
        {
            if (Mathf.Abs(coordinate.Q) > halfWidth) return false;
            if (Mathf.Abs(coordinate.R) > halfHeight) return false;
            return Mathf.Abs(coordinate.S) <= halfWidth;
        }

        public int HomeGoalLine => -halfWidth;
        public int AwayGoalLine => halfWidth;
    }
}
