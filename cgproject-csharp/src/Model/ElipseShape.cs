using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw.src.Model
{
    [Serializable]
    internal class ElipseShape : Shape
    {
        #region Constructor

        public ElipseShape(RectangleF rect) : base(rect)
        {
        }

        public ElipseShape(ElipseShape rectangle) : base(rectangle)
        {
        }

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към правоъгълника.
        /// В случая на правоъгълник този метод може да не бъде пренаписван, защото
        /// Реализацията съвпада с тази на абстрактния клас Shape, който проверява
        /// дали точката е в обхващащия правоъгълник на елемента (а той съвпада с
        /// елемента в този случай).
        /// </summary>
        public override bool Contains(PointF point)
        {

            float x = point.X;
            float y = point.Y;

            float rx = Width / 2f;
            float ry = Height / 2f;

            float h = Location.X + Width / 2;
            float k = Location.Y + Height / 2;

            PointF[] pts = { point };

            using (Matrix m = TransformationMatrix.Clone()) 
            { 
                m.Invert();
                m.TransformPoints(pts);
            }

            x = pts[0].X;
            y= pts[0].Y;

            // Ако не е в обхващащия правоъгълник, то неможе да е в обекта и => false
            return Math.Pow(x - h, 2) / Math.Pow(rx, 2) +
                    Math.Pow(y - k, 2) / Math.Pow(ry, 2) <= 1;

        }

        public override Shape Clone()
        {
            ElipseShape copy = new ElipseShape(this.Rectangle);
            copy.FillColor = this.FillColor;
            copy.StrokeWidth = this.StrokeWidth;
            copy.Opacity = this.Opacity;
            copy.RotateAngle = this.RotateAngle;
            copy.Scale = this.Scale;
            return copy;
        }

        /// <summary>
        /// Частта, визуализираща конкретния примитив.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            base.DrawSelf(grfx);
            var state = grfx.Save();

            grfx.MultiplyTransform(TransformationMatrix);

            using (Pen pen = new Pen(Color.Black, StrokeWidth))
            {
                grfx.DrawEllipse(pen, Rectangle.X, Rectangle.Y, Rectangle.Width, Rectangle.Height);
            }
            Color fillWithOpacity = Color.FromArgb(Opacity, FillColor);
            using (SolidBrush brush = new SolidBrush(fillWithOpacity))
            {
                grfx.FillEllipse(brush, Rectangle.X, Rectangle.Y, Rectangle.Width, Rectangle.Height);
            }

            grfx.Restore(state);
        }
    }
}

