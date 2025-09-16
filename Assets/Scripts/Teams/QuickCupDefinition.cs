using System.Collections.Generic;
using UnityEngine;

namespace XFootyTactics.Teams
{
    /// <summary>
    /// Provides four themed squads for the quick cup mode using stylised stat spreads.
    /// </summary>
    public static class QuickCupDefinition
    {
        private static readonly string[] TeamNames =
        {
            "Metro Strikers",
            "Coast Guardians",
            "Highland Forge",
            "Solar Wings"
        };

        private static readonly Color[] PrimaryColors =
        {
            new Color(0.86f, 0.13f, 0.23f),
            new Color(0.08f, 0.45f, 0.72f),
            new Color(0.21f, 0.53f, 0.27f),
            new Color(0.91f, 0.57f, 0.1f)
        };

        private static readonly Color[] SecondaryColors =
        {
            new Color(0.94f, 0.94f, 0.94f),
            new Color(0.95f, 0.83f, 0.23f),
            new Color(0.86f, 0.86f, 0.86f),
            new Color(0.2f, 0.2f, 0.2f)
        };

        private static readonly PlayerRole[] FormationRoles =
        {
            PlayerRole.Goalkeeper,
            PlayerRole.Defender,
            PlayerRole.Defender,
            PlayerRole.Midfielder,
            PlayerRole.Midfielder,
            PlayerRole.Forward,
            PlayerRole.Forward
        };

        public static List<TeamDefinition> CreateDefaultTeams()
        {
            var teams = new List<TeamDefinition>();
            var layout = FormationLayouts.GetLayout(true);

            for (var i = 0; i < TeamNames.Length; i++)
            {
                var team = new TeamDefinition(TeamNames[i]);
                team.SetColors(PrimaryColors[i], SecondaryColors[i]);

                for (var slot = 0; slot < FormationRoles.Length; slot++)
                {
                    var stats = CreateStatsForRole(FormationRoles[slot], i, slot);
                    var baseStamina = 80 + Mathf.RoundToInt(RandomNoise(i, slot) * 10f);
                    var morale = 55 + Mathf.RoundToInt(RandomNoise(slot, i) * 8f);
                    var player = new PlayerDefinition($"{TeamNames[i]} #{slot + 1}", FormationRoles[slot], stats, layout[slot], baseStamina, morale);
                    team.AddPlayer(player);
                }

                teams.Add(team);
            }

            return teams;
        }

        private static PlayerStats CreateStatsForRole(PlayerRole role, int teamIndex, int slotIndex)
        {
            var baseValue = 60 + teamIndex * 5;
            switch (role)
            {
                case PlayerRole.Goalkeeper:
                    return new PlayerStats
                    {
                        Pace = baseValue - 10,
                        Passing = baseValue,
                        Shooting = baseValue - 20,
                        Tackling = baseValue + 5,
                        Control = baseValue + 10,
                        Vision = baseValue
                    }.Clamp();
                case PlayerRole.Defender:
                    return new PlayerStats
                    {
                        Pace = baseValue,
                        Passing = baseValue - 5,
                        Shooting = baseValue - 15,
                        Tackling = baseValue + 15,
                        Control = baseValue,
                        Vision = baseValue - 5
                    }.Clamp();
                case PlayerRole.Midfielder:
                    return new PlayerStats
                    {
                        Pace = baseValue + 5,
                        Passing = baseValue + 10,
                        Shooting = baseValue,
                        Tackling = baseValue,
                        Control = baseValue + 5,
                        Vision = baseValue + 10
                    }.Clamp();
                default:
                    return new PlayerStats
                    {
                        Pace = baseValue + 12,
                        Passing = baseValue + 2,
                        Shooting = baseValue + 15,
                        Tackling = baseValue - 5,
                        Control = baseValue + 5,
                        Vision = baseValue
                    }.Clamp();
            }
        }

        private static float RandomNoise(int seedA, int seedB)
        {
            var hash = (seedA * 73856093) ^ (seedB * 19349663);
            return (Mathf.Sin(hash) + 1f) * 0.5f; // deterministic pseudo-noise 0..1
        }
    }
}
