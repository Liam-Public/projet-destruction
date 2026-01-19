using System.Collections.Generic;
using UnityEngine;
using System;

namespace Rendering
{
    /// <summary>
    /// Used to draw arrows and point in the scene, for visualising forces and stuff
    /// </summary>
    public class LineManager : MonoBehaviour
    {
        public static LineManager instance { get; private set; }

        [Header("General line settings")]
        [SerializeField] private Material lineMaterial;

        [Header("Stress arrow settings")]
        [SerializeField] private Gradient arrowGradient;
        [SerializeField] private float arrowMinStress, arrowMaxStress;

        public bool renderLines;
        private readonly HashSet<LineObject> lineObjects = new HashSet<LineObject>();


        private void Awake()
        {
            if (instance == null)
                instance = this;
        }


        public void OnRenderObject()
        {
            GL.PushMatrix();
            GL.Begin(GL.LINES);
            lineMaterial.SetPass(0);

            foreach (LineObject line in lineObjects)
            {
                if (line.state is LineObject.LineState.Immortal or LineObject.LineState.EphemeralImmortal || renderLines)
                    line.RenderLine();
            }

            GL.End();
            GL.PopMatrix();
        }

        private void Update()
        {
            lineObjects.RemoveWhere(lineObject => lineObject.state is LineObject.LineState.EphemeralImmortal or LineObject.LineState.Ephemeral);
        }



        public void ClearLines() => lineObjects.Clear();




        public void DrawSquare(Vector3 pos, Vector3 normal, Color color, LineObject.LineState state, Quaternion rotation)
        {
            rotation.Normalize();
            normal.Normalize();
            
            Vector3 scale = rotation * Vector3.one;

            Vector3 delta = Vector3.ProjectOnPlane(scale, normal);
            Vector3 dX = Vector3.Project(delta, rotation * Vector3.right);
            Vector3 dY = Vector3.Project(delta, rotation * Vector3.up);
            Vector3 dZ = Vector3.Project(delta, rotation * Vector3.forward);
            Vector3 posMin = pos + 0.5f * normal - 0.5f * delta;
            Vector3 posMax = posMin + delta;

            LineObject rectangle = new LineObject(color, state);

            rectangle.AddLine(posMin, posMin + dY);
            rectangle.AddLine(posMin, posMin + dX);
            rectangle.AddLine(posMin, posMin + dZ);

            rectangle.AddLine(posMax, posMax - dY);
            rectangle.AddLine(posMax, posMax - dX);
            rectangle.AddLine(posMax, posMax - dZ);

            rectangle.AddLine(posMin + dX, posMin + dX + dY);
            rectangle.AddLine(posMin + dZ, posMin + dZ + dY);

            rectangle.AddLine(posMin + dY, posMin + dY + dX);
            rectangle.AddLine(posMin + dY, posMin + dY + dZ);

            rectangle.AddLine(posMax - dY, posMax - dY - dX);
            rectangle.AddLine(posMax - dY, posMax - dY - dZ);

            lineObjects.Add(rectangle);
        }

        public void DrawCross(Vector3 pos, Quaternion rotation, Color color, LineObject.LineState state = LineObject.LineState.Normal)
        {
            LineObject cross = new LineObject(color, state);
            cross.AddLine(pos - Vector3.up * 0.5f, pos + Vector3.up * 0.5f);
            cross.AddLine(pos - Vector3.right * 0.5f, pos + Vector3.right * 0.5f);
            cross.AddLine(pos - Vector3.forward * 0.5f, pos + Vector3.forward * 0.5f);
            lineObjects.Add(cross);
        }



        public void DrawStressArrow(Vector3 pos, Vector3 direction, float stressValue, LineObject.LineState state = LineObject.LineState.Normal)
        {
            if (stressValue <= 0)
                return;

            Color color = arrowGradient.Evaluate(Math.Clamp(stressValue, arrowMinStress, arrowMaxStress) / arrowMaxStress);
            DrawArrow(pos, direction, color, state);
        }



        //Modified code from https://discussions.unity.com/t/debug-drawarrow/442586
        public void DrawArrow(Vector3 pos, Vector3 direction, Color color, LineObject.LineState state = LineObject.LineState.Normal)
        {
            if (direction.magnitude == 0) return;
            Vector3 right = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 + 20, 0) * new Vector3(0, 0, 1);
            Vector3 left = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 - 20, 0) * new Vector3(0, 0, 1);
            Vector3 front = Quaternion.LookRotation(direction) * Quaternion.Euler(180 + 20, 0, 0) * new Vector3(0, 0, 1);
            Vector3 back = Quaternion.LookRotation(direction) * Quaternion.Euler(180 - 20, 0, 0) * new Vector3(0, 0, 1);

            LineObject arrow = new LineObject(color, state);

            Vector3 posB = pos + direction;
            arrow.AddLine(pos, posB);
            arrow.AddLine(posB, posB + right * 0.4f);
            arrow.AddLine(posB, posB + left * 0.4f);
            arrow.AddLine(posB, posB + front * 0.4f);
            arrow.AddLine(posB, posB + back * 0.4f);

            lineObjects.Add(arrow);
        }



        //Modified code from https://discussions.unity.com/t/debug-drawarrow/442586
        public void DrawLine(Vector3 pos, Vector3 direction, Color color, LineObject.LineState state = LineObject.LineState.Normal)
        {
            LineObject line = new LineObject(color, state);

            Vector3 posB = pos + direction;
            line.AddLine(pos, posB);

            lineObjects.Add(line);
        }
    }
}