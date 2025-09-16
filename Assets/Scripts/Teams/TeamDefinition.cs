using System;
using System.Collections.Generic;
using UnityEngine;
using XFootyTactics.Core;

namespace XFootyTactics.Teams
{
    [Serializable]
    public class TeamDefinition
    {
        [SerializeField] private string displayName;
        [SerializeField] private Color primaryColor = Color.blue;
        [SerializeField] private Color secondaryColor = Color.white;
        [SerializeField] private List<PlayerDefinition> players = new();

        public string DisplayName => displayName;
        public Color PrimaryColor => primaryColor;
        public Color SecondaryColor => secondaryColor;
        public IReadOnlyList<PlayerDefinition> Players => players;

        public TeamDefinition(string name)
        {
            displayName = name;
        }

        public void SetColors(Color primary, Color secondary)
        {
            primaryColor = primary;
            secondaryColor = secondary;
        }

        public void AddPlayer(PlayerDefinition definition)
        {
            players.Add(definition);
        }
    }

    public class TeamRuntimeState
    {
        public TeamDefinition Definition { get; }
        public List<PlayerRuntimeState> Players { get; } = new();
        public int Score { get; private set; }
        public bool IsHumanControlled { get; set; }

        public TeamRuntimeState(TeamDefinition definition)
        {
            Definition = definition;
            foreach (var player in definition.Players)
            {
                Players.Add(new PlayerRuntimeState(player));
            }
        }

        public void ResetForKickOff(bool startsWithBall, bool homeSide)
        {
            for (var i = 0; i < Players.Count; i++)
            {
                var hasBall = startsWithBall && i == 3; // midfielder starts with the ball by default
                var baseCoordinate = Players[i].Definition.StartingCoordinate;
                var coordinate = homeSide ? baseCoordinate : new HexCoordinate(-baseCoordinate.Q, -baseCoordinate.R);
                Players[i].ResetForKickOff(coordinate, hasBall);
            }
        }

        public void AddGoal()
        {
            Score++;
        }
    }
}
