using System;
using UnityEngine;
using XFootyTactics.Core;

namespace XFootyTactics.Teams
{
    public enum PlayerRole
    {
        Goalkeeper,
        Defender,
        Midfielder,
        Forward
    }

    [Serializable]
    public class PlayerDefinition
    {
        [SerializeField] private string displayName;
        [SerializeField] private PlayerRole role;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private int baseStamina = 80;
        [SerializeField] private int baseMorale = 50;
        [SerializeField] private HexCoordinate startingCoordinate;

        public string DisplayName => displayName;
        public PlayerRole Role => role;
        public PlayerStats Stats => stats;
        public int BaseStamina => baseStamina;
        public int BaseMorale => baseMorale;
        public HexCoordinate StartingCoordinate => startingCoordinate;

        public PlayerDefinition(string name, PlayerRole playerRole, PlayerStats playerStats, HexCoordinate coordinate, int stamina = 80, int morale = 50)
        {
            displayName = name;
            role = playerRole;
            stats = playerStats;
            startingCoordinate = coordinate;
            baseStamina = stamina;
            baseMorale = morale;
        }
    }

    public class PlayerRuntimeState
    {
        public PlayerDefinition Definition { get; }
        public HexCoordinate Position { get; private set; }
        public int Stamina { get; private set; }
        public int Morale { get; private set; }
        public bool HasBall { get; private set; }

        public bool IsExhausted => Stamina <= 0;

        public PlayerRuntimeState(PlayerDefinition definition)
        {
            Definition = definition;
            Position = definition.StartingCoordinate;
            Stamina = definition.BaseStamina;
            Morale = definition.BaseMorale;
        }

        public void ResetForKickOff(HexCoordinate coordinate, bool hasBall)
        {
            Position = coordinate;
            Stamina = Definition.BaseStamina;
            Morale = Definition.BaseMorale;
            HasBall = hasBall;
        }

        public void SetPosition(HexCoordinate coordinate)
        {
            Position = coordinate;
        }

        public void AdjustStamina(int delta)
        {
            Stamina = Mathf.Clamp(Stamina + delta, 0, 120);
        }

        public void AdjustMorale(int delta)
        {
            Morale = Mathf.Clamp(Morale + delta, 0, 120);
        }

        public void SetBallState(bool hasBall)
        {
            HasBall = hasBall;
        }
    }
}
