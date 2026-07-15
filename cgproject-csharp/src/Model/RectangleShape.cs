using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
	/// <summary>
	/// Класът правоъгълник е основен примитив, който е наследник на базовия Shape.
	/// </summary>
	[Serializable]
	public class RectangleShape : Shape
	{
		#region Constructor
		
		public RectangleShape(RectangleF rect) : base(rect)
		{
		}
		
		public RectangleShape(RectangleShape rectangle) : base(rectangle)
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
			if (point.X > Location.X && point.X < Location.X + Width &&
				point.Y > Location.Y && point.Y < Location.Y + Height)  
				// Проверка дали е в обекта само, ако точката е в обхващащия правоъгълник.
				// В случая на правоъгълник - директно връщаме true
				return true;
			else
				// Ако не е в обхващащия правоъгълник, то неможе да е в обекта и => false
				return false;
		}

		public override Shape Clone()
		{
            RectangleShape copy = new RectangleShape(this.Rectangle);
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
                grfx.DrawRectangle(pen, Rectangle.X, Rectangle.Y, Rectangle.Width, Rectangle.Height);
            }
            Color fillWithOpacity = Color.FromArgb(Opacity, FillColor);
            using (SolidBrush brush = new SolidBrush(fillWithOpacity))
            {
                grfx.FillRectangle(brush, Rectangle.X, Rectangle.Y, Rectangle.Width, Rectangle.Height);
            }

            grfx.Restore(state);
        }
    }
}
