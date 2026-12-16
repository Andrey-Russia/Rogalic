using System;
using System.Collections.Generic;

namespace Rogalik
{
    public static class WeightedChoice
    {
        public static int Select(IReadOnlyList<float> weights, double unitRoll)
        {
            if (double.IsNaN(unitRoll) || unitRoll < 0d || unitRoll > 1d)
                throw new ArgumentOutOfRangeException(nameof(unitRoll));
            double total = 0d;
            int last = -1;
            for (int index = 0; index < weights.Count; index++)
            {
                float weight = weights[index];
                if (float.IsNaN(weight) || float.IsInfinity(weight) || weight < 0f)
                    throw new ArgumentException("Weights must be finite and non-negative.", nameof(weights));
                if (weight == 0f) continue;
                total += weight;
                last = index;
            }
            if (last < 0) throw new ArgumentException("At least one weight must be positive.", nameof(weights));
            double threshold = unitRoll * total;
            for (int index = 0; index < weights.Count; index++)
            {
                threshold -= weights[index];
                if (threshold < 0d) return index;
            }
            return last;
        }
    }
}
