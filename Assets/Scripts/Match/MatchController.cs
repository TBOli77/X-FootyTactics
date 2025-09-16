using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XFootyTactics.Core;
using XFootyTactics.Field;
using XFootyTactics.Teams;
using XFootyTactics.UI;
using XFootyTactics.AI;

namespace XFootyTactics.Match
{
    /// <summary>
    /// Orchestrates the core match loop, resolving actions and updating visuals.
    /// </summary>
    public class MatchController : MonoBehaviour
    {
        [SerializeField] private FieldConfig fieldConfig;

        private HexPitchBuilder pitchBuilder;
        private readonly Dictionary<PlayerRuntimeState, PlayerAvatarView> avatarLookup = new();
        private readonly List<HexCellView> cellViews = new();

        private HumanInputController humanController;
        private BasicAIController aiController;

        private GameObject ballVisual;
        private MatchState matchState;
        private bool matchRunning;
        private bool lastTurnHadGoal;

        public TeamRuntimeState HomeTeam { get; private set; }
        public TeamRuntimeState AwayTeam { get; private set; }
        public TeamRuntimeState HumanTeam { get; private set; }
        public MatchState State => matchState;

        public event System.Action<string> OnLog;
        public event System.Action<TeamRuntimeState, TeamRuntimeState> OnScoreChanged;
        public event System.Action<TeamRuntimeState> OnTurnStarted;
        public event System.Action<TeamRuntimeState> OnMatchFinished;

        private void Awake()
        {
            fieldConfig ??= FieldConfig.CreateRuntimeInstance();
            var pitchObject = new GameObject("HexPitch");
            pitchObject.transform.SetParent(transform, false);
            pitchBuilder = pitchObject.AddComponent<HexPitchBuilder>();
            pitchBuilder.Build(fieldConfig);
            cellViews.AddRange(pitchBuilder.Cells.Values);
            foreach (var cell in cellViews)
            {
                cell.Clicked += OnHexSelected;
            }

            humanController = gameObject.AddComponent<HumanInputController>();
            humanController.Bind(this);

            aiController = new BasicAIController();
        }

        public void HighlightPlayer(PlayerRuntimeState player)
        {
            foreach (var kvp in avatarLookup)
            {
                kvp.Value.SetSelected(kvp.Key == player);
            }
        }

        public void PrepareMatch(TeamRuntimeState home, TeamRuntimeState away, bool humanControlsHome)
        {
            StopAllCoroutines();
            ClearExistingVisuals();

            HomeTeam = home;
            AwayTeam = away;
            HumanTeam = humanControlsHome ? home : away;

            matchState = new MatchState(fieldConfig, home, away);
            matchState.Initialize(homeStartsWithBall: true);
            lastTurnHadGoal = false;

            SpawnPlayers(home, true);
            SpawnPlayers(away, false);
            SpawnBall();
            UpdateVisualsImmediate();

            matchRunning = true;
            StartCoroutine(MatchLoop());
        }

        private void SpawnPlayers(TeamRuntimeState team, bool homeSide)
        {
            foreach (var player in team.Players)
            {
                var primitive = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                primitive.name = player.Definition.DisplayName;
                primitive.transform.SetParent(transform, false);
                var view = primitive.AddComponent<PlayerAvatarView>();
                view.Initialise(player, team.Definition.PrimaryColor, team.Definition.SecondaryColor);
                view.Clicked += OnPlayerAvatarClicked;
                avatarLookup[player] = view;
            }
        }

        private void SpawnBall()
        {
            ballVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballVisual.name = "Ball";
            ballVisual.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            var renderer = ballVisual.GetComponent<Renderer>();
            renderer.material.color = Color.white;
        }

        private void ClearExistingVisuals()
        {
            foreach (var avatar in avatarLookup.Values)
            {
                if (avatar != null)
                {
                    Destroy(avatar.gameObject);
                }
            }
            avatarLookup.Clear();

            if (ballVisual != null)
            {
                Destroy(ballVisual);
                ballVisual = null;
            }
        }

        private IEnumerator MatchLoop()
        {
            while (!matchState.IsMatchOver())
            {
                OnTurnStarted?.Invoke(matchState.ActiveTeam);
                if (matchState.ActiveTeam == HumanTeam)
                {
                    humanController.BeginTurn(matchState, HumanTeam);
                }
                else
                {
                    humanController.EndTurn();
                }

                matchState.StartTurn();
                yield return StartCoroutine(ExecuteTurn());

                if (matchState.IsMatchOver())
                {
                    break;
                }

                if (!lastTurnHadGoal)
                {
                    matchState.AdvanceTurn();
                }
                UpdateVisualsImmediate();
                yield return null;
            }

            matchRunning = false;
            var winner = DetermineWinner();
            OnMatchFinished?.Invoke(winner);
        }

        private IEnumerator ExecuteTurn()
        {
            var goalScored = false;
            while (matchState.ActionsRemaining > 0 && !goalScored)
            {
                MatchActionRequest request = null;
                if (matchState.ActiveTeam == HumanTeam)
                {
                    while (!humanController.EndTurnRequested && !humanController.TryDequeueAction(out request))
                    {
                        yield return null;
                    }

                    if (humanController.EndTurnRequested && request == null)
                    {
                        humanController.ClearEndTurnFlag();
                        break;
                    }
                }
                else
                {
                    request = aiController.DecideAction(matchState, matchState.ActiveTeam);
                    yield return new WaitForSeconds(0.4f);
                }

                if (request == null)
                {
                    break;
                }

                var outcome = ActionResolver.Execute(matchState, request);
                HandleOutcome(outcome);
                UpdateVisualsImmediate();
                if (!string.IsNullOrEmpty(outcome.Description))
                {
                    PostLog(outcome.Description);
                }

                if (outcome.GoalFor != null)
                {
                    goalScored = true;
                    OnScoreChanged?.Invoke(HomeTeam, AwayTeam);
                    UpdateVisualsImmediate();
                    yield return new WaitForSeconds(1.1f);
                }

                if (outcome.EndsTurn)
                {
                    break;
                }
            }
            lastTurnHadGoal = goalScored;
            humanController.ClearEndTurnFlag();
        }

        private void HandleOutcome(MatchActionOutcome outcome)
        {
            if (outcome.ConsumesActionPoint)
            {
                matchState.ConsumeActionPoint();
            }

            if (outcome.NewBallHolder != null)
            {
                matchState.SetBallHolder(outcome.NewBallHolder);
            }
            else if (outcome.LooseBallCoordinate.HasValue)
            {
                matchState.DropBallAt(outcome.LooseBallCoordinate.Value);
            }

            if (outcome.GoalFor != null)
            {
                matchState.ResetForGoal(outcome.GoalFor);
            }
        }

        private void PostLog(string message)
        {
            OnLog?.Invoke(message);
            humanController.NotifyLog(message);
        }

        private TeamRuntimeState DetermineWinner()
        {
            if (HomeTeam.Score == AwayTeam.Score)
            {
                return ResolveDraw();
            }

            return HomeTeam.Score > AwayTeam.Score ? HomeTeam : AwayTeam;
        }

        private TeamRuntimeState ResolveDraw()
        {
            // Penalty shoot-out lite: compare total morale as the tie breaker.
            var homeMorale = 0;
            foreach (var player in HomeTeam.Players)
            {
                homeMorale += player.Morale;
            }

            var awayMorale = 0;
            foreach (var player in AwayTeam.Players)
            {
                awayMorale += player.Morale;
            }

            return homeMorale >= awayMorale ? HomeTeam : AwayTeam;
        }

        private void Update()
        {
            if (matchRunning)
            {
                UpdateVisualsImmediate();
            }
        }

        private void UpdateVisualsImmediate()
        {
            if (matchState == null)
            {
                return;
            }

            foreach (var kvp in avatarLookup)
            {
                var player = kvp.Key;
                var view = kvp.Value;
                view.transform.position = Vector3.Lerp(view.transform.position, player.Position.ToWorld(fieldConfig.HexSize, 0.05f), Time.deltaTime * 6f);
            }

            if (ballVisual != null)
            {
                var targetPos = matchState.BallHolder != null
                    ? matchState.BallHolder.Position.ToWorld(fieldConfig.HexSize, 0.3f)
                    : matchState.BallCoordinate.ToWorld(fieldConfig.HexSize, 0.1f);
                ballVisual.transform.position = Vector3.Lerp(ballVisual.transform.position, targetPos, Time.deltaTime * 8f);
            }
        }

        private void OnHexSelected(HexCellView view)
        {
            humanController.HandleHexClicked(view.Coordinate);
        }

        private void OnPlayerAvatarClicked(PlayerRuntimeState player)
        {
            humanController.HandlePlayerClicked(player);
        }
    }
}
