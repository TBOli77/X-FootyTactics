using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XFootyTactics.Core;
using XFootyTactics.Field;
using XFootyTactics.Teams;

namespace XFootyTactics.Match
{
    /// <summary>
    /// Runtime representation of a match including pitch occupancy, turn tracking and the ball state.
    /// </summary>
    public class MatchState
    {
        private readonly Dictionary<HexCoordinate, PlayerRuntimeState> occupancy = new();

        public FieldConfig Config { get; }
        public TeamRuntimeState HomeTeam { get; }
        public TeamRuntimeState AwayTeam { get; }

        public bool IsHomeTurn { get; private set; }
        public int ActionsRemaining { get; private set; }
        public int CurrentHalf { get; private set; } = 1;
        public int TurnsThisHalf { get; private set; }
        public int TotalTurns { get; private set; }

        public PlayerRuntimeState BallHolder { get; private set; }
        public HexCoordinate BallCoordinate { get; private set; }

        private bool homeKickedOffFirstHalf;

        public TeamRuntimeState ActiveTeam => IsHomeTurn ? HomeTeam : AwayTeam;
        public TeamRuntimeState OpponentTeam => IsHomeTurn ? AwayTeam : HomeTeam;

        public MatchState(FieldConfig config, TeamRuntimeState home, TeamRuntimeState away)
        {
            Config = config;
            HomeTeam = home;
            AwayTeam = away;
        }

        public void Initialize(bool homeStartsWithBall)
        {
            CurrentHalf = 1;
            TurnsThisHalf = 0;
            TotalTurns = 0;
            homeKickedOffFirstHalf = homeStartsWithBall;
            IsHomeTurn = homeStartsWithBall;
            PrepareForKickOff(homeStartsWithBall);
        }

        public void PrepareForKickOff(bool homeStartsWithBall)
        {
            occupancy.Clear();
            HomeTeam.ResetForKickOff(homeStartsWithBall, true);
            AwayTeam.ResetForKickOff(!homeStartsWithBall, false);

            foreach (var player in HomeTeam.Players)
            {
                occupancy[player.Position] = player;
                if (player.HasBall)
                {
                    BallHolder = player;
                    BallCoordinate = player.Position;
                }
            }

            foreach (var player in AwayTeam.Players)
            {
                occupancy[player.Position] = player;
                if (player.HasBall)
                {
                    BallHolder = player;
                    BallCoordinate = player.Position;
                }
            }

            ActionsRemaining = Config.ActionsPerTurn;
            IsHomeTurn = homeStartsWithBall;
        }

        public IEnumerable<PlayerRuntimeState> AllPlayers()
        {
            return HomeTeam.Players.Concat(AwayTeam.Players);
        }

        public bool TryGetPlayerAt(HexCoordinate coordinate, out PlayerRuntimeState player)
        {
            return occupancy.TryGetValue(coordinate, out player);
        }

        public void SetBallHolder(PlayerRuntimeState player)
        {
            BallHolder = player;
            BallCoordinate = player?.Position ?? BallCoordinate;
            foreach (var other in AllPlayers())
            {
                other.SetBallState(other == player);
            }
        }

        public void DropBallAt(HexCoordinate coordinate)
        {
            BallHolder = null;
            BallCoordinate = coordinate;
            foreach (var other in AllPlayers())
            {
                other.SetBallState(false);
            }
        }

        public bool IsCoordinateOccupied(HexCoordinate coordinate)
        {
            return occupancy.ContainsKey(coordinate);
        }

        public PlayerRuntimeState FindClosestPlayer(TeamRuntimeState team, HexCoordinate coordinate)
        {
            PlayerRuntimeState best = null;
            var bestDistance = int.MaxValue;
            foreach (var player in team.Players)
            {
                var distance = HexCoordinate.Distance(player.Position, coordinate);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = player;
                }
            }

            return best;
        }

        public void UpdatePlayerPosition(PlayerRuntimeState player, HexCoordinate from, HexCoordinate to)
        {
            if (occupancy.TryGetValue(from, out var occupant) && occupant == player)
            {
                occupancy.Remove(from);
            }

            player.SetPosition(to);
            occupancy[to] = player;
            if (BallHolder == player)
            {
                BallCoordinate = to;
            }
        }

        public void ConsumeActionPoint()
        {
            ActionsRemaining = Mathf.Max(0, ActionsRemaining - 1);
        }

        public void RegenerateTeamStamina(TeamRuntimeState team)
        {
            foreach (var player in team.Players)
            {
                player.AdjustStamina(Config.StaminaRegenPerTurn);
            }
        }

        public void StartTurn()
        {
            ActionsRemaining = Config.ActionsPerTurn;
            RegenerateTeamStamina(ActiveTeam);
        }

        public void EndTurn()
        {
            ActionsRemaining = 0;
        }

        public void AdvanceTurn()
        {
            TurnsThisHalf++;
            TotalTurns++;
            IsHomeTurn = !IsHomeTurn;
            ActionsRemaining = Config.ActionsPerTurn;
            RegenerateTeamStamina(ActiveTeam);

            if (TurnsThisHalf >= Config.TurnsPerHalf)
            {
                SwitchHalf();
            }
        }

        private void SwitchHalf()
        {
            CurrentHalf++;
            TurnsThisHalf = 0;
            if (CurrentHalf > 2)
            {
                return;
            }

            var homeStarts = !homeKickedOffFirstHalf;
            homeKickedOffFirstHalf = homeStarts;
            MirrorTeam(HomeTeam);
            MirrorTeam(AwayTeam);
            PrepareForKickOff(homeStarts);
        }

        public bool IsMatchOver()
        {
            return CurrentHalf > 2;
        }

        public void ResetForGoal(TeamRuntimeState scoringTeam)
        {
            var homeStarts = scoringTeam != HomeTeam;
            PrepareForKickOff(homeStarts);
            if (scoringTeam == HomeTeam)
            {
                HomeTeam.AddGoal();
            }
            else
            {
                AwayTeam.AddGoal();
            }
        }

        private void MirrorTeam(TeamRuntimeState team)
        {
            foreach (var player in team.Players)
            {
                var current = player.Position;
                var mirrored = new HexCoordinate(-current.Q, -current.R);
                UpdatePlayerPosition(player, current, mirrored);
            }
        }
    }
}
