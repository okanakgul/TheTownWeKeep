using UnityEngine;
using UnityEngine.UIElements;

namespace TownWeKeep
{
    internal sealed class TownHudIcon : VisualElement
    {
        internal enum Symbol { Logs, Planks, Grain, Stone, Home, Workers }

        private readonly Symbol symbol;
        private readonly Color color;

        internal TownHudIcon(Symbol symbol, Color color)
        {
            this.symbol = symbol;
            this.color = color;
            pickingMode = PickingMode.Ignore;
            AddToClassList("town-icon");
            generateVisualContent += Draw;
        }

        private void Draw(MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;
            painter.fillColor = color;
            painter.strokeColor = color;
            painter.lineWidth = 1.65f;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;

            switch (symbol)
            {
                case Symbol.Logs:
                    Circle(painter, 7f, 10f, 4f, false);
                    Circle(painter, 11f, 18f, 4f, false);
                    Stroke(painter, new(7f, 6f), new(17f, 4f), new(21f, 6f), new(21f, 11f), new(8f, 14f));
                    Stroke(painter, new(11f, 14f), new(20f, 12f), new(24f, 14f), new(24f, 18f), new(12f, 22f));
                    break;
                case Symbol.Planks:
                    Outline(painter, new(3f, 9f), new(19f, 5f), new(24f, 8f), new(7f, 13f), new(3f, 9f));
                    Outline(painter, new(3f, 15f), new(19f, 11f), new(24f, 14f), new(7f, 19f), new(3f, 15f));
                    Stroke(painter, new(6f, 21f), new(9f, 23f), new(23f, 19f));
                    break;
                case Symbol.Grain:
                    Stroke(painter, new(7f, 23f), new(18f, 5f));
                    Fill(painter, new(17f, 8f), new(17f, 3f), new(22f, 1f), new(21f, 6f));
                    Fill(painter, new(15f, 12f), new(11f, 11f), new(10f, 5f), new(15f, 7f));
                    Fill(painter, new(13f, 15f), new(17f, 11f), new(23f, 10f), new(20f, 15f));
                    Fill(painter, new(11f, 18f), new(7f, 16f), new(5f, 10f), new(10f, 13f));
                    Fill(painter, new(9f, 21f), new(14f, 17f), new(20f, 17f), new(16f, 21f));
                    break;
                case Symbol.Stone:
                    Outline(painter, new(3f, 18f), new(7f, 7f), new(16f, 5f), new(23f, 12f), new(22f, 21f),
                        new(9f, 23f), new(3f, 18f));
                    Stroke(painter, new(7f, 7f), new(12f, 14f), new(23f, 12f));
                    Stroke(painter, new(12f, 14f), new(9f, 23f));
                    break;
                case Symbol.Home:
                    Stroke(painter, new(3f, 13f), new(13f, 4f), new(23f, 13f));
                    Stroke(painter, new(6f, 12f), new(6f, 22f), new(20f, 22f), new(20f, 12f));
                    Stroke(painter, new(11f, 22f), new(11f, 16f), new(15f, 16f), new(15f, 22f));
                    break;
                case Symbol.Workers:
                    Circle(painter, 10f, 8f, 3.2f, true);
                    Circle(painter, 19f, 10f, 2.4f, false);
                    Stroke(painter, new(4f, 21f), new(4f, 18f), new(7f, 14f), new(13f, 14f), new(16f, 18f), new(16f, 21f));
                    Stroke(painter, new(17f, 15f), new(21f, 15f), new(23f, 18f), new(23f, 21f));
                    break;
            }
        }

        private static void Circle(Painter2D painter, float x, float y, float radius, bool solid)
        {
            painter.BeginPath();
            painter.Arc(new Vector2(x, y), radius, 0f, 360f);
            painter.ClosePath();
            if (solid)
                painter.Fill();
            else
                painter.Stroke();
        }

        private static void Outline(Painter2D painter, params Vector2[] points)
        {
            Trace(painter, points);
            painter.ClosePath();
            painter.Stroke();
        }

        private static void Stroke(Painter2D painter, params Vector2[] points)
        {
            Trace(painter, points);
            painter.Stroke();
        }

        private static void Fill(Painter2D painter, params Vector2[] points)
        {
            Trace(painter, points);
            painter.ClosePath();
            painter.Fill();
        }

        private static void Trace(Painter2D painter, Vector2[] points)
        {
            painter.BeginPath();
            painter.MoveTo(points[0]);
            for (int i = 1; i < points.Length; i++)
                painter.LineTo(points[i]);
        }
    }
}
