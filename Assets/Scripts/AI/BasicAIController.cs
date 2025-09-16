using System.Linq;
using UnityEngine;
using XFootyTactics.Core;
using XFootyTactics.Match;
using XFootyTactics.Teams;

namespace XFootyTactics.AI
{
    /// <summary>
    /// Lightweight heuristic AI used for the quick cup mode. Makes aggressive forward choices
    /// while preserving stamina when exhausted.
    /// </summary>
    public class BasicAIController
    {
        public MatchActionRequest DecideAction(MatchState state, TeamRuntimeState team)
        {
            if (team == null)
            {
                return null;
            }

            var config = state.Config;
            var goalLine = team == state.HomeTeam ? config.AwayGoalLine : config.HomeGoalLine;
            var ballCarrier = team.Players.FirstOrDefault(p => p.HasBall);
            if (ballCarrier != null)
            {
                if (ballCarrier.Stamina < config.StaminaMoveCost / 2)
                {
                    return new MatchActionRequest(MatchActionType.Rest, ballCarrier, ballCarrier.Position);
                }

                var distanceToGoal = Mathf.Abs(ballCarrier.Position.Q - goalLine);
                if (distanceToGoal <= 2)
                {
                    return new MatchActionRequest(MatchActionType.Shoot, ballCarrier, ballCarrier.Position);
                }

                var passTarget = ChoosePassTarget(state, team, ballCarrier, goalLine);
                if (passTarget != null)
                {
                    return new MatchActionRequest(MatchActionType.Pass, ballCarrier, passTarget);
                }

                var moveCoordinate = StepTowards(ballCarrier.Position, new HexCoordinate(goalLine, ballCarrier.Position.R), state);
                return new MatchActionRequest(MatchActionType.Move, ballCarrier, moveCoordinate);
            }

            var opponentCarrier = state.OpponentTeam.Players.FirstOrDefault(p => p.HasBall);
            var chaser = ChooseChaser(team, state);
            if (chaser == null)
            {
                return null;
            }

            if (opponentCarrier != null && HexCoordinate.Distance(chaser.Position, opponentCarrier.Position) == 1)
            {
                return new MatchActionRequest(MatchActionType.Tackle, chaser, opponentCarrier);
            }

            var targetCoordinate = opponentCarrier != null ? opponentCarrier.Position : state.BallCoordinate;
            var chaseHex = StepTowards(chaser.Position, targetCoordinate, state);
            return new MatchActionRequest(MatchActionType.Move, chaser, chaseHex);
        }

        private PlayerRuntimeState ChoosePassTarget(MatchState state, TeamRuntimeState team, PlayerRuntimeState ballCarrier, int goalLine)
        {
            PlayerRuntimeState best = null;
            var bestScore = float.MinValue;
            foreach (var teammate in team.Players)
            {
                if (teammate == ballCarrier)
                {
                    continue;
                }

                var distance = HexCoordinate.Distance(ballCarrier.Position, teammate.Position);
                if (distance > 4)
                {
                    continue;
                }

                var forwardProgress = goalLine > ballCarrier.Position.Q
                    ? teammate.Position.Q - ballCarrier.Position.Q
                    : ballCarrier.Position.Q - teammate.Position.Q;

                var score = forwardProgress * 2f - distance;
                if (teammate.Definition.Role == PlayerRole.Forward)
                {
                    score += 1.5f;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    best = teammate;
                }
            }

            return best;
        }

        private PlayerRuntimeState ChooseChaser(TeamRuntimeState team, MatchState state)
        {
            PlayerRuntimeState best = null;
            var bestDistance = int.MaxValue;
            var target = state.BallHolder != null ? state.BallHolder.Position : state.BallCoordinate;
            foreach (var player in team.Players)
            {
                var distance = HexCoordinate.Distance(player.Position, target);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = player;
                }
            }

            return best;
        }

        private HexCoordinate StepTowards(HexCoordinate from, HexCoordinate to, MatchState state)
        {
            HexCoordinate best = from;
            var bestDistance = HexCoordinate.Distance(from, to);
            foreach (var neighbour in HexCoordinate.GetNeighbors(from))
            {
                if (!state.Config.IsInsidePitch(neighbour) || state.IsCoordinateOccupied(neighbour))
                {
                    continue;
                }

                var distance = HexCoordinate.Distance(neighbour, to);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = neighbour;
                }
            }

            return best;
        }
    }
}
