using System;
using System.Drawing;
using System.Windows.Forms;

namespace Draw
{
	/// <summary>
	/// Върху главната форма е поставен потребителски контрол,
	/// в който се осъществява визуализацията
	/// </summary>
	public partial class MainForm : Form
	{
		/// <summary>
		/// Агрегирания диалогов процесор във формата улеснява манипулацията на модела.
		/// </summary>
		private DialogProcessor dialogProcessor = new DialogProcessor();
		
		private ColorDialog colorDialog = new ColorDialog();

	
        public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}

		/// <summary>
		/// Изход от програмата. Затваря главната форма, а с това и програмата.
		/// </summary>
		void ExitToolStripMenuItemClick(object sender, EventArgs e)
		{
			Close();
		}
		
		/// <summary>
		/// Събитието, което се прихваща, за да се превизуализира при изменение на модела.
		/// </summary>
		void ViewPortPaint(object sender, PaintEventArgs e)
		{
			dialogProcessor.ReDraw(sender, e);
		}
		
		/// <summary>
		/// Бутон, който поставя на произволно място правоъгълник със зададените размери.
		/// Променя се лентата със състоянието и се инвалидира контрола, в който визуализираме.
		/// </summary>
		void DrawRectangleSpeedButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.AddRandomRectangle();
			
			statusBar.Items[0].Text = "Последно действие: Рисуване на правоъгълник";
			
			viewPort.Invalidate();
		}

		/// <summary>
		/// Прихващане на координатите при натискането на бутон на мишката и проверка (в обратен ред) дали не е
		/// щракнато върху елемент. Ако е така то той се отбелязва като селектиран и започва процес на "влачене".
		/// Промяна на статуса и инвалидиране на контрола, в който визуализираме.
		/// Реализацията се диалогът с потребителя, при който се избира "най-горния" елемент от екрана.
		/// </summary>
		void ViewPortMouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
            if (e.Button == MouseButtons.Right)
            {
                Shape temp = dialogProcessor.ContainsPoint(e.Location);
                if (temp != null)
                {
                    if (!dialogProcessor.Selection.Contains(temp))
                    {
                        dialogProcessor.Selection.Clear();
                        dialogProcessor.Selection.Add(temp);
                    }
                    viewPort.Invalidate();
                }
                else
                {
                    dialogProcessor.Selection.Clear();
                    viewPort.Invalidate();
                }
                return;
            }

            if (pickUpSpeedButton.Checked) {
				Shape temp = dialogProcessor.ContainsPoint(e.Location);
				if (temp != null)
				{
					if(dialogProcessor.Selection.Contains(temp))
						dialogProcessor.Selection.Remove(temp);
					else
						dialogProcessor.Selection.Add(temp);

                    if (dialogProcessor.Selection.Count > 0)
					{
						statusBar.Items[0].Text = "Последно действие: Селекция на примитив";
						dialogProcessor.IsDragging = true;
						dialogProcessor.LastLocation = e.Location;
					}
                    viewPort.Invalidate();
                }
			}
		}

		/// <summary>
		/// Прихващане на преместването на мишката.
		/// Ако сме в режм на "влачене", то избрания елемент се транслира.
		/// </summary>
		void ViewPortMouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{

            if (dialogProcessor.IsDragging)
            {
                if (dialogProcessor.Selection != null) statusBar.Items[0].Text = "Последно действие: Влачене";
                dialogProcessor.TranslateTo(e.Location);
                viewPort.Invalidate();
            }
            else
            { 
                Shape temp = dialogProcessor.ContainsPoint(e.Location);
                if (temp != null && !string.IsNullOrEmpty(temp.Name))
                {
                    statusBar.Items[0].Text = $"Име на примитив: {temp.Name}";
                }
                else
                {
                    statusBar.Items[0].Text = "Име на примитив: ";
                }
            }
		}

		/// <summary>
		/// Прихващане на отпускането на бутона на мишката.
		/// Излизаме от режим "влачене".
		/// </summary>
		void ViewPortMouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			dialogProcessor.IsDragging = false;
		}

        private void drawEllipseSpeedButton_Click(object sender, EventArgs e)
        {
			dialogProcessor.AddRandomEllipse();

			statusBar.Items[0].Text = "Последно действие: Рисуване на елипса";

			viewPort.Invalidate();
        }

        private void drawCircleSpeedButton_Click(object sender, EventArgs e)
        {
				dialogProcessor.AddRandomCircle();

				statusBar.Items[0].Text = "Последно действие: Рисуване на кръг";

				viewPort.Invalidate();
        }

        private void drawLineSpeedButton_Click(object sender, EventArgs e)
        {
			dialogProcessor.AddRandomLine();

			statusBar.Items[0].Text = "Последно действие: Рисуване на линия";

			viewPort.Invalidate();
        }

        private void drawPentagonSpeedButton_Click(object sender, EventArgs e)
        {
			dialogProcessor.AddRandomPentagon();

			statusBar.Items[0].Text = "Последно действие: Рисуване на петоъгълник";

			viewPort.Invalidate();
        }

        private void ColorPalette_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                if (dialogProcessor.Selection.Count == 0) return;

				foreach(Shape item in dialogProcessor.Selection)
				{
					item.FillColor = colorDialog.Color;
				}
                statusBar.Items[0].Text = "Последно действие: Промяна на цвят";
                viewPort.Invalidate();

            }
        }

        private void StrokeWidthTrack_Scroll(object sender, EventArgs e)
        {
			
        }

        private void StrokeWidthTrack_ValueChanged(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

			foreach (Shape item in dialogProcessor.Selection)
			{
				item.StrokeWidth =
				StrokeWidthTrack.Value;
			}

            statusBar.Items[0].Text = "Последно действие: Промяна на дебелина на контур";
            viewPort.Invalidate();
        }

        private void OpacityTrackBar_Scroll(object sender, EventArgs e)
        {

        }

        private void OpacityTrackBar_ValueChanged(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

			foreach (Shape item in dialogProcessor.Selection)
			{
				item.Opacity =
					OpacityTrackBar.Value;

			}
            statusBar.Items[0].Text = "Последно действие: Промяна на плътността на цвета";
            viewPort.Invalidate();
        }

        private void OpacityLabel_Click(object sender, EventArgs e)
        {

        }

        private void RotateFigureSpeedButton_Click(object sender, EventArgs e)
        {
			dialogProcessor.RotateAngle(10);
            statusBar.Items[0].Text = "Последно действие: Завъртане на примитив";
            viewPort.Invalidate();
        }

        private void GroupPrimitiveSpeenButton_Click(object sender, EventArgs e)
        {
			dialogProcessor.GroupSelected();
            statusBar.Items[0].Text = "Последно действие: Групиране на примитиви";
            viewPort.Invalidate();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // Цветове от Изображение
        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {

			if (dialogProcessor.Selection.Count == 0) return;
			foreach (Shape item in dialogProcessor.Selection)
			{
				item.FillColor = Color.Red;
			}
            statusBar.Items[0].Text = "Последно действие: Промяна на цвета на червен";
            viewPort.Invalidate();
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;
            foreach (Shape item in dialogProcessor.Selection)
            {
                item.FillColor = Color.Green;
            }
            statusBar.Items[0].Text = "Последно действие: Промяна на цветан на зелен";
            viewPort.Invalidate();
        }

        private void blueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;
            foreach (Shape item in dialogProcessor.Selection)
            {
                item.FillColor = Color.Blue;
            }
            statusBar.Items[0].Text = "Последно действие: Промяна на цвета на син";
            viewPort.Invalidate();
        }

        // Дебелина на контура от Изображение
        private void TenPxToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

            foreach (Shape item in dialogProcessor.Selection)
            {
                item.StrokeWidth = 10;
            }
            statusBar.Items[0].Text = "Последно действие: Удебеляване на контура с 10px";
            viewPort.Invalidate();
        }

        private void FivePxToolStrip(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

            foreach (Shape item in dialogProcessor.Selection)
            {
                item.StrokeWidth = 5;
            }
            statusBar.Items[0].Text = "Последно действие: Удебеляване на контура с 5px";
            viewPort.Invalidate();
        }

        private void ThrityPxToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

            foreach (Shape item in dialogProcessor.Selection)
            {
                item.StrokeWidth = 30;
            }
            statusBar.Items[0].Text = "Последно действие: Удебеляване на контура с 30px";
            viewPort.Invalidate();
        }

        private void TwentytoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

            foreach (Shape item in dialogProcessor.Selection)
            {
                item.StrokeWidth = 20;
            }
            statusBar.Items[0].Text = "Последно действие: Удебеляване на контура с 20px";
            viewPort.Invalidate();
        }

        // Завъртане от Изображение
        private void fortyFiveDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dialogProcessor.RotateAngle(45);
            statusBar.Items[0].Text = "Последно действие: Завъртане на примитив с 45 градуса";
            viewPort.Invalidate();
        }

        private void ninetyToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            dialogProcessor.RotateAngle(90);
            statusBar.Items[0].Text = "Последно действие: Завъртане на примитив с 90 градуса";
            viewPort.Invalidate();
        }

        private void oneHundredEightyToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            dialogProcessor.RotateAngle(180);
            statusBar.Items[0].Text = "Последно действие: Завъртане на примитив с 180 градуса";
            viewPort.Invalidate();
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            contextMenuStrip1.Items.Clear();

            if (dialogProcessor.Selection.Count == 0)
            {
                contextMenuStrip1.Items.Add("Нов правоъгълник", null, DrawRectangleSpeedButtonClick);
            }
            else
            {
                contextMenuStrip1.Items.Add("Изтрий", null, (s, ev) =>
                {
                    DeleteFigureSpeedButton_Click(s, ev);
                });

                contextMenuStrip1.Items.Add("Копирай", null, (s, ev) =>
                {
                    dialogProcessor.CopySelected();
                    statusBar.Items[0].Text = "Последно действие: Копиране на примитив";
                    viewPort.Invalidate();
                });

                contextMenuStrip1.Items.Add("Завърти", null, RotateFigureSpeedButton_Click);

                if (dialogProcessor.Selection.Count >= 2)
                    contextMenuStrip1.Items.Add("Групирай", null, GroupPrimitiveSpeenButton_Click);

                if (dialogProcessor.Selection.Count == 1 && dialogProcessor.Selection[0] is GroupShape)
                    contextMenuStrip1.Items.Add("Разгрупирай", null, (s, ev) =>
                    {
                        dialogProcessor.UngroupSelected();
                        statusBar.Items[0].Text = "Последно действие: Разрупиране на примитиви";
                        viewPort.Invalidate();
                    });

                contextMenuStrip1.Items.Add("Преименувай", null, (s, ev) =>
                {
                    nameToolStripMenuItem_Click(s, ev);
                });
            }
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            //Draw rectangle
            if (e.Control && e.KeyCode == Keys.R)
            {
                DrawRectangleSpeedButtonClick(sender, e);
            }
            //Group
            else if (e.Control && !e.Shift && e.KeyCode == Keys.G)
            {
                GroupPrimitiveSpeenButton_Click(sender, e);
            }
            //Ungroup
            else if (e.Control && e.Shift && e.KeyCode == Keys.G)
            {
                UngroupPrimitiveSpeedButton_Click(sender, e);
            }
            //Delete 
            else if (e.KeyCode == Keys.Delete)
            {
                foreach (Shape item in dialogProcessor.Selection)
                {
                    dialogProcessor.ShapeList.Remove(item);
                }
                dialogProcessor.Selection.Clear();
            }
            //Select all
            else if (e.Control && e.KeyCode == Keys.A)
            {
                dialogProcessor.Selection.Clear();
                foreach (Shape item in dialogProcessor.ShapeList)
                {
                    dialogProcessor.Selection.Add(item);
                }
            }
            //Invert selection
            else if (e.Control && e.KeyCode == Keys.I)
            {
                foreach (Shape item in dialogProcessor.ShapeList)
                {
                    if (dialogProcessor.Selection.Contains(item))
                        dialogProcessor.Selection.Remove(item);
                    else
                        dialogProcessor.Selection.Add(item);
                }
            }
            //Copy
            else if (e.Control && e.KeyCode == Keys.C)
            {
                dialogProcessor.CopySelected();
                statusBar.Items[0].Text = "Последно действие: Копиране на примитив";
                viewPort.Invalidate();
            }
            //Save
            else if (e.Control && e.KeyCode == Keys.S)
            { 
                saveToolStripMenuItem_Click(sender, e);
            }
            //Load
            else if (e.Control && e.KeyCode == Keys.O)
            {
                loadToolStripMenuItem_Click(sender, e);
            }

             viewPort.Invalidate();
        }

        private void ScaleTrackBar_Scroll(object sender, EventArgs e)
        {

        }

        private void ScaleTrackBar_ValueChanged(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;

            foreach (Shape item in dialogProcessor.Selection)
            {
                item.Scale =
                    ScaleTrackBar.Value;
            }
            dialogProcessor.ScaleSelected();
            statusBar.Items[0].Text = "Последно действие: Мащабиране на примитив";
            viewPort.Invalidate();
        }

        private void UngroupPrimitiveSpeedButton_Click(object sender, EventArgs e)
        {
			dialogProcessor.UngroupSelected();
            statusBar.Items[0].Text = "Последно действие: Разрупиране на примитиви";
            viewPort.Invalidate();
        }

        private void DeleteFigureSpeedButton_Click(object sender, EventArgs e)
        {
            foreach (Shape item in dialogProcessor.Selection)
                dialogProcessor.ShapeList.Remove(item);
            dialogProcessor.Selection.Clear();
            statusBar.Items[0].Text = "Последно действие: Изтриване на примитив";
            viewPort.Invalidate();
        }

        private void nameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dialogProcessor.Selection.Count == 0) return;
            Shape item = dialogProcessor.Selection[0];
            item.Name = ShowInputDialog(item.Name);
            statusBar.Items[0].Text = "Последно действие: Именуване на примитив";
            viewPort.Invalidate();
        }

        private string ShowInputDialog(string defaultValue)
        {
            string result = defaultValue;

            Form form = new Form();
            form.Text = "Именуване";
            form.Width = 250;
            form.Height = 120;
            form.StartPosition = FormStartPosition.CenterParent;

            TextBox textBox = new TextBox();
            textBox.Text = defaultValue;
            textBox.Width = 200;
            textBox.Location = new Point(10, 10);

            Button ok = new Button();
            ok.Text = "OK";
            ok.Location = new Point(10, 45);
            ok.Click += (s, e) => { result = textBox.Text; form.Close(); };

            form.Controls.Add(textBox);
            form.Controls.Add(ok);
            form.ShowDialog();

            return result;
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Binary files (*.bin)|*.bin";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                dialogProcessor.LoadFromFile(openFileDialog.FileName);
                statusBar.Items[0].Text = "Последно действие: Зареждане на файл";
                viewPort.Invalidate();
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            saveFileDialog.Filter = "Binary files (*.bin)|*.bin";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            { 
                dialogProcessor.SaveToFile(saveFileDialog.FileName);
            }
        }

        private void CircleWithLinesSpeedButton_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomCircleWithLines();
            statusBar.Items[0].Text = "Последно действие: Рисуване на кръг с линии";
            viewPort.Invalidate();
        }

        private void ExamFigureSpeedButton_Click(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomFigure();
            statusBar.Items[0].Text = "Последно действие: Изпитна фигура";
            viewPort.Invalidate();
        }
    }
}
