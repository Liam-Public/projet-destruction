using System;
using UnityEngine;
using Utils;

namespace Stress
{
    /// <summary>
    /// Represents an external force that varies over time
    /// </summary>
    public class Force : IEquatable<Force>
    {
        private readonly float lifeSpan;
        private readonly Vector3 force;
        private readonly EasingFunction easingFunction;
        private float timeLived;
        private float timeRemaining => lifeSpan - timeLived;
        public bool isExpired => timeLived >= lifeSpan;
        private float lastTime;
        private float lastDeltaTime;

        public Force(float lifeSpan, Vector3 force, EasingFunction easingFunction)
        {
            this.lifeSpan = lifeSpan;
            this.force = force;
            this.easingFunction = easingFunction;
            this.timeLived = 0f;
            lastTime = Time.time;
        }

        public Vector3 GetAverageForceSinceLastCalculated()
        {
            return force * (float)(easingFunction.ApplyDerivative(timeLived / lifeSpan) + easingFunction.ApplyDerivative((timeLived - lastDeltaTime) / lifeSpan)) / 2f;
        }

        public void ConsiderCalculated()
        {
            float time = Time.time;
            timeLived += lastDeltaTime;
            float deltaTime = Math.Min(time - lastTime, timeRemaining);
            lastTime = time;
            lastDeltaTime = deltaTime;
        }

        public bool Equals(Force other)
        {
            return other != null && lifeSpan.Equals(other.lifeSpan) && force.Equals(other.force) && easingFunction == other.easingFunction;
        }

        public override bool Equals(object obj)
        {
            return obj is Force other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(lifeSpan, force, (int)easingFunction);
        }
    }
}