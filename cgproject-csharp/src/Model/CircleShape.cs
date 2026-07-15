using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw.src.Model
{
    [Serializable]
    internal class CircleShape : Shape
    {
        #region Constructor

        public CircleShape(RectangleF rect) : base(rect)
        {
        }

        public CircleShape(CircleShape rectangle) : base(rectangle)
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
            if (base.Contains(point))
                // Проверка дали е в обекта само, ако точката е в обхващащия правоъгълник.
                // В случая на правоъгълник - директно връщаме true
                return true;
            else
                // Ако не е в обхващащия правоъгълник, то неможе да е в обекта и => false
                return false;
        }

        public override Shape Clone()
        {
            CircleShape copy = new CircleShape(this.Rectangle);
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

            grfx.DrawEllipse(Pens.Black,
                Rectangle.X,
                Rectangle.Y,
                Rectangle.Width,
                Rectangle.Height
                );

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

