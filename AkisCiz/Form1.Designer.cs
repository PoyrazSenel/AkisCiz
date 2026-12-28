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
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.header.SuspendLayout();
            this.bar.SuspendLayout();
            this.sidebar.SuspendLayout();
            this.zoomBox.SuspendLayout();
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1280,680);
            this.Font = new System.Drawing.Font("Segoe UI",10F);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F,96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.MinimumSize = new System.Drawing.Size(1010,680);
            this.Name = "Form1";
            this.Text = "AkışÇiz";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // header
            this.header.Name = "header";
            this.header.Location = new System.Drawing.Point(0,0);
            this.header.Size = new System.Drawing.Size(1280,60);
            this.header.BackColor = System.Drawing.Color.FromArgb(248,250,252);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;

            // logo
            this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
            this.logo.Name = "logo";
            this.logo.Location = new System.Drawing.Point(20,13);
            this.logo.Size = new System.Drawing.Size(34,34);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // brand
            this.brand.Name = "brand";
            this.brand.Location = new System.Drawing.Point(62,0);
            this.brand.Size = new System.Drawing.Size(99,58);
            this.brand.Text = "AkışÇiz";
            this.brand.AutoEllipsis = true;
            this.brand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.brand.ForeColor = System.Drawing.Color.FromArgb(25,39,61);
            this.brand.Font = new System.Drawing.Font("Segoe UI",15F,System.Drawing.FontStyle.Bold);

            // divider
            this.divider.Name = "divider";
            this.divider.Location = new System.Drawing.Point(164,18);
            this.divider.Size = new System.Drawing.Size(1,24);
            this.divider.BackColor = System.Drawing.Color.FromArgb(223,229,238);

            // projectTitle
            this.projectTitle.Name = "projectTitle";
            this.projectTitle.Location = new System.Drawing.Point(182,0);
            this.projectTitle.Size = new System.Drawing.Size(94,58);
            this.projectTitle.Text = "Adsız proje";
            this.projectTitle.AutoEllipsis = true;
            this.projectTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.projectTitle.ForeColor = System.Drawing.Color.FromArgb(25,39,61);
            this.projectTitle.Font = new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);

            // rename
            this.rename.Name = "rename";
            this.rename.Location = new System.Drawing.Point(275,13);
            this.rename.Size = new System.Drawing.Size(35,34);
            this.rename.Image = ((System.Drawing.Image)(resources.GetObject("rename.Image")));
            this.rename.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rename.FlatAppearance.BorderSize = 0;
            this.rename.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.rename.UseVisualStyleBackColor = false;
            this.rename.ForeColor = System.Drawing.Color.FromArgb(53,68,90);

            // notes
            this.notes.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("notes.BackgroundImage")));
            this.notes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.notes.BackColor = System.Drawing.Color.FromArgb(248,250,252);
            this.notes.Name = "notes";
            this.notes.Location = new System.Drawing.Point(1122,11);
            this.notes.Size = new System.Drawing.Size(138,38);
            this.notes.Text = "Görev notu";
            this.notes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.notes.Image = ((System.Drawing.Image)(resources.GetObject("notes.Image")));
            this.notes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.notes.FlatAppearance.BorderSize = 0;
            this.notes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.notes.UseVisualStyleBackColor = false;
            this.notes.ForeColor = System.Drawing.Color.FromArgb(34,80,171);
            this.notes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // headerLine
            this.headerLine.Name = "headerLine";
            this.headerLine.Location = new System.Drawing.Point(0,59);
            this.headerLine.Size = new System.Drawing.Size(1280,1);
            this.headerLine.BackColor = System.Drawing.Color.FromArgb(223,229,238);
            this.headerLine.Dock = System.Windows.Forms.DockStyle.Bottom;

            // bar
            this.bar.Name = "bar";
            this.bar.Location = new System.Drawing.Point(0,60);
            this.bar.Size = new System.Drawing.Size(1280,54);
            this.bar.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            this.bar.Dock = System.Windows.Forms.DockStyle.Top;

            // create
            this.create.Name = "create";
            this.create.Location = new System.Drawing.Point(9,8);
            this.create.Size = new System.Drawing.Size(80,38);
            this.create.Text = "Yeni";
            this.create.Image = ((System.Drawing.Image)(resources.GetObject("create.Image")));
            this.create.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.create.FlatAppearance.BorderSize = 0;
            this.create.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.create.UseVisualStyleBackColor = false;
            this.create.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.create.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // open
            this.open.Name = "open";
            this.open.Location = new System.Drawing.Point(90,8);
            this.open.Size = new System.Drawing.Size(69,38);
            this.open.Text = "Aç";
            this.open.Image = ((System.Drawing.Image)(resources.GetObject("open.Image")));
            this.open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.open.FlatAppearance.BorderSize = 0;
            this.open.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.open.UseVisualStyleBackColor = false;
            this.open.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.open.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // save
            this.save.Name = "save";
            this.save.Location = new System.Drawing.Point(161,8);
            this.save.Size = new System.Drawing.Size(99,38);
            this.save.Text = "Kaydet";
            this.save.Image = ((System.Drawing.Image)(resources.GetObject("save.Image")));
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save.FlatAppearance.BorderSize = 0;
            this.save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.save.UseVisualStyleBackColor = false;
            this.save.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.save.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // undo
            this.undo.Name = "undo";
            this.undo.Enabled = false;
            this.undo.Location = new System.Drawing.Point(287,8);
            this.undo.Size = new System.Drawing.Size(96,38);
            this.undo.Text = "Geri al";
            this.undo.Image = ((System.Drawing.Image)(resources.GetObject("undo.Image")));
            this.undo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.undo.FlatAppearance.BorderSize = 0;
            this.undo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.undo.UseVisualStyleBackColor = false;
            this.undo.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.undo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // redo
            this.redo.Name = "redo";
            this.redo.Enabled = false;
            this.redo.Location = new System.Drawing.Point(384,8);
            this.redo.Size = new System.Drawing.Size(95,38);
            this.redo.Text = "İleri al";
            this.redo.Image = ((System.Drawing.Image)(resources.GetObject("redo.Image")));
            this.redo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.redo.FlatAppearance.BorderSize = 0;
            this.redo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.redo.UseVisualStyleBackColor = false;
            this.redo.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.redo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // edit
            this.edit.Name = "edit";
            this.edit.Location = new System.Drawing.Point(504,8);
            this.edit.Size = new System.Drawing.Size(111,38);
            this.edit.Text = "Düzenle";
            this.edit.Image = ((System.Drawing.Image)(resources.GetObject("edit.Image")));
            this.edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.edit.FlatAppearance.BorderSize = 0;
            this.edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.edit.UseVisualStyleBackColor = false;
            this.edit.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.edit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // remove
            this.remove.Name = "remove";
            this.remove.Location = new System.Drawing.Point(616,8);
            this.remove.Size = new System.Drawing.Size(66,38);
            this.remove.Text = "Sil";
            this.remove.Image = ((System.Drawing.Image)(resources.GetObject("remove.Image")));
            this.remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.remove.FlatAppearance.BorderSize = 0;
            this.remove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.remove.UseVisualStyleBackColor = false;
            this.remove.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.remove.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // line1
            this.line1.Name = "line1";
            this.line1.Location = new System.Drawing.Point(273,15);
            this.line1.Size = new System.Drawing.Size(1,24);
            this.line1.BackColor = System.Drawing.Color.FromArgb(223,229,238);

            // line2
            this.line2.Name = "line2";
            this.line2.Location = new System.Drawing.Point(489,15);
            this.line2.Size = new System.Drawing.Size(1,24);
            this.line2.BackColor = System.Drawing.Color.FromArgb(223,229,238);

            // export
            this.export.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("export.BackgroundImage")));
            this.export.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.export.BackColor = System.Drawing.Color.White;
            this.export.Name = "export";
            this.export.Location = new System.Drawing.Point(1016,8);
            this.export.Size = new System.Drawing.Size(124,38);
            this.export.Text = "Dışa aktar";
            this.export.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.export.Image = ((System.Drawing.Image)(resources.GetObject("export.Image")));
            this.export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.export.FlatAppearance.BorderSize = 0;
            this.export.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.export.UseVisualStyleBackColor = false;
            this.export.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.export.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // run
            this.run.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("run.BackgroundImage")));
            this.run.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.run.Name = "run";
            this.run.Location = new System.Drawing.Point(1150,8);
            this.run.Size = new System.Drawing.Size(110,38);
            this.run.Text = "Çalıştır";
            this.run.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.run.Image = ((System.Drawing.Image)(resources.GetObject("run.Image")));
            this.run.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.run.FlatAppearance.BorderSize = 0;
            this.run.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.run.UseVisualStyleBackColor = false;
            this.run.ForeColor = System.Drawing.Color.White;
            this.run.BackColor = System.Drawing.Color.White;
            this.run.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;

            // bottomLine
            this.bottomLine.Name = "bottomLine";
            this.bottomLine.Location = new System.Drawing.Point(0,53);
            this.bottomLine.Size = new System.Drawing.Size(1280,1);
            this.bottomLine.BackColor = System.Drawing.Color.FromArgb(223,229,238);
            this.bottomLine.Dock = System.Windows.Forms.DockStyle.Bottom;

            // sidebar
            this.sidebar.Name = "sidebar";
            this.sidebar.Location = new System.Drawing.Point(0,114);
            this.sidebar.Size = new System.Drawing.Size(212,566);
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(248,250,252);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;

            // sideBorder
            this.sideBorder.Name = "sideBorder";
            this.sideBorder.Location = new System.Drawing.Point(211,0);
            this.sideBorder.Size = new System.Drawing.Size(1,566);
            this.sideBorder.BackColor = System.Drawing.Color.FromArgb(223,229,238);
            this.sideBorder.Dock = System.Windows.Forms.DockStyle.Right;

            // toolsTitle
            this.toolsTitle.Name = "toolsTitle";
            this.toolsTitle.Location = new System.Drawing.Point(22,14);
            this.toolsTitle.Size = new System.Drawing.Size(175,28);
            this.toolsTitle.Text = "ARAÇLAR";
            this.toolsTitle.AutoEllipsis = true;
            this.toolsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolsTitle.ForeColor = System.Drawing.Color.FromArgb(98,113,137);
            this.toolsTitle.Font = new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold);

            // shapesTitle
            this.shapesTitle.Name = "shapesTitle";
            this.shapesTitle.Location = new System.Drawing.Point(22,184);
            this.shapesTitle.Size = new System.Drawing.Size(175,28);
            this.shapesTitle.Text = "ŞEKİLLER";
            this.shapesTitle.AutoEllipsis = true;
            this.shapesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.shapesTitle.ForeColor = System.Drawing.Color.FromArgb(98,113,137);
            this.shapesTitle.Font = new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold);

            // sideLine
            this.sideLine.Name = "sideLine";
            this.sideLine.Location = new System.Drawing.Point(22,171);
            this.sideLine.Size = new System.Drawing.Size(168,1);
            this.sideLine.BackColor = System.Drawing.Color.FromArgb(223,229,238);

            // pan
            this.pan.Name = "pan";
            this.pan.Location = new System.Drawing.Point(13,103);
            this.pan.Size = new System.Drawing.Size(186,50);
            this.pan.Text = "El aracı";
            this.pan.Image = ((System.Drawing.Image)(resources.GetObject("pan.Image")));
            this.pan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pan.FlatAppearance.BorderSize = 0;
            this.pan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.pan.UseVisualStyleBackColor = false;
            this.pan.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.pan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.pan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pan.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // pointer
            this.pointer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pointer.BackgroundImage")));
            this.pointer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pointer.Name = "pointer";
            this.pointer.Location = new System.Drawing.Point(13,49);
            this.pointer.Size = new System.Drawing.Size(186,50);
            this.pointer.Text = "Seç ve taşı";
            this.pointer.Image = ((System.Drawing.Image)(resources.GetObject("pointer.Image")));
            this.pointer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pointer.FlatAppearance.BorderSize = 0;
            this.pointer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.pointer.UseVisualStyleBackColor = false;
            this.pointer.ForeColor = System.Drawing.Color.FromArgb(36,95,244);
            this.pointer.BackColor = System.Drawing.Color.FromArgb(248,250,252);
            this.pointer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.pointer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pointer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pointer.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // tool0
            this.tool0.Name = "tool0";
            this.tool0.Location = new System.Drawing.Point(13,218);
            this.tool0.Size = new System.Drawing.Size(186,50);
            this.tool0.Text = "Başlangıç";
            this.tool0.Image = ((System.Drawing.Image)(resources.GetObject("tool0.Image")));
            this.tool0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool0.FlatAppearance.BorderSize = 0;
            this.tool0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.tool0.UseVisualStyleBackColor = false;
            this.tool0.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.tool0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool0.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool0.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // tool1
            this.tool1.Name = "tool1";
            this.tool1.Location = new System.Drawing.Point(13,271);
            this.tool1.Size = new System.Drawing.Size(186,50);
            this.tool1.Text = "Bitiş";
            this.tool1.Image = ((System.Drawing.Image)(resources.GetObject("tool1.Image")));
            this.tool1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool1.FlatAppearance.BorderSize = 0;
            this.tool1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.tool1.UseVisualStyleBackColor = false;
            this.tool1.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.tool1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool1.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // tool2
            this.tool2.Name = "tool2";
            this.tool2.Location = new System.Drawing.Point(13,324);
            this.tool2.Size = new System.Drawing.Size(186,50);
            this.tool2.Text = "İşlem";
            this.tool2.Image = ((System.Drawing.Image)(resources.GetObject("tool2.Image")));
            this.tool2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool2.FlatAppearance.BorderSize = 0;
            this.tool2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.tool2.UseVisualStyleBackColor = false;
            this.tool2.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.tool2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool2.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // tool3
            this.tool3.Name = "tool3";
            this.tool3.Location = new System.Drawing.Point(13,377);
            this.tool3.Size = new System.Drawing.Size(186,50);
            this.tool3.Text = "Karar";
            this.tool3.Image = ((System.Drawing.Image)(resources.GetObject("tool3.Image")));
            this.tool3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool3.FlatAppearance.BorderSize = 0;
            this.tool3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.tool3.UseVisualStyleBackColor = false;
            this.tool3.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.tool3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool3.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // tool4
            this.tool4.Name = "tool4";
            this.tool4.Location = new System.Drawing.Point(13,430);
            this.tool4.Size = new System.Drawing.Size(186,50);
            this.tool4.Text = "Girdi / Çıktı";
            this.tool4.Image = ((System.Drawing.Image)(resources.GetObject("tool4.Image")));
            this.tool4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool4.FlatAppearance.BorderSize = 0;
            this.tool4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.tool4.UseVisualStyleBackColor = false;
            this.tool4.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.tool4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool4.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // tool5
            this.tool5.Name = "tool5";
            this.tool5.Location = new System.Drawing.Point(13,483);
            this.tool5.Size = new System.Drawing.Size(186,50);
            this.tool5.Text = "Bağlantı";
            this.tool5.Image = ((System.Drawing.Image)(resources.GetObject("tool5.Image")));
            this.tool5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tool5.FlatAppearance.BorderSize = 0;
            this.tool5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.tool5.UseVisualStyleBackColor = false;
            this.tool5.ForeColor = System.Drawing.Color.FromArgb(53,68,90);
            this.tool5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.tool5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tool5.Padding = new System.Windows.Forms.Padding(11,0,0,0);

            // canvas
            this.canvas.Name = "canvas";
            this.canvas.Location = new System.Drawing.Point(212,114);
            this.canvas.Size = new System.Drawing.Size(1068,566);
            this.canvas.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            this.canvas.Dock = System.Windows.Forms.DockStyle.Fill;

            // zoomBox
            this.zoomBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.zoomBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("zoomBox.BackgroundImage")));
            this.zoomBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.zoomBox.Name = "zoomBox";
            this.zoomBox.Location = new System.Drawing.Point(1076,614);
            this.zoomBox.Size = new System.Drawing.Size(180,44);
            this.zoomBox.BackColor = System.Drawing.Color.FromArgb(255,255,255);
            this.zoomBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            // minus
            this.minus.Name = "minus";
            this.minus.Location = new System.Drawing.Point(5,5);
            this.minus.Size = new System.Drawing.Size(34,34);
            this.minus.Image = ((System.Drawing.Image)(resources.GetObject("minus.Image")));
            this.minus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minus.FlatAppearance.BorderSize = 0;
            this.minus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.minus.UseVisualStyleBackColor = false;
            this.minus.ForeColor = System.Drawing.Color.FromArgb(53,68,90);

            // percent
            this.percent.Name = "percent";
            this.percent.Location = new System.Drawing.Point(39,5);
            this.percent.Size = new System.Drawing.Size(52,34);
            this.percent.Text = "%100";
            this.percent.AutoEllipsis = true;
            this.percent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.percent.ForeColor = System.Drawing.Color.FromArgb(25,39,61);
            this.percent.Font = new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Regular);

            // plus
            this.plus.Name = "plus";
            this.plus.Location = new System.Drawing.Point(91,5);
            this.plus.Size = new System.Drawing.Size(34,34);
            this.plus.Image = ((System.Drawing.Image)(resources.GetObject("plus.Image")));
            this.plus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.plus.FlatAppearance.BorderSize = 0;
            this.plus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.plus.UseVisualStyleBackColor = false;
            this.plus.ForeColor = System.Drawing.Color.FromArgb(53,68,90);

            // zoomLine
            this.zoomLine.Name = "zoomLine";
            this.zoomLine.Location = new System.Drawing.Point(130,10);
            this.zoomLine.Size = new System.Drawing.Size(1,24);
            this.zoomLine.BackColor = System.Drawing.Color.FromArgb(223,229,238);

            // fit
            this.fit.Name = "fit";
            this.fit.Location = new System.Drawing.Point(138,5);
            this.fit.Size = new System.Drawing.Size(36,34);
            this.fit.Image = ((System.Drawing.Image)(resources.GetObject("fit.Image")));
            this.fit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fit.FlatAppearance.BorderSize = 0;
            this.fit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214,224,239);
            this.fit.UseVisualStyleBackColor = false;
            this.fit.ForeColor = System.Drawing.Color.FromArgb(53,68,90);

            this.header.Controls.Add(this.logo);
            this.header.Controls.Add(this.brand);
            this.header.Controls.Add(this.divider);
            this.header.Controls.Add(this.projectTitle);
            this.header.Controls.Add(this.rename);
            this.header.Controls.Add(this.notes);
            this.header.Controls.Add(this.headerLine);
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
            this.zoomBox.Controls.Add(this.minus);
            this.zoomBox.Controls.Add(this.percent);
            this.zoomBox.Controls.Add(this.plus);
            this.zoomBox.Controls.Add(this.zoomLine);
            this.zoomBox.Controls.Add(this.fit);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.Controls.Add(this.zoomBox);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.bar);
            this.Controls.Add(this.header);
            this.header.ResumeLayout(false);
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
