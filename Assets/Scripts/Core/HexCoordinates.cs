using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFootyTactics.Core
{
    /// <summary>
    /// Axial hex coordinate utility used to translate between grid space and world space.
    /// Uses pointy topped hexes (flat sides on the left/right) for a football pitch layout.
    /// </summary>
    [Serializable]
    public struct HexCoordinate : IEquatable<HexCoordinate>
    {
        public int Q; // column
        public int R; // row

        public int S => -Q - R;

        public HexCoordinate(int q, int r)
        {
            Q = q;
            R = r;
        }

        public static HexCoordinate Zero => new HexCoordinate(0, 0);

        public static HexCoordinate operator +(HexCoordinate a, HexCoordinate b) => new HexCoordinate(a.Q + b.Q, a.R + b.R);

        public static HexCoordinate operator -(HexCoordinate a, HexCoordinate b) => new HexCoordinate(a.Q - b.Q, a.R - b.R);

        public override string ToString() => $"({Q}, {R})";

        public bool Equals(HexCoordinate other) => Q == other.Q && R == other.R;

        public override bool Equals(object obj) => obj is HexCoordinate other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Q, R);

        public static readonly HexCoordinate[] NeighborDirections =
        {
            new HexCoordinate(1, 0),
            new HexCoordinate(1, -1),
            new HexCoordinate(0, -1),
            new HexCoordinate(-1, 0),
            new HexCoordinate(-1, 1),
            new HexCoordinate(0, 1)
        };

        public static IEnumerable<HexCoordinate> GetNeighbors(HexCoordinate center)
        {
            foreach (var dir in NeighborDirections)
            {
                yield return center + dir;
            }
        }

        public static int Distance(HexCoordinate a, HexCoordinate b)
        {
            return (Mathf.Abs(a.Q - b.Q) + Mathf.Abs(a.R - b.R) + Mathf.Abs(a.S - b.S)) / 2;
        }

        /// <summary>
        /// Converts the hex coordinate into a 2.5D world position.
        /// </summary>
        public Vector3 ToWorld(float cellSize, float elevation = 0f)
        {
            var x = cellSize * (Mathf.Sqrt(3f) * Q + Mathf.Sqrt(3f) / 2f * R);
            var z = cellSize * (1.5f * R);
            return new Vector3(x, elevation, z);
        }
    }
}
