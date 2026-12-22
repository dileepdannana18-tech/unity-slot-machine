using System;
using System.Collections;
using UnityEngine;

namespace SlotMachine.Animation
{
    /// <summary>
    /// Minimal coroutine tween helpers. The project deliberately has no tweening
    /// dependency: these few functions cover everything the game animates.
    /// </summary>
    public static class Tween
    {
        public static IEnumerator Run(float duration, Action<float> apply, Func<float, float> ease = null)
        {
            ease = ease ?? Easing.Linear;
            if (duration <= 0f)
            {
                apply(1f);
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                apply(ease(t));
                yield return null;
            }
            apply(ease(1f));
        }

        public static IEnumerator Delay(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        /// <summary>Scales a transform up and back down, used for win highlights.</summary>
        public static IEnumerator Pulse(Transform target, float peakScale, float duration)
        {
            if (target == null) yield break;
            Vector3 baseScale = target.localScale;
            yield return Run(duration, t =>
            {
                if (target == null) return;
                float s = 1f + (peakScale - 1f) * Mathf.Sin(t * Mathf.PI);
                target.localScale = baseScale * s;
            });
            if (target != null) target.localScale = baseScale;
        }
    }
}
