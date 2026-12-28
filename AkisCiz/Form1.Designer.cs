namespace AkisCiz
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.header = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.brand = new System.Windows.Forms.Label();
            this.divider = new System.Windows.Forms.Panel();
            this.projectTitle = new System.Windows.Forms.Label();
            this.rename = new System.Windows.Forms.Button();
            this.notes = new System.Windows.Forms.Button();
            this.headerLine = new System.Windows.Forms.Panel();
            this.bar = new System.Windows.Forms.Panel();
            this.create = new System.Windows.Forms.Button();
            this.open = new System.Windows.Forms.Button();
            this.save = new System.Windows.Forms.Button();
            this.undo = new System.Windows.Forms.Button();
            this.redo = new System.Windows.Forms.Button();
            this.edit = new System.Windows.Forms.Button();
            this.remove = new System.Windows.Forms.Button();
            this.line1 = new System.Windows.Forms.Panel();
            this.line2 = new System.Windows.Forms.Panel();
            this.export = new System.Windows.Forms.Button();
            this.run = new System.Windows.Forms.Button();
            this.bottomLine = new System.Windows.Forms.Panel();
            this.sidebar = new System.Windows.Forms.Panel();
            this.sideBorder = new System.Windows.Forms.Panel();
            this.toolsTitle = new System.Windows.Forms.Label();
            this.shapesTitle = new System.Windows.Forms.Label();
            this.sideLine = new System.Windows.Forms.Panel();
            this.pan = new System.Windows.Forms.Button();
            this.pointer = new System.Windows.Forms.Button();
            this.tool0 = new System.Windows.Forms.Button();
            this.tool1 = new System.Windows.Forms.Button();
            this.tool2 = new System.Windows.Forms.Button();
            this.tool3 = new System.Windows.Forms.Button();
            this.tool4 = new System.Windows.Forms.Button();
            this.tool5 = new System.Windows.Forms.Button();
            this.canvas = new System.Windows.Forms.Panel();
            this.zoomBox = new System.Windows.Forms.Panel();
            this.minus = new System.Windows.Forms.Button();
            this.percent = new System.Windows.Forms.Label();
            this.plus = new System.Windows.Forms.Button();
            this.zoomLine = new System.Windows.Forms.Panel();
            this.fit = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.bar.SuspendLayout();
            this.sidebar.SuspendLayout();
            this.zoomBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.header.Controls.Add(this.logo);
            this.header.Controls.Add(this.brand);
            this.header.Controls.Add(this.divider);
            this.header.Controls.Add(this.projectTitle);
            this.header.Controls.Add(this.rename);
            this.header.Controls.Add(this.notes);
            this.header.Controls.Add(this.headerLine);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1280, 60);
            this.header.TabIndex = 4;
            // 
            // logo
            // 
            this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
            this.logo.Location = new System.Drawing.Point(20, 13);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(34, 34);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 0;
            this.logo.TabStop = false;
            // 
            // brand
            // 
            this.brand.AutoEllipsis = true;
            this.brand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.brand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.brand.Location = new System.Drawing.Point(62, 0);
            this.brand.Name = "brand";
            this.brand.Size = new System.Drawing.Size(99, 58);
            this.brand.TabIndex = 1;
            this.brand.Text = "AkışÇiz";
            this.brand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // divider
            // 
            this.divider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.divider.Location = new System.Drawing.Point(164, 18);
            this.divider.Name = "divider";
            this.divider.Size = new System.Drawing.Size(1, 24);
            this.divider.TabIndex = 2;
            // 
            // projectTitle
            // 
            this.projectTitle.AutoEllipsis = true;
            this.projectTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.projectTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.projectTitle.Location = new System.Drawing.Point(182, 0);
            this.projectTitle.Name = "projectTitle";
            this.projectTitle.Size = new System.Drawing.Size(94, 58);
            this.projectTitle.TabIndex = 3;
            this.projectTitle.Text = "Adsız proje";
            this.projectTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rename
            // 
            this.rename.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.rename.FlatAppearance.BorderSize = 0;
            this.rename.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rename.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.rename.Image = ((System.Drawing.Image)(resources.GetObject("rename.Image")));
            this.rename.Location = new System.Drawing.Point(275, 13);
            this.rename.Name = "rename";
            this.rename.Size = new System.Drawing.Size(35, 34);
            this.rename.TabIndex = 4;
            this.rename.UseVisualStyleBackColor = false;
            // 
            // notes
            // 
            this.notes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.notes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.notes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("notes.BackgroundImage")));
            this.notes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.notes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.notes.FlatAppearance.BorderSize = 0;
            this.notes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.notes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(80)))), ((int)(((byte)(171)))));
            this.notes.Image = ((System.Drawing.Image)(resources.GetObject("notes.Image")));
            this.notes.Location = new System.Drawing.Point(1122, 11);
            this.notes.Name = "notes";
            this.notes.Size = new System.Drawing.Size(138, 38);
            this.notes.TabIndex = 5;
            this.notes.Text = "Görev notu";
            this.notes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.notes.UseVisualStyleBackColor = false;
            // 
            // headerLine
            // 
            this.headerLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.headerLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.headerLine.Location = new System.Drawing.Point(0, 59);
            this.headerLine.Name = "headerLine";
            this.headerLine.Size = new System.Drawing.Size(1280, 1);
            this.headerLine.TabIndex = 6;
            // 
            // bar
            // 
            this.bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.bar.Controls.Add(this.create);
            this.bar.Controls.Add(this.open);
            this.bar.Controls.Add(this.save);
            this.bar.Controls.Add(this.undo);
            this.bar.Controls.Add(this.redo);
            this.bar.Controls.Add(this.edit);
            this.bar.Controls.Add(this.remove);
            this.bar.Controls.Add(this.line1);
            this.bar.Controls.Add(this.line2);
            this.bar.Controls.Add(this.export);
            this.bar.Controls.Add(this.run);
            this.bar.Controls.Add(this.bottomLine);
            this.bar.Dock = System.Windows.Forms.DockStyle.Top;
            this.bar.Location = new System.Drawing.Point(0, 60);
            this.bar.Name = "bar";
            this.bar.Size = new System.Drawing.Size(1280, 54);
            this.bar.TabIndex = 3;
            // 
            // create
            // 
            this.create.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.create.FlatAppearance.BorderSize = 0;
            this.create.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.create.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.create.Image = ((System.Drawing.Image)(resources.GetObject("create.Image")));
            this.create.Location = new System.Drawing.Point(9, 8);
            this.create.Name = "create";
            this.create.Size = new System.Drawing.Size(80, 38);
            this.create.TabIndex = 0;
            this.create.Text = "Yeni";
            this.create.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.create.UseVisualStyleBackColor = false;
            // 
            // open
            // 
            this.open.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.open.FlatAppearance.BorderSize = 0;
            this.open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.open.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.open.Image = ((System.Drawing.Image)(resources.GetObject("open.Image")));
            this.open.Location = new System.Drawing.Point(90, 8);
            this.open.Name = "open";
            this.open.Size = new System.Drawing.Size(69, 38);
            this.open.TabIndex = 1;
            this.open.Text = "Aç";
            this.open.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.open.UseVisualStyleBackColor = false;
            // 
            // save
            // 
            this.save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.save.FlatAppearance.BorderSize = 0;
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.save.Image = ((System.Drawing.Image)(resources.GetObject("save.Image")));
            this.save.Location = new System.Drawing.Point(161, 8);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(99, 38);
            this.save.TabIndex = 2;
            this.save.Text = "Kaydet";
            this.save.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.save.UseVisualStyleBackColor = false;
            // 
            // undo
            // 
            this.undo.Enabled = false;
            this.undo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.undo.FlatAppearance.BorderSize = 0;
            this.undo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.undo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.undo.Image = ((System.Drawing.Image)(resources.GetObject("undo.Image")));
            this.undo.Location = new System.Drawing.Point(287, 8);
            this.undo.Name = "undo";
            this.undo.Size = new System.Drawing.Size(96, 38);
            this.undo.TabIndex = 3;
            this.undo.Text = "Geri al";
            this.undo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.undo.UseVisualStyleBackColor = false;
            // 
            // redo
            // 
            this.redo.Enabled = false;
            this.redo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.redo.FlatAppearance.BorderSize = 0;
            this.redo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.redo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.redo.Image = ((System.Drawing.Image)(resources.GetObject("redo.Image")));
            this.redo.Location = new System.Drawing.Point(384, 8);
            this.redo.Name = "redo";
            this.redo.Size = new System.Drawing.Size(95, 38);
            this.redo.TabIndex = 4;
            this.redo.Text = "İleri al";
            this.redo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.redo.UseVisualStyleBackColor = false;
            // 
            // edit
            // 
            this.edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.edit.FlatAppearance.BorderSize = 0;
            this.edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.edit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.edit.Image = ((System.Drawing.Image)(resources.GetObject("edit.Image")));
            this.edit.Location = new System.Drawing.Point(504, 8);
            this.edit.Name = "edit";
            this.edit.Size = new System.Drawing.Size(111, 38);
            this.edit.TabIndex = 5;
            this.edit.Text = "Düzenle";
            this.edit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.edit.UseVisualStyleBackColor = false;
            // 
            // remove
            // 
            this.remove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.remove.FlatAppearance.BorderSize = 0;
            this.remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.remove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.remove.Image = ((System.Drawing.Image)(resources.GetObject("remove.Image")));
            this.remove.Location = new System.Drawing.Point(616, 8);
            this.remove.Name = "remove";
            this.remove.Size = new System.Drawing.Size(66, 38);
            this.remove.TabIndex = 6;
            this.remove.Text = "Sil";
            this.remove.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.remove.UseVisualStyleBackColor = false;
            // 
            // line1
            // 
            this.line1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.line1.Location = new System.Drawing.Point(273, 15);
            this.line1.Name = "line1";
            this.line1.Size = new System.Drawing.Size(1, 24);
            this.line1.TabIndex = 7;
            // 
            // line2
            // 
            this.line2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.line2.Location = new System.Drawing.Point(489, 15);
            this.line2.Name = "line2";
            this.line2.Size = new System.Drawing.Size(1, 24);
            this.line2.TabIndex = 8;
            // 
            // export
            // 
            this.export.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.export.BackColor = System.Drawing.Color.White;
            this.export.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("export.BackgroundImage")));
            this.export.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.export.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.export.FlatAppearance.BorderSize = 0;
            this.export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.export.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.export.Image = ((System.Drawing.Image)(resources.GetObject("export.Image")));
            this.export.Location = new System.Drawing.Point(1016, 8);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(124, 38);
            this.export.TabIndex = 9;
            this.export.Text = "Dışa aktar";
            this.export.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.export.UseVisualStyleBackColor = false;
            // 
            // run
            // 
            this.run.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.run.BackColor = System.Drawing.Color.White;
            this.run.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("run.BackgroundImage")));
            this.run.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.run.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.run.FlatAppearance.BorderSize = 0;
            this.run.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.run.ForeColor = System.Drawing.Color.White;
            this.run.Image = ((System.Drawing.Image)(resources.GetObject("run.Image")));
            this.run.Location = new System.Drawing.Point(1150, 8);
            this.run.Name = "run";
            this.run.Size = new System.Drawing.Size(110, 38);
            this.run.TabIndex = 10;
            this.run.Text = "Çalıştır";
            this.run.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.run.UseVisualStyleBackColor = false;
            // 
            // bottomLine
            // 
            this.bottomLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.bottomLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomLine.Location = new System.Drawing.Point(0, 53);
            this.bottomLine.Name = "bottomLine";
            this.bottomLine.Size = new System.Drawing.Size(1280, 1);
            this.bottomLine.TabIndex = 11;
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.sidebar.Controls.Add(this.sideBorder);
            this.sidebar.Controls.Add(this.toolsTitle);
            this.sidebar.Controls.Add(this.shapesTitle);
            this.sidebar.Controls.Add(this.sideLine);
            this.sidebar.Controls.Add(this.pan);
            this.sidebar.Controls.Add(this.pointer);
            this.sidebar.Controls.Add(this.tool0);
            this.sidebar.Controls.Add(this.tool1);
            this.sidebar.Controls.Add(this.tool2);
            this.sidebar.Controls.Add(this.tool3);
            this.sidebar.Controls.Add(this.tool4);
            this.sidebar.Controls.Add(this.tool5);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 114);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(212, 566);
            this.sidebar.TabIndex = 2;
            // 
            // sideBorder
            // 
            this.sideBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.sideBorder.Dock = System.Windows.Forms.DockStyle.Right;
            this.sideBorder.Location = new System.Drawing.Point(211, 0);
            this.sideBorder.Name = "sideBorder";
            this.sideBorder.Size = new System.Drawing.Size(1, 566);
            this.sideBorder.TabIndex = 0;
            // 
            // toolsTitle
            // 
            this.toolsTitle.AutoEllipsis = true;
            this.toolsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(113)))), ((int)(((byte)(137)))));
            this.toolsTitle.Location = new System.Drawing.Point(22, 14);
            this.toolsTitle.Name = "toolsTitle";
            this.toolsTitle.Size = new System.Drawing.Size(175, 28);
            this.toolsTitle.TabIndex = 1;
            this.toolsTitle.Text = "ARAÇLAR";
            this.toolsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // shapesTitle
            // 
            this.shapesTitle.AutoEllipsis = true;
            this.shapesTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.shapesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(113)))), ((int)(((byte)(137)))));
            this.shapesTitle.Location = new System.Drawing.Point(22, 184);
            this.shapesTitle.Name = "shapesTitle";
            this.shapesTitle.Size = new System.Drawing.Size(175, 28);
            this.shapesTitle.TabIndex = 2;
            this.shapesTitle.Text = "ŞEKİLLER";
            this.shapesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sideLine
            // 
            this.sideLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.sideLine.Location = new System.Drawing.Point(22, 171);
            this.sideLine.Name = "sideLine";
            this.sideLine.Size = new System.Drawing.Size(168, 1);
            this.sideLine.TabIndex = 3;
            // 
            // pan
            // 
            this.pan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.pan.FlatAppearance.BorderSize = 0;
            this.pan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.pan.Image = ((System.Drawing.Image)(resources.GetObject("pan.Image")));
            this.pan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pan.Location = new System.Drawing.Point(13, 103);
            this.pan.Name = "pan";
            this.pan.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.pan.Size = new System.Drawing.Size(186, 50);
            this.pan.TabIndex = 4;
            this.pan.Text = "El aracı";
            this.pan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.pan.UseVisualStyleBackColor = false;
            // 
            // pointer
            // 
            this.pointer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pointer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pointer.BackgroundImage")));
            this.pointer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pointer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.pointer.FlatAppearance.BorderSize = 0;
            this.pointer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pointer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(95)))), ((int)(((byte)(244)))));
            this.pointer.Image = ((System.Drawing.Image)(resources.GetObject("pointer.Image")));
            this.pointer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pointer.Location = new System.Drawing.Point(13, 49);
            this.pointer.Name = "pointer";
            this.pointer.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.pointer.Size = new System.Drawing.Size(186, 50);
            this.pointer.TabIndex = 5;
            this.pointer.Text = "Seç ve taşı";
            this.pointer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pointer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.pointer.UseVisualStyleBackColor = false;
            // 
            // tool0
            // 
            this.tool0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.tool0.FlatAppearance.BorderSize = 0;
            this.tool0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.tool0.Image = ((System.Drawing.Image)(resources.GetObject("tool0.Image")));
            this.tool0.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool0.Location = new System.Drawing.Point(13, 218);
            this.tool0.Name = "tool0";
            this.tool0.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.tool0.Size = new System.Drawing.Size(186, 50);
            this.tool0.TabIndex = 6;
            this.tool0.Text = "Başlangıç";
            this.tool0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool0.UseVisualStyleBackColor = false;
            // 
            // tool1
            // 
            this.tool1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.tool1.FlatAppearance.BorderSize = 0;
            this.tool1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.tool1.Image = ((System.Drawing.Image)(resources.GetObject("tool1.Image")));
            this.tool1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool1.Location = new System.Drawing.Point(13, 271);
            this.tool1.Name = "tool1";
            this.tool1.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.tool1.Size = new System.Drawing.Size(186, 50);
            this.tool1.TabIndex = 7;
            this.tool1.Text = "Bitiş";
            this.tool1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool1.UseVisualStyleBackColor = false;
            // 
            // tool2
            // 
            this.tool2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.tool2.FlatAppearance.BorderSize = 0;
            this.tool2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.tool2.Image = ((System.Drawing.Image)(resources.GetObject("tool2.Image")));
            this.tool2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool2.Location = new System.Drawing.Point(13, 324);
            this.tool2.Name = "tool2";
            this.tool2.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.tool2.Size = new System.Drawing.Size(186, 50);
            this.tool2.TabIndex = 8;
            this.tool2.Text = "İşlem";
            this.tool2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool2.UseVisualStyleBackColor = false;
            // 
            // tool3
            // 
            this.tool3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.tool3.FlatAppearance.BorderSize = 0;
            this.tool3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.tool3.Image = ((System.Drawing.Image)(resources.GetObject("tool3.Image")));
            this.tool3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool3.Location = new System.Drawing.Point(13, 377);
            this.tool3.Name = "tool3";
            this.tool3.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.tool3.Size = new System.Drawing.Size(186, 50);
            this.tool3.TabIndex = 9;
            this.tool3.Text = "Karar";
            this.tool3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool3.UseVisualStyleBackColor = false;
            // 
            // tool4
            // 
            this.tool4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.tool4.FlatAppearance.BorderSize = 0;
            this.tool4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.tool4.Image = ((System.Drawing.Image)(resources.GetObject("tool4.Image")));
            this.tool4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool4.Location = new System.Drawing.Point(13, 430);
            this.tool4.Name = "tool4";
            this.tool4.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.tool4.Size = new System.Drawing.Size(186, 50);
            this.tool4.TabIndex = 10;
            this.tool4.Text = "Girdi / Çıktı";
            this.tool4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool4.UseVisualStyleBackColor = false;
            // 
            // tool5
            // 
            this.tool5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.tool5.FlatAppearance.BorderSize = 0;
            this.tool5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.tool5.Image = ((System.Drawing.Image)(resources.GetObject("tool5.Image")));
            this.tool5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool5.Location = new System.Drawing.Point(13, 483);
            this.tool5.Name = "tool5";
            this.tool5.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.tool5.Size = new System.Drawing.Size(186, 50);
            this.tool5.TabIndex = 11;
            this.tool5.Text = "Bağlantı";
            this.tool5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool5.UseVisualStyleBackColor = false;
            // 
            // canvas
            // 
            this.canvas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvas.Location = new System.Drawing.Point(212, 114);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(1068, 566);
            this.canvas.TabIndex = 1;
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.canvas_Paint);
            // 
            // zoomBox
            // 
            this.zoomBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.zoomBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.zoomBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("zoomBox.BackgroundImage")));
            this.zoomBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.zoomBox.Controls.Add(this.minus);
            this.zoomBox.Controls.Add(this.percent);
            this.zoomBox.Controls.Add(this.plus);
            this.zoomBox.Controls.Add(this.zoomLine);
            this.zoomBox.Controls.Add(this.fit);
            this.zoomBox.Location = new System.Drawing.Point(1076, 614);
            this.zoomBox.Name = "zoomBox";
            this.zoomBox.Size = new System.Drawing.Size(180, 44);
            this.zoomBox.TabIndex = 0;
            // 
            // minus
            // 
            this.minus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.minus.FlatAppearance.BorderSize = 0;
            this.minus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.minus.Image = ((System.Drawing.Image)(resources.GetObject("minus.Image")));
            this.minus.Location = new System.Drawing.Point(5, 5);
            this.minus.Name = "minus";
            this.minus.Size = new System.Drawing.Size(34, 34);
            this.minus.TabIndex = 0;
            this.minus.UseVisualStyleBackColor = false;
            // 
            // percent
            // 
            this.percent.AutoEllipsis = true;
            this.percent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.percent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(61)))));
            this.percent.Location = new System.Drawing.Point(39, 5);
            this.percent.Name = "percent";
            this.percent.Size = new System.Drawing.Size(52, 34);
            this.percent.TabIndex = 1;
            this.percent.Text = "%100";
            this.percent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // plus
            // 
            this.plus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.plus.FlatAppearance.BorderSize = 0;
            this.plus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.plus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.plus.Image = ((System.Drawing.Image)(resources.GetObject("plus.Image")));
            this.plus.Location = new System.Drawing.Point(91, 5);
            this.plus.Name = "plus";
            this.plus.Size = new System.Drawing.Size(34, 34);
            this.plus.TabIndex = 2;
            this.plus.UseVisualStyleBackColor = false;
            // 
            // zoomLine
            // 
            this.zoomLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(229)))), ((int)(((byte)(238)))));
            this.zoomLine.Location = new System.Drawing.Point(130, 10);
            this.zoomLine.Name = "zoomLine";
            this.zoomLine.Size = new System.Drawing.Size(1, 24);
            this.zoomLine.TabIndex = 3;
            // 
            // fit
            // 
            this.fit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.fit.FlatAppearance.BorderSize = 0;
            this.fit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(68)))), ((int)(((byte)(90)))));
            this.fit.Image = ((System.Drawing.Image)(resources.GetObject("fit.Image")));
            this.fit.Location = new System.Drawing.Point(138, 5);
            this.fit.Name = "fit";
            this.fit.Size = new System.Drawing.Size(36, 34);
            this.fit.TabIndex = 4;
            this.fit.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1280, 680);
            this.Controls.Add(this.zoomBox);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.bar);
            this.Controls.Add(this.header);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1010, 680);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AkışÇiz";
            this.header.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.bar.ResumeLayout(false);
            this.sidebar.ResumeLayout(false);
            this.zoomBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.Label brand;
        private System.Windows.Forms.Panel divider;
        private System.Windows.Forms.Label projectTitle;
        private System.Windows.Forms.Button rename;
        private System.Windows.Forms.Button notes;
        private System.Windows.Forms.Panel headerLine;
        private System.Windows.Forms.Panel bar;
        private System.Windows.Forms.Button create;
        private System.Windows.Forms.Button open;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.Button undo;
        private System.Windows.Forms.Button redo;
        private System.Windows.Forms.Button edit;
        private System.Windows.Forms.Button remove;
        private System.Windows.Forms.Panel line1;
        private System.Windows.Forms.Panel line2;
        private System.Windows.Forms.Button export;
        private System.Windows.Forms.Button run;
        private System.Windows.Forms.Panel bottomLine;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel sideBorder;
        private System.Windows.Forms.Label toolsTitle;
        private System.Windows.Forms.Label shapesTitle;
        private System.Windows.Forms.Panel sideLine;
        private System.Windows.Forms.Button pan;
        private System.Windows.Forms.Button pointer;
        private System.Windows.Forms.Button tool0;
        private System.Windows.Forms.Button tool1;
        private System.Windows.Forms.Button tool2;
        private System.Windows.Forms.Button tool3;
        private System.Windows.Forms.Button tool4;
        private System.Windows.Forms.Button tool5;
        private System.Windows.Forms.Panel canvas;
        private System.Windows.Forms.Panel zoomBox;
        private System.Windows.Forms.Button minus;
        private System.Windows.Forms.Label percent;
        private System.Windows.Forms.Button plus;
        private System.Windows.Forms.Panel zoomLine;
        private System.Windows.Forms.Button fit;

    }
}
