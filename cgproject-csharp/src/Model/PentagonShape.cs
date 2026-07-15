using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
	/// <summary>
	/// Класът правоъгълник е основен примитив, който е наследник на базовия Shape.
	/// </summary>
	[Serializable]
    public class PentagonShape : Shape
	{
		#region Constructor

		public PentagonShape(RectangleF rect) : base(rect)
		{
		}

		public PentagonShape(PentagonShape rectangle) : base(rectangle)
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
			PentagonShape copy = new PentagonShape(this.Rectangle);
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

            PointF[] points = new PointF[5];
            points[0] = new PointF(Rectangle.X + Rectangle.Width / 2, Rectangle.Y);
            points[1] = new PointF(Rectangle.X + Rectangle.Width, Rectangle.Y + Rectangle.Height / 3);
            points[2] = new PointF(Rectangle.X + 4 * Rectangle.Width / 5, Rectangle.Y + Rectangle.Height);
            points[3] = new PointF(Rectangle.X + Rectangle.Width / 5, Rectangle.Y + Rectangle.Height);
            points[4] = new PointF(Rectangle.X, Rectangle.Y + Rectangle.Height / 3);

            grfx.DrawPolygon(Pens.Black, points);

            /*    PointF rightCenter =
						new PointF(
						(points[1].X + points[2].X) / 2,
						(points[1].Y + points[2].Y) / 2
			);*/

            using (Pen pen = new Pen(Color.Black, StrokeWidth))
            {
                grfx.DrawPolygon(pen, points);
            }

            Color fillWithOpacity = Color.FromArgb(Opacity, FillColor);

            using (SolidBrush brush = new SolidBrush(fillWithOpacity))
            {
                grfx.FillPolygon(brush, points);
            }

            grfx.Restore(state);
        }
    }
}
