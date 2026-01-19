using System.Collections.Generic;
using UnityEngine;

namespace Rendering
{
    /// <summary>
    /// A single line. Used by LineManager to draw its shapes
    /// </summary>
    public class LineObject
    {
        private readonly HashSet<Line> linesToRender;
        private readonly Color color;
        public LineState state { private set; get; }

        public LineObject(Color color, LineState state)
        {
            linesToRender = new ();
            this.color = color;
            this.state = state;
        }



        public void RenderLine()
        {
            GL.Color(color);
            foreach (Line line in linesToRender)
            {
                GL.Vertex3(line.posA.x, line.posA.y, line.posA.z);
                GL.Vertex3(line.posB.x, line.posB.y, line.posB.z);
            }
        }



        public void AddLine(Vector3 posA, Vector3 posB)
        {
            linesToRender.Add(new Line(posA, posB));
        }



        private class Line
        {
            public readonly Vector3 posA, posB;

            public Line(Vector3 posA, Vector3 posB)
            {
                this.posA = posA;
                this.posB = posB;
            }
        }



        public enum LineState
        {
            /// render once
            Ephemeral,

            /// render once, even if line manager set not to render
            EphemeralImmortal,

            /// always render, even if line manager set not to render
            Immortal,

            /// no modification applied
            Normal
        }
    }
}