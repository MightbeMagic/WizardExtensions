using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace WizardLibrary
{
    static public class Helpers
    {
        public const float maxBust = 125.7f;
        public const float minBust = 81.6f;
        public const float maxWaist = 102.2f;
        public const float minWaist = 61.4f;
        public const float maxHips = 129.9f;
        public const float minHips = 94.6f;
        /// <summary>
        /// Turns the cm sizing used in game into the float value used in story mods. Does not clamp to 0 / 1 for sizing clients with unlocked sizing requirements.
        /// </summary>
        /// <param name="bust">The size in cm</param>
        /// <param name="waist">The size in cm</param>
        /// <param name="hips">The size in cm</param>
        /// <returns>The size as a Measurements object</returns>
        public static Measurements CalculateValueForClientSize(float bust, float waist, float hips)
        {
            return new Measurements
            {
                bust = CalculateSize(bust, minBust, maxBust),
                waist = CalculateSize(waist, minWaist, maxWaist),
                hips = CalculateSize(hips, minHips, maxHips)
            };
        }
        public static Measurements CalculateValueForClientSize(Measurements size)
        {
            return new Measurements
            {
                bust = CalculateSize(size.bust, minBust, maxBust),
                waist = CalculateSize(size.waist, minWaist, maxWaist),
                hips = CalculateSize(size.hips, minHips, maxHips)
            };
        }

        private static float CalculateSize(float size, float min, float max)
        {
            return (size - min) / (max - min);

        }
        public static bool IsNull<T> (this T input)
        {
            return input == null;
        }

        public static bool IsNullOrEmpty<T>(this T input) where T : IEnumerable<T>
        {
            return (input == null) || (input.Count() == 0);
        }
    }

}
