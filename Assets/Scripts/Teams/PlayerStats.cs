using System;
using UnityEngine;

namespace XFootyTactics.Teams
{
    /// <summary>
    /// Raw ability numbers used inside the match simulations. Range 1-100.
    /// </summary>
    [Serializable]
    public struct PlayerStats
    {
        [Range(1, 100)] public int Pace;
        [Range(1, 100)] public int Passing;
        [Range(1, 100)] public int Shooting;
        [Range(1, 100)] public int Tackling;
        [Range(1, 100)] public int Control;
        [Range(1, 100)] public int Vision;

        public static PlayerStats CreateBalanced(int value)
        {
            return new PlayerStats
            {
                Pace = value,
                Passing = value,
                Shooting = value,
                Tackling = value,
                Control = value,
                Vision = value
            };
        }

        public PlayerStats Clamp()
        {
            return new PlayerStats
            {
                Pace = Mathf.Clamp(Pace, 1, 100),
                Passing = Mathf.Clamp(Passing, 1, 100),
                Shooting = Mathf.Clamp(Shooting, 1, 100),
                Tackling = Mathf.Clamp(Tackling, 1, 100),
                Control = Mathf.Clamp(Control, 1, 100),
                Vision = Mathf.Clamp(Vision, 1, 100)
            };
        }
    }
}
