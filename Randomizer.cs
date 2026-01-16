using OpenTK;
using System;
using System.Drawing;

namespace Tema04
{
    class Randomizer
    {
        private readonly Random r;

        private const int LOW_INT_VAL = -25;
        private const int HIGH_INT_VAL = 25;

        private const int LOW_COORD_VAL = -50;
        private const int HIGH_COORD_VAL = 50;

        // A small curated palette (looks nicer than full RGB random).
        private static readonly Color[] Palette =
        {
            Color.FromArgb(239, 71, 111),  // pink-red
            Color.FromArgb(255, 209, 102), // warm yellow
            Color.FromArgb(6, 214, 160),   // mint
            Color.FromArgb(17, 138, 178),  // teal-blue
            Color.FromArgb(7, 59, 76),     // deep blue
            Color.FromArgb(180, 180, 190), // soft gray
        };

        public Randomizer()
        {
            r = new Random();
        }

        // Old behavior (full RGB random) – kept if you still need it.
        public Color RandomColor()
        {
            int genR = r.Next(0, 255);
            int genG = r.Next(0, 255);
            int genB = r.Next(0, 255);
            return Color.FromArgb(genR, genG, genB);
        }

        // New behavior used by Window.cs (palette-based).
        public Color RandomPaletteColor()
        {
            return Palette[r.Next(0, Palette.Length)];
        }

        public Vector3 Random3DPoint()
        {
            int genA = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            int genB = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            int genC = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            return new Vector3(genA, genB, genC);
        }

        public int RandomInt()
        {
            return r.Next(LOW_INT_VAL, HIGH_INT_VAL);
        }

        public int RandomInt(int minval, int maxval)
        {
            return r.Next(minval, maxval);
        }

        public int RandomInt(int maxval)
        {
            return r.Next(maxval);
        }
    }
}
