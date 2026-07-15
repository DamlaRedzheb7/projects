using System.Runtime.CompilerServices;

namespace Draw
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.greenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.strokeWidthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FivePxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.TenPxToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.FiveTenPxtoolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ThreetyPxToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.завъртанеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fortyFiveDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ninetyToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.oneHundredEightyToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.currentStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.speedMenu = new System.Windows.Forms.ToolStrip();
            this.drawRectangleSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.pickUpSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawEllipseSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawCircleSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.CircleWithLinesSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawLineSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawPentagonSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.RotateFigureSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.ColorPalette = new System.Windows.Forms.ToolStripButton();
            this.GroupPrimitiveSpeenButton = new System.Windows.Forms.ToolStripButton();
            this.UngroupPrimitiveSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.DeleteFigureSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.ToolPanel = new System.Windows.Forms.Panel();
            this.Scale = new System.Windows.Forms.Label();
            this.ScaleTrackBar = new System.Windows.Forms.TrackBar();
            this.OpacityLabel = new System.Windows.Forms.Label();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.StrokeWidthLabel = new System.Windows.Forms.Label();
            this.OpacityTrackBar = new System.Windows.Forms.TrackBar();
            this.StrokeWidthTrack = new System.Windows.Forms.TrackBar();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewPort = new Draw.DoubleBufferedPanel();
            this.ExamFigureSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.mainMenu.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.speedMenu.SuspendLayout();
            this.ToolPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ScaleTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OpacityTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.StrokeWidthTrack)).BeginInit();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.imageToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.mainMenu.Size = new System.Drawing.Size(932, 28);
            this.mainMenu.TabIndex = 1;
            this.mainMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.loadToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            this.fileToolStripMenuItem.Text = "Файл";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.exitToolStripMenuItem.Text = "Изход";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItemClick);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.saveToolStripMenuItem.Text = "Запис";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // loadToolStripMenuItem
            // 
            this.loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            this.loadToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.loadToolStripMenuItem.Text = "Отвори";
            this.loadToolStripMenuItem.Click += new System.EventHandler(this.loadToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nameToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(111, 24);
            this.editToolStripMenuItem.Text = "Редактиране";
            // 
            // nameToolStripMenuItem
            // 
            this.nameToolStripMenuItem.Name = "nameToolStripMenuItem";
            this.nameToolStripMenuItem.Size = new System.Drawing.Size(171, 26);
            this.nameToolStripMenuItem.Text = "Именуване";
            this.nameToolStripMenuItem.Click += new System.EventHandler(this.nameToolStripMenuItem_Click);
            // 
            // imageToolStripMenuItem
            // 
            this.imageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorToolStripMenuItem,
            this.strokeWidthToolStripMenuItem,
            this.завъртанеToolStripMenuItem});
            this.imageToolStripMenuItem.Name = "imageToolStripMenuItem";
            this.imageToolStripMenuItem.Size = new System.Drawing.Size(121, 24);
            this.imageToolStripMenuItem.Text = "Изображение";
            // 
            // colorToolStripMenuItem
            // 
            this.colorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.redToolStripMenuItem,
            this.greenToolStripMenuItem,
            this.blueToolStripMenuItem});
            this.colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            this.colorToolStripMenuItem.Size = new System.Drawing.Size(233, 26);
            this.colorToolStripMenuItem.Text = "Цвят";
            this.colorToolStripMenuItem.Click += new System.EventHandler(this.colorToolStripMenuItem_Click);
            // 
            // redToolStripMenuItem
            // 
            this.redToolStripMenuItem.Name = "redToolStripMenuItem";
            this.redToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.redToolStripMenuItem.Text = "Червен";
            this.redToolStripMenuItem.Click += new System.EventHandler(this.redToolStripMenuItem_Click);
            // 
            // greenToolStripMenuItem
            // 
            this.greenToolStripMenuItem.Name = "greenToolStripMenuItem";
            this.greenToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.greenToolStripMenuItem.Text = "Зелен";
            this.greenToolStripMenuItem.Click += new System.EventHandler(this.greenToolStripMenuItem_Click);
            // 
            // blueToolStripMenuItem
            // 
            this.blueToolStripMenuItem.Name = "blueToolStripMenuItem";
            this.blueToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.blueToolStripMenuItem.Text = "Син";
            this.blueToolStripMenuItem.Click += new System.EventHandler(this.blueToolStripMenuItem_Click);
            // 
            // strokeWidthToolStripMenuItem
            // 
            this.strokeWidthToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FivePxToolStripMenuItem,
            this.TenPxToolStripMenuItem1,
            this.FiveTenPxtoolStripMenuItem2,
            this.ThreetyPxToolStripMenuItem2});
            this.strokeWidthToolStripMenuItem.Name = "strokeWidthToolStripMenuItem";
            this.strokeWidthToolStripMenuItem.Size = new System.Drawing.Size(233, 26);
            this.strokeWidthToolStripMenuItem.Text = "Дебелина на контур";
            // 
            // FivePxToolStripMenuItem
            // 
            this.FivePxToolStripMenuItem.Name = "FivePxToolStripMenuItem";
            this.FivePxToolStripMenuItem.Size = new System.Drawing.Size(124, 26);
            this.FivePxToolStripMenuItem.Text = "5px";
            this.FivePxToolStripMenuItem.Click += new System.EventHandler(this.FivePxToolStrip);
            // 
            // TenPxToolStripMenuItem1
            // 
            this.TenPxToolStripMenuItem1.Name = "TenPxToolStripMenuItem1";
            this.TenPxToolStripMenuItem1.Size = new System.Drawing.Size(124, 26);
            this.TenPxToolStripMenuItem1.Text = "10px";
            this.TenPxToolStripMenuItem1.Click += new System.EventHandler(this.TenPxToolStripMenuItem1_Click);
            // 
            // FiveTenPxtoolStripMenuItem2
            // 
            this.FiveTenPxtoolStripMenuItem2.Name = "FiveTenPxtoolStripMenuItem2";
            this.FiveTenPxtoolStripMenuItem2.Size = new System.Drawing.Size(124, 26);
            this.FiveTenPxtoolStripMenuItem2.Text = "20px";
            this.FiveTenPxtoolStripMenuItem2.Click += new System.EventHandler(this.TwentytoolStripMenuItem2_Click);
            // 
            // ThreetyPxToolStripMenuItem2
            // 
            this.ThreetyPxToolStripMenuItem2.Name = "ThreetyPxToolStripMenuItem2";
            this.ThreetyPxToolStripMenuItem2.Size = new System.Drawing.Size(124, 26);
            this.ThreetyPxToolStripMenuItem2.Text = "30px";
            this.ThreetyPxToolStripMenuItem2.Click += new System.EventHandler(this.ThrityPxToolStripMenuItem2_Click);
            // 
            // завъртанеToolStripMenuItem
            // 
            this.завъртанеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fortyFiveDToolStripMenuItem,
            this.ninetyToolStripMenuItem2,
            this.oneHundredEightyToolStripMenuItem3});
            this.завъртанеToolStripMenuItem.Name = "завъртанеToolStripMenuItem";
            this.завъртанеToolStripMenuItem.Size = new System.Drawing.Size(233, 26);
            this.завъртанеToolStripMenuItem.Text = "Завъртане";
            // 
            // fortyFiveDToolStripMenuItem
            // 
            this.fortyFiveDToolStripMenuItem.Name = "fortyFiveDToolStripMenuItem";
            this.fortyFiveDToolStripMenuItem.Size = new System.Drawing.Size(119, 26);
            this.fortyFiveDToolStripMenuItem.Text = "45\'";
            this.fortyFiveDToolStripMenuItem.Click += new System.EventHandler(this.fortyFiveDToolStripMenuItem_Click);
            // 
            // ninetyToolStripMenuItem2
            // 
            this.ninetyToolStripMenuItem2.Name = "ninetyToolStripMenuItem2";
            this.ninetyToolStripMenuItem2.Size = new System.Drawing.Size(119, 26);
            this.ninetyToolStripMenuItem2.Text = "90\'";
            this.ninetyToolStripMenuItem2.Click += new System.EventHandler(this.ninetyToolStripMenuItem2_Click);
            // 
            // oneHundredEightyToolStripMenuItem3
            // 
            this.oneHundredEightyToolStripMenuItem3.Name = "oneHundredEightyToolStripMenuItem3";
            this.oneHundredEightyToolStripMenuItem3.Size = new System.Drawing.Size(119, 26);
            this.oneHundredEightyToolStripMenuItem3.Text = "180\'";
            this.oneHundredEightyToolStripMenuItem3.Click += new System.EventHandler(this.oneHundredEightyToolStripMenuItem3_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
            this.helpToolStripMenuItem.Text = "Помощ";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(142, 26);
            this.aboutToolStripMenuItem.Text = "About...";
            // 
            // statusBar
            // 
            this.statusBar.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentStatusLabel});
            this.statusBar.Location = new System.Drawing.Point(0, 531);
            this.statusBar.Name = "statusBar";
            this.statusBar.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusBar.Size = new System.Drawing.Size(932, 22);
            this.statusBar.TabIndex = 2;
            this.statusBar.Text = "statusStrip1";
            // 
            // currentStatusLabel
            // 
            this.currentStatusLabel.Name = "currentStatusLabel";
            this.currentStatusLabel.Size = new System.Drawing.Size(0, 16);
            // 
            // speedMenu
            // 
            this.speedMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.speedMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.drawRectangleSpeedButton,
            this.pickUpSpeedButton,
            this.drawEllipseSpeedButton,
            this.drawCircleSpeedButton,
            this.CircleWithLinesSpeedButton,
            this.drawLineSpeedButton,
            this.drawPentagonSpeedButton,
            this.RotateFigureSpeedButton,
            this.ColorPalette,
            this.GroupPrimitiveSpeenButton,
            this.UngroupPrimitiveSpeedButton,
            this.DeleteFigureSpeedButton,
            this.ExamFigureSpeedButton});
            this.speedMenu.Location = new System.Drawing.Point(0, 28);
            this.speedMenu.Name = "speedMenu";
            this.speedMenu.Size = new System.Drawing.Size(932, 27);
            this.speedMenu.TabIndex = 3;
            this.speedMenu.Text = "toolStrip1";
            // 
            // drawRectangleSpeedButton
            // 
            this.drawRectangleSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawRectangleSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawRectangleSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawRectangleSpeedButton.Name = "drawRectangleSpeedButton";
            this.drawRectangleSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.drawRectangleSpeedButton.Text = "Рисуване на правоъгълник";
            this.drawRectangleSpeedButton.Click += new System.EventHandler(this.DrawRectangleSpeedButtonClick);
            // 
            // pickUpSpeedButton
            // 
            this.pickUpSpeedButton.CheckOnClick = true;
            this.pickUpSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pickUpSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("pickUpSpeedButton.Image")));
            this.pickUpSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pickUpSpeedButton.Name = "pickUpSpeedButton";
            this.pickUpSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.pickUpSpeedButton.Text = "Селектиране";
            // 
            // drawEllipseSpeedButton
            // 
            this.drawEllipseSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawEllipseSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawEllipseSpeedButton.Image")));
            this.drawEllipseSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawEllipseSpeedButton.Name = "drawEllipseSpeedButton";
            this.drawEllipseSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.drawEllipseSpeedButton.Text = "Рисуване на елипса";
            this.drawEllipseSpeedButton.Click += new System.EventHandler(this.drawEllipseSpeedButton_Click);
            // 
            // drawCircleSpeedButton
            // 
            this.drawCircleSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawCircleSpeedButton.Image = global::Draw.Properties.Resources.circle;
            this.drawCircleSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawCircleSpeedButton.Name = "drawCircleSpeedButton";
            this.drawCircleSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.drawCircleSpeedButton.Text = "Рисуване на кръг";
            this.drawCircleSpeedButton.Click += new System.EventHandler(this.drawCircleSpeedButton_Click);
            // 
            // CircleWithLinesSpeedButton
            // 
            this.CircleWithLinesSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.CircleWithLinesSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("CircleWithLinesSpeedButton.Image")));
            this.CircleWithLinesSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CircleWithLinesSpeedButton.Name = "CircleWithLinesSpeedButton";
            this.CircleWithLinesSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.CircleWithLinesSpeedButton.Text = "Кръг с линии";
            this.CircleWithLinesSpeedButton.Click += new System.EventHandler(this.CircleWithLinesSpeedButton_Click);
            // 
            // drawLineSpeedButton
            // 
            this.drawLineSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawLineSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawLineSpeedButton.Image")));
            this.drawLineSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawLineSpeedButton.Name = "drawLineSpeedButton";
            this.drawLineSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.drawLineSpeedButton.Text = "Рисуване на линия";
            this.drawLineSpeedButton.Click += new System.EventHandler(this.drawLineSpeedButton_Click);
            // 
            // drawPentagonSpeedButton
            // 
            this.drawPentagonSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawPentagonSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawPentagonSpeedButton.Image")));
            this.drawPentagonSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawPentagonSpeedButton.Name = "drawPentagonSpeedButton";
            this.drawPentagonSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.drawPentagonSpeedButton.Text = "Рисуване на пентагон";
            this.drawPentagonSpeedButton.Click += new System.EventHandler(this.drawPentagonSpeedButton_Click);
            // 
            // RotateFigureSpeedButton
            // 
            this.RotateFigureSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.RotateFigureSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("RotateFigureSpeedButton.Image")));
            this.RotateFigureSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.RotateFigureSpeedButton.Name = "RotateFigureSpeedButton";
            this.RotateFigureSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.RotateFigureSpeedButton.Text = "Завъртане";
            this.RotateFigureSpeedButton.Click += new System.EventHandler(this.RotateFigureSpeedButton_Click);
            // 
            // ColorPalette
            // 
            this.ColorPalette.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ColorPalette.Image = ((System.Drawing.Image)(resources.GetObject("ColorPalette.Image")));
            this.ColorPalette.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ColorPalette.Name = "ColorPalette";
            this.ColorPalette.Size = new System.Drawing.Size(29, 24);
            this.ColorPalette.Text = "Оцветяване";
            this.ColorPalette.Click += new System.EventHandler(this.ColorPalette_Click);
            // 
            // GroupPrimitiveSpeenButton
            // 
            this.GroupPrimitiveSpeenButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.GroupPrimitiveSpeenButton.Image = ((System.Drawing.Image)(resources.GetObject("GroupPrimitiveSpeenButton.Image")));
            this.GroupPrimitiveSpeenButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.GroupPrimitiveSpeenButton.Name = "GroupPrimitiveSpeenButton";
            this.GroupPrimitiveSpeenButton.Size = new System.Drawing.Size(29, 24);
            this.GroupPrimitiveSpeenButton.Text = "Групиране";
            this.GroupPrimitiveSpeenButton.Click += new System.EventHandler(this.GroupPrimitiveSpeenButton_Click);
            // 
            // UngroupPrimitiveSpeedButton
            // 
            this.UngroupPrimitiveSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.UngroupPrimitiveSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("UngroupPrimitiveSpeedButton.Image")));
            this.UngroupPrimitiveSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.UngroupPrimitiveSpeedButton.Name = "UngroupPrimitiveSpeedButton";
            this.UngroupPrimitiveSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.UngroupPrimitiveSpeedButton.Text = "Разгрупиране";
            this.UngroupPrimitiveSpeedButton.Click += new System.EventHandler(this.UngroupPrimitiveSpeedButton_Click);
            // 
            // DeleteFigureSpeedButton
            // 
            this.DeleteFigureSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.DeleteFigureSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("DeleteFigureSpeedButton.Image")));
            this.DeleteFigureSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DeleteFigureSpeedButton.Name = "DeleteFigureSpeedButton";
            this.DeleteFigureSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.DeleteFigureSpeedButton.Text = "Изтриване";
            this.DeleteFigureSpeedButton.Click += new System.EventHandler(this.DeleteFigureSpeedButton_Click);
            // 
            // ToolPanel
            // 
            this.ToolPanel.Controls.Add(this.Scale);
            this.ToolPanel.Controls.Add(this.ScaleTrackBar);
            this.ToolPanel.Controls.Add(this.OpacityLabel);
            this.ToolPanel.Controls.Add(this.treeView1);
            this.ToolPanel.Controls.Add(this.StrokeWidthLabel);
            this.ToolPanel.Controls.Add(this.OpacityTrackBar);
            this.ToolPanel.Controls.Add(this.StrokeWidthTrack);
            this.ToolPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.ToolPanel.Location = new System.Drawing.Point(676, 55);
            this.ToolPanel.Margin = new System.Windows.Forms.Padding(4);
            this.ToolPanel.Name = "ToolPanel";
            this.ToolPanel.Size = new System.Drawing.Size(256, 476);
            this.ToolPanel.TabIndex = 4;
            // 
            // Scale
            // 
            this.Scale.AutoSize = true;
            this.Scale.Location = new System.Drawing.Point(111, 171);
            this.Scale.Name = "Scale";
            this.Scale.Size = new System.Drawing.Size(51, 16);
            this.Scale.TabIndex = 7;
            this.Scale.Text = "Мащаб";
            // 
            // ScaleTrackBar
            // 
            this.ScaleTrackBar.Location = new System.Drawing.Point(64, 190);
            this.ScaleTrackBar.Minimum = 1;
            this.ScaleTrackBar.Name = "ScaleTrackBar";
            this.ScaleTrackBar.Size = new System.Drawing.Size(139, 56);
            this.ScaleTrackBar.TabIndex = 6;
            this.ScaleTrackBar.Value = 1;
            this.ScaleTrackBar.Scroll += new System.EventHandler(this.ScaleTrackBar_Scroll);
            this.ScaleTrackBar.ValueChanged += new System.EventHandler(this.ScaleTrackBar_ValueChanged);
            // 
            // OpacityLabel
            // 
            this.OpacityLabel.AutoSize = true;
            this.OpacityLabel.Location = new System.Drawing.Point(100, 91);
            this.OpacityLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.OpacityLabel.Name = "OpacityLabel";
            this.OpacityLabel.Size = new System.Drawing.Size(71, 16);
            this.OpacityLabel.TabIndex = 3;
            this.OpacityLabel.Text = "Плътност";
            this.OpacityLabel.Click += new System.EventHandler(this.OpacityLabel_Click);
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(18, 267);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(226, 206);
            this.treeView1.TabIndex = 6;
            // 
            // StrokeWidthLabel
            // 
            this.StrokeWidthLabel.AutoSize = true;
            this.StrokeWidthLabel.Location = new System.Drawing.Point(70, 11);
            this.StrokeWidthLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.StrokeWidthLabel.Name = "StrokeWidthLabel";
            this.StrokeWidthLabel.Size = new System.Drawing.Size(133, 16);
            this.StrokeWidthLabel.TabIndex = 2;
            this.StrokeWidthLabel.Text = "Дебелина на конур";
            // 
            // OpacityTrackBar
            // 
            this.OpacityTrackBar.Location = new System.Drawing.Point(64, 111);
            this.OpacityTrackBar.Margin = new System.Windows.Forms.Padding(4);
            this.OpacityTrackBar.Maximum = 255;
            this.OpacityTrackBar.Name = "OpacityTrackBar";
            this.OpacityTrackBar.Size = new System.Drawing.Size(139, 56);
            this.OpacityTrackBar.TabIndex = 1;
            this.OpacityTrackBar.Value = 1;
            this.OpacityTrackBar.Scroll += new System.EventHandler(this.OpacityTrackBar_Scroll);
            this.OpacityTrackBar.ValueChanged += new System.EventHandler(this.OpacityTrackBar_ValueChanged);
            // 
            // StrokeWidthTrack
            // 
            this.StrokeWidthTrack.Location = new System.Drawing.Point(64, 31);
            this.StrokeWidthTrack.Margin = new System.Windows.Forms.Padding(4);
            this.StrokeWidthTrack.Name = "StrokeWidthTrack";
            this.StrokeWidthTrack.Size = new System.Drawing.Size(139, 56);
            this.StrokeWidthTrack.TabIndex = 0;
            this.StrokeWidthTrack.Scroll += new System.EventHandler(this.StrokeWidthTrack_Scroll);
            this.StrokeWidthTrack.ValueChanged += new System.EventHandler(this.StrokeWidthTrack_ValueChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // viewPort
            // 
            this.viewPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewPort.Location = new System.Drawing.Point(0, 55);
            this.viewPort.Margin = new System.Windows.Forms.Padding(5);
            this.viewPort.Name = "viewPort";
            this.viewPort.Size = new System.Drawing.Size(932, 476);
            this.viewPort.TabIndex = 5;
            this.viewPort.Paint += new System.Windows.Forms.PaintEventHandler(this.ViewPortPaint);
            this.viewPort.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseDown);
            this.viewPort.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseMove);
            this.viewPort.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseUp);
            // 
            // ExamFigureSpeedButton
            // 
            this.ExamFigureSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ExamFigureSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("ExamFigureSpeedButton.Image")));
            this.ExamFigureSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ExamFigureSpeedButton.Name = "ExamFigureSpeedButton";
            this.ExamFigureSpeedButton.Size = new System.Drawing.Size(29, 24);
            this.ExamFigureSpeedButton.Text = "Изпитна фигура";
            this.ExamFigureSpeedButton.Click += new System.EventHandler(this.ExamFigureSpeedButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.ToolPanel);
            this.Controls.Add(this.viewPort);
            this.Controls.Add(this.speedMenu);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.mainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MainMenuStrip = this.mainMenu;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Draw";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyUp);
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.speedMenu.ResumeLayout(false);
            this.speedMenu.PerformLayout();
            this.ToolPanel.ResumeLayout(false);
            this.ToolPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ScaleTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OpacityTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.StrokeWidthTrack)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
		
		private System.Windows.Forms.ToolStripStatusLabel currentStatusLabel;
		private Draw.DoubleBufferedPanel viewPort;
		private System.Windows.Forms.ToolStripButton pickUpSpeedButton;
		private System.Windows.Forms.ToolStripButton drawRectangleSpeedButton;
		private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem imageToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
		private System.Windows.Forms.ToolStrip speedMenu;
		private System.Windows.Forms.StatusStrip statusBar;
		private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStripButton drawEllipseSpeedButton;
        private System.Windows.Forms.ToolStripButton drawCircleSpeedButton;
        private System.Windows.Forms.ToolStripButton drawLineSpeedButton;
        private System.Windows.Forms.ToolStripButton drawPentagonSpeedButton;
        private System.Windows.Forms.ToolStripButton ColorPalette;
        private System.Windows.Forms.Panel ToolPanel;
        private System.Windows.Forms.TrackBar OpacityTrackBar;
        private System.Windows.Forms.TrackBar StrokeWidthTrack;
        private System.Windows.Forms.Label OpacityLabel;
        private System.Windows.Forms.Label StrokeWidthLabel;
        private System.Windows.Forms.ToolStripButton RotateFigureSpeedButton;
        private System.Windows.Forms.ToolStripButton GroupPrimitiveSpeenButton;
        private System.Windows.Forms.ToolStripMenuItem colorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem greenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem strokeWidthToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem FivePxToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem TenPxToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem FiveTenPxtoolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem ThreetyPxToolStripMenuItem2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.TrackBar ScaleTrackBar;
        private System.Windows.Forms.Label Scale;
        private System.Windows.Forms.ToolStripButton UngroupPrimitiveSpeedButton;
        private System.Windows.Forms.ToolStripButton DeleteFigureSpeedButton;
        private System.Windows.Forms.ToolStripMenuItem nameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem завъртанеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fortyFiveDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ninetyToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem oneHundredEightyToolStripMenuItem3;
        private System.Windows.Forms.ToolStripButton CircleWithLinesSpeedButton;
        private System.Windows.Forms.ToolStripButton ExamFigureSpeedButton;
    }
}
