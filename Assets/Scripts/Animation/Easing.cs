using UnityEngine;

namespace SlotMachine.Animation
{
    /// <summary>
    /// Easing curves used by the reel spin and the UI transitions. Kept as plain
    /// functions so the motion can be reasoned about and reused.
    /// </summary>
    public static class Easing
    {
        public static float Linear(float t) => t;

        public static float InQuad(float t) => t * t;

        public static float OutQuad(float t) => 1f - (1f - t) * (1f - t);

        public static float OutCubic(float t)
        {
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }

        public static float InOutCubic(float t) =>
            t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;

        /// <summary>Overshoots past 1 and settles back, for a punchy pop.</summary>
        public static float OutBack(float t, float overshoot = 1.7f)
        {
            float c3 = overshoot + 1f;
            float inv = t - 1f;
            return 1f + c3 * inv * inv * inv + overshoot * inv * inv;
        }

        /// <summary>A damped bounce that settles on 1, used when a reel locks into place.</summary>
        public static float OutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (t < 1f / d1) return n1 * t * t;
            if (t < 2f / d1)
            {
                t -= 1.5f / d1;
                return n1 * t * t + 0.75f;
            }
            if (t < 2.5f / d1)
            {
                t -= 2.25f / d1;
                return n1 * t * t + 0.9375f;
            }
            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }

        /// <summary>Damped sine wobble, 0 at both ends, for the reel settle.</summary>
        public static float Wobble(float t, float cycles = 2f, float decay = 6f) =>
            Mathf.Sin(t * Mathf.PI * 2f * cycles) * Mathf.Exp(-decay * t) * (1f - t);
    }
}
