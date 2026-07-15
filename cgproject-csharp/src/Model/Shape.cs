using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;

namespace Draw
{
	/// <summary>
	/// Базовия клас на примитивите, който съдържа общите характеристики на примитивите.
	/// </summary>
	[Serializable]
	public abstract class Shape
	{
		#region Constructors
		
		public Shape()
		{
		}
		
		public Shape(RectangleF rect)
		{
			rectangle = rect;
		}
		
		public Shape(Shape shape)
		{
			this.Height = shape.Height;
			this.Width = shape.Width;
			this.Location = shape.Location;
			this.rectangle = shape.rectangle;
			
			this.FillColor =  shape.FillColor;
		}

		public abstract Shape Clone();
        #endregion

        #region Properties

        /// <summary>
        /// Обхващащ правоъгълник на елемента.
        /// </summary>
        private RectangleF rectangle;		
		public virtual RectangleF Rectangle {
			get { return rectangle; }
			set { rectangle = value; }
		}
		
		/// <summary>
		/// Широчина на елемента.
		/// </summary>
		public virtual float Width {
			get { return Rectangle.Width; }
			set { rectangle.Width = value; }
		}
		
		/// <summary>
		/// Височина на елемента.
		/// </summary>
		public virtual float Height {
			get { return Rectangle.Height; }
			set { rectangle.Height = value; }
		}
		
		/// <summary>
		/// Горен ляв ъгъл на елемента.
		/// </summary>
		public virtual PointF Location {
			get { return Rectangle.Location; }
			set { rectangle.Location = value; }
		}
		
		/// <summary>
		/// Цвят на елемента.
		/// </summary>
		private Color fillColor;		
		public virtual Color FillColor {
			get { return fillColor; }
			set { fillColor = value; }
		}

		private Color strokeColor = Color.Red;

		public virtual Color StrokeColor { 
			get { Color argb = Color.FromArgb(Opacity, FillColor);
				  return argb;
			}
			set { strokeColor = value; }
        }

		private int strokeWidth = 1;

		public virtual int StrokeWidth
		{ 
			get { return strokeWidth; }
			set { strokeWidth = value; }
        }

		private int opacity = 255;

		public virtual int Opacity { 
			get { return opacity; }
			set { opacity = value; }
        }

        public virtual Point pt1 { 
			get { return new Point((int)Location.X, (int)Location.Y); }
			set { }
        }

		public virtual Point pt2 { 
			get { return new Point((int)(Location.X + Width), (int)(Location.Y + Height)); }
			set { }
        }

		private int rotateAngle = 0;
		public virtual int RotateAngle 
		{
			get { return rotateAngle; }
			set { rotateAngle = value; }
        }

		private int scale = 1;
		public virtual int Scale
		{ 
			get { return scale; }
			set { scale = value; }
        }

		[NonSerialized]
        private Matrix transformationMatrix = new Matrix();

		public virtual Matrix TransformationMatrix
		{ 
			get { return transformationMatrix; }
			set { transformationMatrix = value; }
        }

		private string name = "";

		public virtual string Name 
		{
			get { return name; }
			set { name = value; }
        }

        #endregion


        /// <summary>
        /// Проверка дали точка point принадлежи на елемента.
        /// </summary>
        /// <param name="point">Точка</param>
        /// <returns>Връща true, ако точката принадлежи на елемента и
        /// false, ако не пренадлежи</returns>
        public virtual bool Contains(PointF point)
		{
            PointF[] pts = new PointF[] { point };
            using (Matrix m = TransformationMatrix.Clone())
            {
                m.Invert();
                m.TransformPoints(pts);
            }
            return Rectangle.Contains(pts[0].X, pts[0].Y);
        }
		
		/// <summary>
		/// Визуализира елемента.
		/// </summary>
		/// <param name="grfx">Къде да бъде визуализиран елемента.</param>
		public virtual void DrawSelf(Graphics grfx)
		{
			// shape.Rectangle.Inflate(shape.BorderWidth, shape.BorderWidth);
		}
	}
}
