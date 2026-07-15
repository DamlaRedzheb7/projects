using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
	/// <summary>
	/// Класът правоъгълник е основен примитив, който е наследник на базовия Shape.
	/// </summary>
	[Serializable]
	public class GroupShape : Shape
	{
		public List<Shape> SubShapes = new List<Shape>();
        #region Constructor

        public GroupShape(RectangleF rect) : base(rect)
		{
		}
		
		public GroupShape(GroupShape rectangle) : base(rectangle)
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
			PointF[] pts = new PointF[] {point};

            using (Matrix m = TransformationMatrix.Clone()) 
			{ 
				m.Invert();
				m.TransformPoints(pts);
            }	
            foreach (Shape shape in SubShapes)
			{
				if (shape.Contains(pts[0])) return true;
			}
			return false;
		}

		public override Shape Clone()
		{
			GroupShape copy = new GroupShape(this.Rectangle);
			copy.FillColor = this.FillColor;
			copy.StrokeWidth = this.StrokeWidth;
			copy.Opacity = this.Opacity;
			copy.RotateAngle = this.RotateAngle;
			copy.Scale = this.Scale;
			foreach (Shape shape in SubShapes)
			{
				copy.SubShapes.Add(shape.Clone());
			}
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

            foreach (Shape shape in SubShapes)
            {
                shape.DrawSelf(grfx);
            }

            grfx.Restore(state);
        }
	}
}
