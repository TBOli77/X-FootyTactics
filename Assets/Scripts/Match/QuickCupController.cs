using System.Collections.Generic;
using UnityEngine;
using XFootyTactics.Teams;

namespace XFootyTactics.Match
{
    /// <summary>
    /// Implements the quick four-team cup flow, letting the player choose a squad and play the matches
    /// their team participates in. Other ties are simulated instantly.
    /// </summary>
    [RequireComponent(typeof(MatchController))]
    public class QuickCupController : MonoBehaviour
    {
        private enum CupStage
        {
            TeamSelection,
            SemiFinalOne,
            SemiFinalTwo,
            Final,
            Complete
        }

        private readonly List<string> cupLog = new();

        private MatchController matchController;
        private List<TeamDefinition> cupTeams;
        private TeamDefinition playerTeam;
        private TeamDefinition semiOneWinner;
        private TeamDefinition semiTwoWinner;
        private TeamDefinition champion;
        private CupStage stage = CupStage.TeamSelection;
        private bool matchInProgress;
        private string lastResultSummary = string.Empty;
        private Vector2 logScroll;

        private void Awake()
        {
            matchController = GetComponent<MatchController>();
            matchController.OnMatchFinished += HandleMatchFinished;
            matchController.OnLog += AddLog;
            cupTeams = QuickCupDefinition.CreateDefaultTeams();
        }

        private void AddLog(string message)
        {
            cupLog.Add(message);
            if (cupLog.Count > 12)
            {
                cupLog.RemoveAt(0);
            }
        }

        private void HandleMatchFinished(TeamRuntimeState winner)
        {
            matchInProgress = false;
            var home = matchController.HomeTeam;
            var away = matchController.AwayTeam;
            lastResultSummary = $"{home.Definition.DisplayName} {home.Score} - {away.Score} {away.Definition.DisplayName}";
            AddLog($"Result: {lastResultSummary}");

            if (stage == CupStage.SemiFinalOne)
            {
                semiOneWinner = winner.Definition;
                stage = CupStage.SemiFinalTwo;
            }
            else if (stage == CupStage.SemiFinalTwo)
            {
                semiTwoWinner = winner.Definition;
                stage = CupStage.Final;
            }
            else if (stage == CupStage.Final)
            {
                champion = winner.Definition;
                stage = CupStage.Complete;
            }
        }

        private void StartSemiFinalOne()
        {
            if (matchInProgress)
            {
                return;
            }
            var home = cupTeams[0];
            var away = cupTeams[1];
            StartCupMatch(home, away);
        }

        private void StartSemiFinalTwo()
        {
            if (matchInProgress)
            {
                return;
            }
            var home = cupTeams[2];
            var away = cupTeams[3];
            StartCupMatch(home, away);
        }

        private void StartFinal()
        {
            if (semiOneWinner == null || semiTwoWinner == null)
            {
                return;
            }
            if (matchInProgress)
            {
                return;
            }
            StartCupMatch(semiOneWinner, semiTwoWinner);
        }

        private void StartCupMatch(TeamDefinition homeDef, TeamDefinition awayDef)
        {
            var home = new TeamRuntimeState(homeDef);
            var away = new TeamRuntimeState(awayDef);
            var playerControlsHome = playerTeam == homeDef;
            var playerControlsAway = playerTeam == awayDef;

            if (!playerControlsHome && !playerControlsAway)
            {
                var winner = SimulateTie(homeDef, awayDef);
                ProgressAfterSimulation(homeDef, awayDef, winner);
                return;
            }

            matchInProgress = true;
            matchController.PrepareMatch(home, away, playerControlsHome);
        }

        private void ProgressAfterSimulation(TeamDefinition home, TeamDefinition away, TeamDefinition winner)
        {
            if (stage == CupStage.SemiFinalOne)
            {
                semiOneWinner = winner;
                stage = CupStage.SemiFinalTwo;
            }
            else if (stage == CupStage.SemiFinalTwo)
            {
                semiTwoWinner = winner;
                stage = CupStage.Final;
            }
            else if (stage == CupStage.Final)
            {
                champion = winner;
                stage = CupStage.Complete;
            }
        }

        private TeamDefinition SimulateTie(TeamDefinition home, TeamDefinition away)
        {
            var homeRating = CalculateTeamRating(home);
            var awayRating = CalculateTeamRating(away);
            var homeGoals = Mathf.Clamp(Mathf.RoundToInt(homeRating / 25f + Random.Range(0f, 2.2f)), 0, 6);
            var awayGoals = Mathf.Clamp(Mathf.RoundToInt(awayRating / 25f + Random.Range(0f, 2.2f)), 0, 6);
            if (homeGoals == awayGoals)
            {
                if (homeRating >= awayRating)
                {
                    homeGoals++;
                }
                else
                {
                    awayGoals++;
                }
            }

            lastResultSummary = $"{home.DisplayName} {homeGoals} - {awayGoals} {away.DisplayName}";
            AddLog($"Simulated: {lastResultSummary}");
            return homeGoals > awayGoals ? home : away;
        }

        private static float CalculateTeamRating(TeamDefinition definition)
        {
            var total = 0f;
            foreach (var player in definition.Players)
            {
                var stats = player.Stats;
                total += stats.Pace + stats.Passing + stats.Shooting + stats.Tackling + stats.Control + stats.Vision;
            }
            return total / definition.Players.Count;
        }

        private void Update()
        {
            if (matchInProgress)
            {
                return;
            }

            switch (stage)
            {
                case CupStage.TeamSelection:
                    break;
                case CupStage.SemiFinalOne:
                    break;
                case CupStage.SemiFinalTwo:
                    break;
                case CupStage.Final:
                    break;
                case CupStage.Complete:
                    break;
            }
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(Screen.width - 340, 10, 330, Screen.height - 20), GUI.skin.box);
            GUILayout.Label("Quick Cup");

            if (stage == CupStage.TeamSelection)
            {
                GUILayout.Label("Select your team");
                foreach (var team in cupTeams)
                {
                    if (GUILayout.Button(team.DisplayName))
                    {
                        playerTeam = team;
                        stage = CupStage.SemiFinalOne;
                        AddLog($"Player selected {team.DisplayName}");
                    }
                }
            }
            else if (stage == CupStage.SemiFinalOne)
            {
                GUILayout.Label("Semi-final 1");
                GUILayout.Label($"{cupTeams[0].DisplayName} vs {cupTeams[1].DisplayName}");
                if (GUILayout.Button("Start Match"))
                {
                    StartSemiFinalOne();
                }
            }
            else if (stage == CupStage.SemiFinalTwo)
            {
                GUILayout.Label("Semi-final 2");
                GUILayout.Label($"{cupTeams[2].DisplayName} vs {cupTeams[3].DisplayName}");
                if (GUILayout.Button("Start Match"))
                {
                    StartSemiFinalTwo();
                }
            }
            else if (stage == CupStage.Final)
            {
                GUILayout.Label("Final");
                var left = semiOneWinner != null ? semiOneWinner.DisplayName : "?";
                var right = semiTwoWinner != null ? semiTwoWinner.DisplayName : "?";
                GUILayout.Label($"{left} vs {right}");
                if (semiOneWinner != null && semiTwoWinner != null)
                {
                    if (GUILayout.Button("Play Final"))
                    {
                        StartFinal();
                    }
                }
            }
            else if (stage == CupStage.Complete)
            {
                GUILayout.Label("Cup Complete");
                if (champion != null)
                {
                    GUILayout.Label($"Champion: {champion.DisplayName}");
                }
                if (GUILayout.Button("Restart"))
                {
                    RestartCup();
                }
            }

            GUILayout.Label("Cup Log");
            logScroll = GUILayout.BeginScrollView(logScroll, GUILayout.Height(180));
            foreach (var entry in cupLog)
            {
                GUILayout.Label(entry);
            }
            GUILayout.EndScrollView();

            if (!string.IsNullOrEmpty(lastResultSummary))
            {
                GUILayout.Label($"Last Result: {lastResultSummary}");
            }

            GUILayout.EndArea();
        }

        private void RestartCup()
        {
            semiOneWinner = null;
            semiTwoWinner = null;
            champion = null;
            playerTeam = null;
            stage = CupStage.TeamSelection;
            cupLog.Clear();
            lastResultSummary = string.Empty;
            cupTeams = QuickCupDefinition.CreateDefaultTeams();
        }
    }
}
