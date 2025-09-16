using XFootyTactics.Core;
using XFootyTactics.Teams;

namespace XFootyTactics.Match
{
    public enum MatchActionType
    {
        Move,
        Pass,
        Shoot,
        Tackle,
        Rest
    }

    public class MatchActionRequest
    {
        public MatchActionType ActionType { get; }
        public PlayerRuntimeState Actor { get; }
        public HexCoordinate TargetCoordinate { get; }
        public PlayerRuntimeState TargetPlayer { get; }

        public MatchActionRequest(MatchActionType actionType, PlayerRuntimeState actor, HexCoordinate targetCoordinate)
        {
            ActionType = actionType;
            Actor = actor;
            TargetCoordinate = targetCoordinate;
        }

        public MatchActionRequest(MatchActionType actionType, PlayerRuntimeState actor, PlayerRuntimeState targetPlayer)
        {
            ActionType = actionType;
            Actor = actor;
            TargetPlayer = targetPlayer;
            TargetCoordinate = targetPlayer != null ? targetPlayer.Position : actor.Position;
        }

        public MatchActionRequest(MatchActionType actionType, PlayerRuntimeState actor, PlayerRuntimeState targetPlayer, HexCoordinate targetCoordinate)
        {
            ActionType = actionType;
            Actor = actor;
            TargetPlayer = targetPlayer;
            TargetCoordinate = targetCoordinate;
        }
    }

    public class MatchActionOutcome
    {
        public bool Success { get; set; }
        public bool EndsTurn { get; set; }
        public bool ConsumesActionPoint { get; set; } = true;
        public string Description { get; set; }
        public TeamRuntimeState GoalFor { get; set; }
        public PlayerRuntimeState NewBallHolder { get; set; }
        public HexCoordinate? LooseBallCoordinate { get; set; }
    }
}
