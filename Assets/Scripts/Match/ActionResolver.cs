using UnityEngine;
using XFootyTactics.Core;
using XFootyTactics.Teams;

namespace XFootyTactics.Match
{
    public static class ActionResolver
    {
        public static MatchActionOutcome Execute(MatchState state, MatchActionRequest request)
        {
            return request.ActionType switch
            {
                MatchActionType.Move => ResolveMove(state, request),
                MatchActionType.Pass => ResolvePass(state, request),
                MatchActionType.Shoot => ResolveShoot(state, request),
                MatchActionType.Tackle => ResolveTackle(state, request),
                MatchActionType.Rest => ResolveRest(state, request),
                _ => new MatchActionOutcome { Success = false, Description = "Unknown action" }
            };
        }

        private static MatchActionOutcome ResolveMove(MatchState state, MatchActionRequest request)
        {
            var config = state.Config;
            var actor = request.Actor;
            var cost = config.StaminaMoveCost;
            if (actor.Stamina < cost)
            {
                return ExhaustedOutcome(actor, "Move");
            }

            if (!config.IsInsidePitch(request.TargetCoordinate))
            {
                return new MatchActionOutcome { Success = false, Description = "Out of bounds", ConsumesActionPoint = true };
            }

            if (HexCoordinate.Distance(actor.Position, request.TargetCoordinate) != 1)
            {
                return new MatchActionOutcome { Success = false, Description = "Must move to adjacent hex" };
            }

            if (state.IsCoordinateOccupied(request.TargetCoordinate))
            {
                return new MatchActionOutcome { Success = false, Description = "Hex occupied" };
            }

            var from = actor.Position;
            state.UpdatePlayerPosition(actor, from, request.TargetCoordinate);
            actor.AdjustStamina(-cost);

            return new MatchActionOutcome
            {
                Success = true,
                Description = $"{actor.Definition.DisplayName} advances",
            };
        }

        private static MatchActionOutcome ResolvePass(MatchState state, MatchActionRequest request)
        {
            var config = state.Config;
            var actor = request.Actor;
            if (!actor.HasBall)
            {
                return new MatchActionOutcome { Success = false, Description = "Must control the ball" };
            }

            var cost = config.StaminaPassCost;
            if (actor.Stamina < cost)
            {
                return ExhaustedOutcome(actor, "Pass");
            }

            var target = request.TargetPlayer;
            if (target == null)
            {
                return new MatchActionOutcome { Success = false, Description = "Select teammate" };
            }

            var distance = HexCoordinate.Distance(actor.Position, target.Position);
            var stats = actor.Definition.Stats;
            var skill = (stats.Passing * 0.65f + stats.Vision * 0.35f) / 100f;
            var staminaFactor = Mathf.Lerp(0.5f, 1.05f, Mathf.Clamp01(actor.Stamina / 100f));
            var moraleFactor = Mathf.Lerp(0.75f, 1.2f, Mathf.Clamp01(actor.Morale / 100f));
            var distancePenalty = Mathf.Clamp01(1f - Mathf.Max(0, distance - 1) * 0.08f);
            var chance = Mathf.Clamp01(skill * staminaFactor * moraleFactor * distancePenalty);
            var roll = Random.value;

            actor.AdjustStamina(-cost);

            if (roll <= chance)
            {
                var gain = config.MoraleGainOnSuccess;
                actor.AdjustMorale(gain);
                target.AdjustMorale(gain / 2);
                state.SetBallHolder(target);
                return new MatchActionOutcome
                {
                    Success = true,
                    Description = $"{actor.Definition.DisplayName} threads a pass to {target.Definition.DisplayName}",
                    NewBallHolder = target
                };
            }

            actor.AdjustMorale(-config.MoraleLossOnFail);
            var interceptingOpponent = state.FindClosestPlayer(state.OpponentTeam, target.Position);
            if (interceptingOpponent != null && HexCoordinate.Distance(interceptingOpponent.Position, target.Position) <= 1)
            {
                state.SetBallHolder(interceptingOpponent);
                interceptingOpponent.AdjustMorale(config.MoraleGainOnSuccess);
                return new MatchActionOutcome
                {
                    Success = false,
                    Description = $"{interceptingOpponent.Definition.DisplayName} intercepts the pass!",
                    NewBallHolder = interceptingOpponent,
                    EndsTurn = true
                };
            }

            var loosePosition = target.Position;
            state.DropBallAt(loosePosition);
            return new MatchActionOutcome
            {
                Success = false,
                Description = "Pass goes astray",
                LooseBallCoordinate = loosePosition
            };
        }

        private static MatchActionOutcome ResolveShoot(MatchState state, MatchActionRequest request)
        {
            var config = state.Config;
            var actor = request.Actor;
            if (!actor.HasBall)
            {
                return new MatchActionOutcome { Success = false, Description = "Must control the ball" };
            }

            var cost = config.StaminaShootCost;
            if (actor.Stamina < cost)
            {
                return ExhaustedOutcome(actor, "Shoot");
            }

            var actorTeam = GetTeamForPlayer(state, actor);
            var opponentGoalLine = actorTeam == state.HomeTeam ? config.AwayGoalLine : config.HomeGoalLine;
            var distanceToGoal = Mathf.Clamp01(Mathf.Abs(actor.Position.Q - opponentGoalLine) / (float)(config.HalfWidth * 2));
            var stats = actor.Definition.Stats;
            var skill = (stats.Shooting * 0.7f + stats.Control * 0.3f) / 100f;
            var staminaFactor = Mathf.Lerp(0.4f, 1.05f, Mathf.Clamp01(actor.Stamina / 100f));
            var moraleFactor = Mathf.Lerp(0.7f, 1.25f, Mathf.Clamp01(actor.Morale / 100f));
            var chance = Mathf.Clamp01(skill * staminaFactor * moraleFactor * (1.1f - distanceToGoal));
            var roll = Random.value;

            actor.AdjustStamina(-cost);

            if (roll <= chance)
            {
                actor.AdjustMorale(config.MoraleGainOnSuccess + 3);
                return new MatchActionOutcome
                {
                    Success = true,
                    Description = $"Goal! {actor.Definition.DisplayName} scores",
                    GoalFor = actorTeam,
                    EndsTurn = true,
                    ConsumesActionPoint = false
                };
            }

            actor.AdjustMorale(-config.MoraleLossOnFail);
            var goalCoordinate = new HexCoordinate(opponentGoalLine, actor.Position.R);
            var goalkeeper = state.FindClosestPlayer(state.OpponentTeam, goalCoordinate);
            if (goalkeeper != null && goalkeeper.Definition.Role == PlayerRole.Goalkeeper)
            {
                goalkeeper.AdjustMorale(config.MoraleGainOnSuccess);
                state.SetBallHolder(goalkeeper);
                return new MatchActionOutcome
                {
                    Success = false,
                    Description = $"{goalkeeper.Definition.DisplayName} saves the shot",
                    NewBallHolder = goalkeeper,
                    EndsTurn = true
                };
            }

            var reboundHex = actor.Position;
            foreach (var neighbor in HexCoordinate.GetNeighbors(actor.Position))
            {
                if (!state.Config.IsInsidePitch(neighbor))
                {
                    continue;
                }

                reboundHex = neighbor;
                break;
            }

            state.DropBallAt(reboundHex);
            return new MatchActionOutcome
            {
                Success = false,
                Description = "Shot goes wide",
                LooseBallCoordinate = reboundHex,
                EndsTurn = true
            };
        }

        private static MatchActionOutcome ResolveTackle(MatchState state, MatchActionRequest request)
        {
            var config = state.Config;
            var actor = request.Actor;
            var target = request.TargetPlayer;
            if (target == null)
            {
                return new MatchActionOutcome { Success = false, Description = "Select opponent" };
            }

            var cost = config.StaminaTackleCost;
            if (actor.Stamina < cost)
            {
                return ExhaustedOutcome(actor, "Tackle");
            }

            if (HexCoordinate.Distance(actor.Position, target.Position) != 1)
            {
                return new MatchActionOutcome { Success = false, Description = "Must be adjacent" };
            }

            var tackleSkill = (actor.Definition.Stats.Tackling * 0.7f + actor.Definition.Stats.Pace * 0.3f) / 100f;
            var controlSkill = (target.Definition.Stats.Control * 0.6f + target.Definition.Stats.Pace * 0.4f) / 100f;
            var staminaFactor = Mathf.Lerp(0.5f, 1.1f, Mathf.Clamp01(actor.Stamina / 100f));
            var moraleFactor = Mathf.Lerp(0.7f, 1.25f, Mathf.Clamp01(actor.Morale / 100f));
            var resistanceFactor = Mathf.Lerp(0.9f, 1.1f, Mathf.Clamp01(target.Morale / 100f));
            var chance = Mathf.Clamp01(tackleSkill * staminaFactor * moraleFactor / (controlSkill * resistanceFactor + 0.01f));
            var roll = Random.value;

            actor.AdjustStamina(-cost);

            if (roll >= chance)
            {
                actor.AdjustMorale(-config.MoraleLossOnFail);
                target.AdjustMorale(config.MoraleGainOnSuccess / 2);
                return new MatchActionOutcome
                {
                    Success = false,
                    Description = $"{target.Definition.DisplayName} holds firm",
                    EndsTurn = true
                };
            }

            actor.AdjustMorale(config.MoraleGainOnSuccess);
            state.SetBallHolder(actor);
            return new MatchActionOutcome
            {
                Success = true,
                Description = $"{actor.Definition.DisplayName} wins the tackle",
                NewBallHolder = actor
            };
        }

        private static MatchActionOutcome ResolveRest(MatchState state, MatchActionRequest request)
        {
            var actor = request.Actor;
            actor.AdjustStamina(state.Config.StaminaRegenPerTurn / 2);
            actor.AdjustMorale(1);
            return new MatchActionOutcome
            {
                Success = true,
                Description = $"{actor.Definition.DisplayName} regroups",
                ConsumesActionPoint = false
            };
        }

        private static TeamRuntimeState GetTeamForPlayer(MatchState state, PlayerRuntimeState player)
        {
            return state.HomeTeam.Players.Contains(player) ? state.HomeTeam : state.AwayTeam;
        }

        private static MatchActionOutcome ExhaustedOutcome(PlayerRuntimeState actor, string action)
        {
            return new MatchActionOutcome
            {
                Success = false,
                Description = $"{actor.Definition.DisplayName} is too tired to {action.ToLowerInvariant()}"
            };
        }
    }
}
