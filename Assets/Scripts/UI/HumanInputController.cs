using System.Collections.Generic;
using UnityEngine;
using XFootyTactics.Core;
using XFootyTactics.Match;
using XFootyTactics.Teams;

namespace XFootyTactics.UI
{
    /// <summary>
    /// Handles the minimal OnGUI driven interface used for the MVP. It queues actions for the match
    /// controller and reacts to both UI button presses and direct clicks on the pitch.
    /// </summary>
    public class HumanInputController : MonoBehaviour
    {
        private readonly Queue<MatchActionRequest> actionQueue = new();
        private readonly List<string> logEntries = new();

        private MatchController controller;
        private TeamRuntimeState controlledTeam;
        private PlayerRuntimeState selectedPlayer;
        private bool awaitingHexSelection;
        private bool awaitingTargetSelection;
        private TeamRuntimeState awaitingTargetTeam;
        private MatchActionType pendingActionType;
        private string prompt = "";
        private bool endTurnRequested;
        private Vector2 playerScroll;
        private Vector2 targetScroll;
        private Vector2 logScroll;

        private const int MaxLogEntries = 8;

        public bool IsActive => controlledTeam != null;
        public bool EndTurnRequested => endTurnRequested;

        public void Bind(MatchController matchController)
        {
            controller = matchController;
        }

        public void BeginTurn(MatchState state, TeamRuntimeState team)
        {
            controlledTeam = team;
            selectedPlayer = DetermineStartingPlayer(state, team);
            awaitingHexSelection = false;
            awaitingTargetSelection = false;
            endTurnRequested = false;
            pendingActionType = MatchActionType.Move;
            prompt = "Select an action";
            actionQueue.Clear();
            controller.HighlightPlayer(selectedPlayer);
        }

        public void EndTurn()
        {
            awaitingHexSelection = false;
            awaitingTargetSelection = false;
            awaitingTargetTeam = null;
            controlledTeam = null;
            endTurnRequested = false;
            prompt = string.Empty;
            controller.HighlightPlayer(null);
            actionQueue.Clear();
        }

        public void NotifyLog(string message)
        {
            if (logEntries.Count >= MaxLogEntries)
            {
                logEntries.RemoveAt(0);
            }
            logEntries.Add(message);
            logScroll.y = float.MaxValue;
        }

        public bool TryDequeueAction(out MatchActionRequest request)
        {
            if (actionQueue.Count > 0)
            {
                request = actionQueue.Dequeue();
                return true;
            }

            request = null;
            return false;
        }

        public void HandleHexClicked(HexCoordinate coordinate)
        {
            if (!IsActive || !awaitingHexSelection || selectedPlayer == null)
            {
                return;
            }

            switch (pendingActionType)
            {
                case MatchActionType.Move:
                    QueueAction(new MatchActionRequest(MatchActionType.Move, selectedPlayer, coordinate));
                    break;
                case MatchActionType.Pass:
                    // allow quick one-touch pass into space
                    QueueAction(new MatchActionRequest(MatchActionType.Pass, selectedPlayer, selectedPlayer, coordinate));
                    break;
                case MatchActionType.Shoot:
                    QueueAction(new MatchActionRequest(MatchActionType.Shoot, selectedPlayer, coordinate));
                    break;
            }
        }

        public void HandlePlayerClicked(PlayerRuntimeState player)
        {
            if (!controller || player == null)
            {
                return;
            }

            if (!IsActive)
            {
                return;
            }

            if (awaitingTargetSelection && awaitingTargetTeam != null)
            {
                var sameTeam = awaitingTargetTeam.Players.Contains(player);
                if (sameTeam)
                {
                    QueueAction(new MatchActionRequest(pendingActionType, selectedPlayer, player));
                }
                return;
            }

            if (controlledTeam.Players.Contains(player))
            {
                selectedPlayer = player;
                controller.HighlightPlayer(player);
                prompt = $"Selected {player.Definition.DisplayName}";
            }
        }

        public void RequestEndTurn()
        {
            if (IsActive)
            {
                endTurnRequested = true;
                prompt = "Ending turn";
            }
        }

        public void ClearEndTurnFlag()
        {
            endTurnRequested = false;
        }

        private void QueueAction(MatchActionRequest request)
        {
            if (selectedPlayer == null)
            {
                prompt = "Select a player first";
                return;
            }
            actionQueue.Enqueue(request);
            awaitingHexSelection = false;
            awaitingTargetSelection = false;
            awaitingTargetTeam = null;
            prompt = $"Action queued: {request.ActionType}";
        }

        private PlayerRuntimeState DetermineStartingPlayer(MatchState state, TeamRuntimeState team)
        {
            foreach (var player in team.Players)
            {
                if (player.HasBall)
                {
                    return player;
                }
            }

            return team.Players.Count > 0 ? team.Players[0] : null;
        }

        private void SetPendingAction(MatchActionType type)
        {
            pendingActionType = type;
            awaitingHexSelection = type is MatchActionType.Move or MatchActionType.Shoot;
            awaitingTargetSelection = type is MatchActionType.Pass or MatchActionType.Tackle;
            awaitingTargetTeam = type == MatchActionType.Pass ? controlledTeam : controller.State?.OpponentTeam;
            prompt = type switch
            {
                MatchActionType.Move => "Tap a neighbouring hex",
                MatchActionType.Pass => "Choose a teammate",
                MatchActionType.Shoot => "Tap a shooting direction",
                MatchActionType.Tackle => "Choose an adjacent opponent",
                _ => ""
            };
        }

        private void DrawPlayerList()
        {
            if (controlledTeam == null)
            {
                return;
            }

            GUILayout.Label("Squad");
            playerScroll = GUILayout.BeginScrollView(playerScroll, GUILayout.Height(150));
            foreach (var player in controlledTeam.Players)
            {
                var label = $"{player.Definition.DisplayName} | Sta {player.Stamina} | Mor {player.Morale}";
                var wasSelected = selectedPlayer == player;
                if (wasSelected)
                {
                    var previous = GUI.color;
                    GUI.color = Color.cyan;
                    if (GUILayout.Button(label))
                    {
                        selectedPlayer = player;
                        controller.HighlightPlayer(player);
                    }
                    GUI.color = previous;
                }
                else if (GUILayout.Button(label))
                {
                    selectedPlayer = player;
                    controller.HighlightPlayer(player);
                }
            }
            GUILayout.EndScrollView();
        }

        private void DrawTargetList()
        {
            if (!awaitingTargetSelection || awaitingTargetTeam == null)
            {
                return;
            }

            GUILayout.Label(pendingActionType == MatchActionType.Pass ? "Pass target" : "Tackle target");
            targetScroll = GUILayout.BeginScrollView(targetScroll, GUILayout.Height(110));
            foreach (var player in awaitingTargetTeam.Players)
            {
                if (pendingActionType == MatchActionType.Pass && player == selectedPlayer)
                {
                    continue;
                }

                if (pendingActionType == MatchActionType.Tackle)
                {
                    var distance = HexCoordinate.Distance(selectedPlayer.Position, player.Position);
                    if (distance > 1)
                    {
                        continue;
                    }
                }

                var label = $"{player.Definition.DisplayName} ({player.Position.Q},{player.Position.R})";
                if (GUILayout.Button(label))
                {
                    QueueAction(new MatchActionRequest(pendingActionType, selectedPlayer, player));
                }
            }
            GUILayout.EndScrollView();
        }

        private void DrawActionButtons()
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Move"))
            {
                SetPendingAction(MatchActionType.Move);
            }

            if (GUILayout.Button("Pass"))
            {
                SetPendingAction(MatchActionType.Pass);
            }

            if (GUILayout.Button("Shoot"))
            {
                QueueAction(new MatchActionRequest(MatchActionType.Shoot, selectedPlayer, selectedPlayer?.Position ?? HexCoordinate.Zero));
            }

            if (GUILayout.Button("Tackle"))
            {
                SetPendingAction(MatchActionType.Tackle);
            }

            if (GUILayout.Button("Rest"))
            {
                QueueAction(new MatchActionRequest(MatchActionType.Rest, selectedPlayer, selectedPlayer?.Position ?? HexCoordinate.Zero));
            }

            if (GUILayout.Button("End Turn"))
            {
                RequestEndTurn();
            }
            GUILayout.EndHorizontal();
        }

        private void DrawLog()
        {
            GUILayout.Label("Match Log");
            logScroll = GUILayout.BeginScrollView(logScroll, GUILayout.Height(120));
            foreach (var entry in logEntries)
            {
                GUILayout.Label(entry);
            }
            GUILayout.EndScrollView();
        }

        private void OnGUI()
        {
            if (controller == null)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(10, 10, 320, Screen.height - 20), GUI.skin.box);
            var home = controller.HomeTeam;
            var away = controller.AwayTeam;
            if (home != null && away != null)
            {
                GUILayout.Label($"Score: {home.Definition.DisplayName} {home.Score} - {away.Score} {away.Definition.DisplayName}");
            }

            var activeTeam = controller.State?.ActiveTeam;
            if (activeTeam != null)
            {
                GUILayout.Label($"Turn: {activeTeam.Definition.DisplayName} | Actions left: {controller.State.ActionsRemaining}");
            }

            if (IsActive)
            {
                DrawPlayerList();
                DrawActionButtons();
                GUILayout.Label(prompt);
                DrawTargetList();
            }

            DrawLog();
            GUILayout.EndArea();
        }
    }
}
