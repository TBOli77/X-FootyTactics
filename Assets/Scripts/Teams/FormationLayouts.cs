using System.Collections.Generic;
using XFootyTactics.Core;

namespace XFootyTactics.Teams
{
    public static class FormationLayouts
    {
        private static readonly HexCoordinate[] HomeCoordinates =
        {
            new HexCoordinate(-6, 0), // Goalkeeper
            new HexCoordinate(-5, -1),
            new HexCoordinate(-5, 1),
            new HexCoordinate(-3, -1),
            new HexCoordinate(-3, 1),
            new HexCoordinate(-1, -1),
            new HexCoordinate(-1, 1)
        };

        public static IReadOnlyList<HexCoordinate> GetLayout(bool home)
        {
            if (home)
            {
                return HomeCoordinates;
            }

            var mirrored = new HexCoordinate[HomeCoordinates.Length];
            for (var i = 0; i < HomeCoordinates.Length; i++)
            {
                var coord = HomeCoordinates[i];
                mirrored[i] = new HexCoordinate(-coord.Q, -coord.R);
            }
            return mirrored;
        }
    }
}
