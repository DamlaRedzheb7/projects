using Draw.src.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization.Formatters.Binary;

namespace Draw
{
	/// <summary>
	/// Класът, който ще бъде използван при управляване на диалога.
	/// </summary>
	public class DialogProcessor : DisplayProcessor
	{
		#region Constructor

		public DialogProcessor()
		{
		}

		#endregion

		#region Properties

		/// <summary>
		/// Избран елемент.
		/// </summary>
		private List<Shape> selection = new List<Shape>();
		public List<Shape> Selection
		{
			get { return selection; }
			set { selection = value; }
		}

		/// <summary>
		/// Дали в момента диалога е в състояние на "влачене" на избрания елемент.
		/// </summary>
		private bool isDragging;
		public bool IsDragging
		{
			get { return isDragging; }
			set { isDragging = value; }
		}

		/// <summary>
		/// Последна позиция на мишката при "влачене".
		/// Използва се за определяне на вектора на транслация.
		/// </summary>
		private PointF lastLocation;
		public PointF LastLocation
		{
			get { return lastLocation; }
			set { lastLocation = value; }
		}

		#endregion

		/// <summary>
		/// Добавя примитив - правоъгълник на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomRectangle()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			RectangleShape rect = new RectangleShape(new Rectangle(x, y, 100, 200));
			rect.FillColor = Color.White;

			ShapeList.Add(rect);
		}

		/// <summary>
		/// Добавя примитив - елипса на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomEllipse()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			ElipseShape elp = new ElipseShape(new Rectangle(x, y, 100, 200));
			elp.FillColor = Color.Blue;

			ShapeList.Add(elp);
		}

		/// <summary>
		/// Добавя примитив - кръг на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomCircle()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			CircleShape circle = new CircleShape(new Rectangle(x, y, 100, 100));
			circle.FillColor = Color.GreenYellow;

			ShapeList.Add(circle);
		}

        public void AddRandomCircleWithLines()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            CircleWithLinesShape circleWithLines = new CircleWithLinesShape(new Rectangle(x, y, 200, 200));
            circleWithLines.FillColor = Color.White;

            ShapeList.Add(circleWithLines);
        }

        /// <summary>
        /// Добавя примитив - кръг на произволно място върху клиентската област.
        /// </summary>
        public void AddRandomLine()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			LineShape line = new LineShape(new Rectangle(x, y, 100, 200));
			line.FillColor = Color.Black;

			ShapeList.Add(line);
		}

		public void AddRandomPentagon()
		{
			Random rnd = new Random();
			int x = rnd.Next(100, 1000);
			int y = rnd.Next(100, 600);

			PentagonShape pentagon = new PentagonShape(new Rectangle(x, y, 200, 200));
			pentagon.FillColor = Color.Orange;

			ShapeList.Add(pentagon);
		}

        public void AddRandomFigure()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            ExamFigure circle = new ExamFigure(new Rectangle(x, y, 100, 100));
            circle.FillColor = Color.LightBlue;

            ShapeList.Add(circle);
        }

        /// <summary>
        /// Проверява дали дадена точка е в елемента.
        /// Обхожда в ред обратен на визуализацията с цел намиране на
        /// "най-горния" елемент т.е. този който виждаме под мишката.
        /// </summary>
        /// <param name="point">Указана точка</param>
        /// <returns>Елемента на изображението, на който принадлежи дадената точка.</returns>
        public Shape ContainsPoint(PointF point)
		{
			for (int i = ShapeList.Count - 1; i >= 0; i--)
			{
				if (ShapeList[i].Contains(point))
				{
					return ShapeList[i];
				}
			}
			return null;
		}

        /// <summary>
        /// Транслация на избраният елемент на вектор определен от <paramref name="p>p</paramref>
        /// </summary>
        /// <param name="p">Вектор на транслация.</param>
        public void TranslateTo(PointF p)
        {
            if (Selection.Count == 0) return;

            float dx = p.X - lastLocation.X;
            float dy = p.Y - lastLocation.Y;

            foreach (Shape item in Selection)
            {
                item.Location = new PointF(item.Location.X + dx, item.Location.Y + dy);
                RebuildMatrix(item);

                // ако е група — мести и субфигурите
                if (item is GroupShape group)
                {
                    foreach (Shape sub in group.SubShapes)
                    {
                        sub.Location = new PointF(sub.Location.X + dx, sub.Location.Y + dy);
                        RebuildMatrix(sub);
                    }
                }
            }

            lastLocation = p;
        }

        public override void Draw(Graphics grfx)
        {
            base.Draw(grfx);
            if (Selection.Count == 0) return;

            foreach (Shape item in Selection)
            {
                var state = grfx.Save();

                grfx.MultiplyTransform(item.TransformationMatrix);

                grfx.DrawRectangle(
                    Pens.Black,
                    item.Location.X - 3,
                    item.Location.Y - 3,
                    item.Width + 6,
                    item.Height + 6
                );

                grfx.Restore(state);
            }
        }
        public void RotateAngle(int angle)
		{
            if (Selection.Count == 0) return;
            foreach (Shape item in Selection)
            {
                item.RotateAngle += angle;
                RebuildMatrix(item);
            }
        }

		public void ScaleSelected() 
		{
            if (Selection.Count == 0) return;
            foreach (Shape item in Selection)
            {
                RebuildMatrix(item);
            }
        }

		public void GroupSelected() 
		{
            if (Selection.Count < 2) return;

            float minX = float.MaxValue;
            float minY = float.MaxValue;
            float maxX = float.MinValue;
            float maxY = float.MinValue;

            foreach (Shape item in Selection)
            {
                if (item.Location.X < minX)
                    minX = item.Location.X;

                if (item.Location.Y < minY)
                    minY = item.Location.Y;

                if (item.Location.X + item.Width > maxX)
                    maxX = item.Location.X + item.Width;  

                if (item.Location.Y + item.Height > maxY)
                    maxY = item.Location.Y + item.Height;  
            }

            GroupShape group = new GroupShape(new RectangleF(minX, minY, maxX - minX, maxY - minY));
            group.SubShapes = Selection;

            foreach (Shape item in group.SubShapes)
                ShapeList.Remove(item);

            ShapeList.Add(group);

            
            Selection = new List<Shape> { group };
        }

		public void UngroupSelected()
		{ 
			if(Selection.Count == 0) return;

			List<Shape> newSelection = new List<Shape>();

			foreach (Shape item in Selection) 
			{
				if(item is GroupShape group)				
				{
					foreach (Shape sub in group.SubShapes)
					{
						newSelection.Add(sub);
						ShapeList.Add(sub);
					}

					ShapeList.Remove(group);
                }

				else
				{
					newSelection.Add(item);
                }
            }

			Selection = newSelection;
        }

		public void CopySelected()
		{
            List<Shape> copies = new List<Shape>();

            foreach (Shape item in Selection)
            {
                Shape copy = item.Clone();
                copy.Location = new PointF(item.Location.X + 20, item.Location.Y + 20);
                RebuildMatrix(copy);
                ShapeList.Add(copy);
                copies.Add(copy);
            }

            Selection = copies;
        }
		public void RebuildMatrix(Shape item)
		{
            float cx = item.Location.X + item.Width / 2;
            float cy = item.Location.Y + item.Height / 2;

            Matrix m = new Matrix();
            m.Translate(cx, cy);
            m.Rotate(item.RotateAngle);
            m.Scale(item.Scale, item.Scale);
            m.Translate(-cx, -cy);

            item.TransformationMatrix = m;
        }

		public void SaveToFile(string filePath)
		{
			if(ShapeList.Count == 0) return;

			BinaryFormatter formatter = new BinaryFormatter();

			using (var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
			{ 
				formatter.Serialize(stream, ShapeList);
            }
        }

        public void LoadFromFile(string filePath)
        {
            if (!System.IO.File.Exists(filePath)) return;

            BinaryFormatter formatter = new BinaryFormatter();

            using (var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                ShapeList = (List<Shape>)formatter.Deserialize(stream);
            }

			foreach (Shape item in ShapeList)
			{ 
				RebuildMatrix(item);
				if (item is GroupShape group)
				{ 
					foreach (Shape sub in group.SubShapes)
					{
						RebuildMatrix(sub);
					}
				}
            }
        }
    }
}
