using System;
using UnityEngine;

namespace Utils
{
    // Define an extension method in a non-nested static class.
    public static class Extensions
    {
        //functions taken from easings.net
        public static double Apply(this EasingFunction function, float t)
        {
            return function switch
            {
                EasingFunction.EaseInSine => 1 - Math.Cos((t * Math.PI) / 2),
                EasingFunction.EaseOutSine => 1 - Math.Sin((t * Math.PI) / 2),
                EasingFunction.EaseInOutSine => -(Math.Cos(Math.PI * t) - 1) / 2,
                EasingFunction.EaseInExpo => t == 0 ? 0 : Math.Pow(2, 10 * t - 10),
                EasingFunction.EaseOutExpo => Mathf.Approximately(t, 1) ? 1 : 1 - Math.Pow(2, -10 * t),
                _ => throw new ArgumentOutOfRangeException(nameof(function), function, null)
            };
        }

        //If we take the derivative of an easing function, we get a function whose area under the curve between 0 and 1 is  equal to 1.
        //this is usefull, because we can now apply a force over a given time using this derivative and small enough t values.
        //More formally, this function can be used to calculate the yank (https://en.wikipedia.org/wiki/Yank_(physics), which can then
        //be multiplied by some time scalar to get Newtons and "smooth out" the force application
        //The derivatives are from wolfram alpha
        public static double ApplyDerivative(this EasingFunction function, float t)
        {
            return function switch
            {
                EasingFunction.EaseInSine => 0.5f * Math.PI * Math.Sin((Math.PI * t) / 2f),
                EasingFunction.EaseOutSine => -0.5f * Math.PI * Math.Cos((Math.PI * t) / 2f),
                EasingFunction.EaseInOutSine => 0.5f * Math.PI * Math.Sin(Math.PI * t),
                EasingFunction.EaseInExpo => 5 * Math.Log(2) * Math.Pow(2, 10 * t - 9),
                EasingFunction.EaseOutExpo => 5 * Math.Log(2) * Math.Pow(2, -10 * t + 1),
                _ => throw new ArgumentOutOfRangeException(nameof(function), function, null)
            };
        }
    }

    /// <summary>
    /// An easing function. This allows to get both the position (apply) and the speed (applyDerivative)
    /// </summary>
    public enum EasingFunction
    {
        EaseInSine,
        EaseOutSine,
        EaseInOutSine,
        EaseInExpo,
        EaseOutExpo,
    }
}