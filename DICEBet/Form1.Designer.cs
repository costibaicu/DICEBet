namespace DICEBet
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.meniuFisier = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuSalveaza = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuIncarcare = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.meniuIesire = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuActiuni = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuNouMeci = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuNouPariu = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuVizualizare = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuVizualizareMeciuri = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuVizualizarePariuri = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuAjutor = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuDespre = new System.Windows.Forms.ToolStripMenuItem();
            this.meniuClasament = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMeciuri = new System.Windows.Forms.TabPage();
            this.groupMeciFormular = new System.Windows.Forms.GroupBox();
            this.lblEchipaAcasa = new System.Windows.Forms.Label();
            this.txtEchipaAcasa = new System.Windows.Forms.TextBox();
            this.lblEchipaOaspete = new System.Windows.Forms.Label();
            this.txtEchipaOaspete = new System.Windows.Forms.TextBox();
            this.lblSport = new System.Windows.Forms.Label();
            this.comboSport = new System.Windows.Forms.ComboBox();
            this.lblDataMeci = new System.Windows.Forms.Label();
            this.txtDataMeci = new System.Windows.Forms.TextBox();
            this.lblDataFormat = new System.Windows.Forms.Label();
            this.lblCotaAcasa = new System.Windows.Forms.Label();
            this.txtCotaAcasa = new System.Windows.Forms.TextBox();
            this.lblCotaEgal = new System.Windows.Forms.Label();
            this.txtCotaEgal = new System.Windows.Forms.TextBox();
            this.lblCotaOaspete = new System.Windows.Forms.Label();
            this.txtCotaOaspete = new System.Windows.Forms.TextBox();
            this.btnAdaugaMeci = new System.Windows.Forms.Button();
            this.lblHintMeci = new System.Windows.Forms.Label();
            this.listViewMeciuri = new System.Windows.Forms.ListView();
            this.colMeciId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciAcasa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciOaspete = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciSport = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciData = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciCotaA = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciCotaE = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciCotaO = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMeciStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuMeciuri = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextToggleActiv = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.contextStergereMeci = new System.Windows.Forms.ToolStripMenuItem();
            this.listBoxFavorite = new System.Windows.Forms.ListBox();
            this.lblFavorite = new System.Windows.Forms.Label();
            this.tabPariuri = new System.Windows.Forms.TabPage();
            this.groupPariuFormular = new System.Windows.Forms.GroupBox();
            this.btnVerificaBilet = new System.Windows.Forms.Button();
            this.btnPrinteazaBilet = new System.Windows.Forms.Button();
            this.lblNumeParior = new System.Windows.Forms.Label();
            this.txtNumeParior = new System.Windows.Forms.TextBox();
            this.lblMeciPariu = new System.Windows.Forms.Label();
            this.comboMeciPariu = new System.Windows.Forms.ComboBox();
            this.lblTipPariu = new System.Windows.Forms.Label();
            this.comboTipPariu = new System.Windows.Forms.ComboBox();
            this.lblSumaPariata = new System.Windows.Forms.Label();
            this.txtSumaPariata = new System.Windows.Forms.TextBox();
            this.lblCastigPotential = new System.Windows.Forms.Label();
            this.btnPlaseazaPariu = new System.Windows.Forms.Button();
            this.lblAvertisment = new System.Windows.Forms.Label();
            this.listViewPariuri = new System.Windows.Forms.ListView();
            this.colPariuId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuNume = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuMeci = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuTip = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuSuma = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuCota = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuCastig = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPariuStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuPariuri = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMarcheazaCastigat = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMarcheazaPierdut = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.contextStergerePariu = new System.Windows.Forms.ToolStripMenuItem();
            this.tabUtilizatori = new System.Windows.Forms.TabPage();
            this.groupUtilizatorFormular = new System.Windows.Forms.GroupBox();
            this.lblNumeUtil = new System.Windows.Forms.Label();
            this.txtNumeUtil = new System.Windows.Forms.TextBox();
            this.lblEmailUtil = new System.Windows.Forms.Label();
            this.txtEmailUtil = new System.Windows.Forms.TextBox();
            this.lblSoldUtil = new System.Windows.Forms.Label();
            this.txtSoldUtil = new System.Windows.Forms.TextBox();
            this.btnAdaugaUtil = new System.Windows.Forms.Button();
            this.listViewUtilizatori = new System.Windows.Forms.ListView();
            this.colUtilId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilNume = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilEmail = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilSold = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilPariuri = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilCastigat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilPierdut = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUtilData = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuUtil = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextStergereUtil = new System.Windows.Forms.ToolStripMenuItem();
            this.tabStatistici = new System.Windows.Forms.TabPage();
            this.panelGrafic = new System.Windows.Forms.Panel();
            this.btnActualizeazaGrafic = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabMeciuri.SuspendLayout();
            this.groupMeciFormular.SuspendLayout();
            this.contextMenuMeciuri.SuspendLayout();
            this.tabPariuri.SuspendLayout();
            this.groupPariuFormular.SuspendLayout();
            this.contextMenuPariuri.SuspendLayout();
            this.tabUtilizatori.SuspendLayout();
            this.groupUtilizatorFormular.SuspendLayout();
            this.contextMenuUtil.SuspendLayout();
            this.tabStatistici.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meniuFisier,
            this.meniuActiuni,
            this.meniuVizualizare,
            this.meniuAjutor,
            this.meniuClasament});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1013, 28);
            this.menuStrip1.TabIndex = 0;
            // 
            // meniuFisier
            // 
            this.meniuFisier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.meniuFisier.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meniuSalveaza,
            this.meniuIncarcare,
            this.toolStripSeparator1,
            this.meniuIesire});
            this.meniuFisier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meniuFisier.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.meniuFisier.Name = "meniuFisier";
            this.meniuFisier.Size = new System.Drawing.Size(60, 24);
            this.meniuFisier.Text = "&Fisier";
            // 
            // meniuSalveaza
            // 
            this.meniuSalveaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuSalveaza.Name = "meniuSalveaza";
            this.meniuSalveaza.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.meniuSalveaza.Size = new System.Drawing.Size(258, 26);
            this.meniuSalveaza.Text = "&Salveaza";
            this.meniuSalveaza.Click += new System.EventHandler(this.meniuSalveaza_Click);
            // 
            // meniuIncarcare
            // 
            this.meniuIncarcare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuIncarcare.Name = "meniuIncarcare";
            this.meniuIncarcare.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.meniuIncarcare.Size = new System.Drawing.Size(258, 26);
            this.meniuIncarcare.Text = "&Restaurare date";
            this.meniuIncarcare.Click += new System.EventHandler(this.meniuIncarcare_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(255, 6);
            // 
            // meniuIesire
            // 
            this.meniuIesire.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuIesire.Name = "meniuIesire";
            this.meniuIesire.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.meniuIesire.Size = new System.Drawing.Size(258, 26);
            this.meniuIesire.Text = "Ie&sire";
            this.meniuIesire.Click += new System.EventHandler(this.meniuIesire_Click);
            // 
            // meniuActiuni
            // 
            this.meniuActiuni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.meniuActiuni.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meniuNouMeci,
            this.meniuNouPariu});
            this.meniuActiuni.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meniuActiuni.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.meniuActiuni.Name = "meniuActiuni";
            this.meniuActiuni.Size = new System.Drawing.Size(73, 24);
            this.meniuActiuni.Text = "&Actiuni";
            // 
            // meniuNouMeci
            // 
            this.meniuNouMeci.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuNouMeci.Name = "meniuNouMeci";
            this.meniuNouMeci.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
            this.meniuNouMeci.Size = new System.Drawing.Size(215, 26);
            this.meniuNouMeci.Text = "&Meci nou";
            this.meniuNouMeci.Click += new System.EventHandler(this.meniuNouMeci_Click);
            // 
            // meniuNouPariu
            // 
            this.meniuNouPariu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuNouPariu.Name = "meniuNouPariu";
            this.meniuNouPariu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.meniuNouPariu.Size = new System.Drawing.Size(215, 26);
            this.meniuNouPariu.Text = "&Pariu nou";
            this.meniuNouPariu.Click += new System.EventHandler(this.meniuNouPariu_Click);
            // 
            // meniuVizualizare
            // 
            this.meniuVizualizare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.meniuVizualizare.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meniuVizualizareMeciuri,
            this.meniuVizualizarePariuri});
            this.meniuVizualizare.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meniuVizualizare.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.meniuVizualizare.Name = "meniuVizualizare";
            this.meniuVizualizare.Size = new System.Drawing.Size(98, 24);
            this.meniuVizualizare.Text = "&Vizualizare";
            // 
            // meniuVizualizareMeciuri
            // 
            this.meniuVizualizareMeciuri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuVizualizareMeciuri.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.meniuVizualizareMeciuri.Name = "meniuVizualizareMeciuri";
            this.meniuVizualizareMeciuri.Size = new System.Drawing.Size(181, 26);
            this.meniuVizualizareMeciuri.Text = "Lista &Meciuri";
            this.meniuVizualizareMeciuri.Click += new System.EventHandler(this.meniuVizualizareMeciuri_Click);
            // 
            // meniuVizualizarePariuri
            // 
            this.meniuVizualizarePariuri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuVizualizarePariuri.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.meniuVizualizarePariuri.Name = "meniuVizualizarePariuri";
            this.meniuVizualizarePariuri.Size = new System.Drawing.Size(181, 26);
            this.meniuVizualizarePariuri.Text = "Lista &Pariuri";
            this.meniuVizualizarePariuri.Click += new System.EventHandler(this.meniuVizualizarePariuri_Click);
            // 
            // meniuAjutor
            // 
            this.meniuAjutor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.meniuAjutor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meniuDespre});
            this.meniuAjutor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meniuAjutor.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.meniuAjutor.Name = "meniuAjutor";
            this.meniuAjutor.Size = new System.Drawing.Size(68, 24);
            this.meniuAjutor.Text = "A&jutor";
            // 
            // meniuDespre
            // 
            this.meniuDespre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.meniuDespre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meniuDespre.Name = "meniuDespre";
            this.meniuDespre.Size = new System.Drawing.Size(202, 26);
            this.meniuDespre.Text = "&Despre DICEBet";
            this.meniuDespre.Click += new System.EventHandler(this.meniuDespre_Click);
            // 
            // meniuClasament
            // 
            this.meniuClasament.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.meniuClasament.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.meniuClasament.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.meniuClasament.Name = "meniuClasament";
            this.meniuClasament.Size = new System.Drawing.Size(96, 24);
            this.meniuClasament.Text = "Clasament";
            this.meniuClasament.Click += new System.EventHandler(this.meniuClasament_Click);
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabMeciuri);
            this.tabControl.Controls.Add(this.tabPariuri);
            this.tabControl.Controls.Add(this.tabUtilizatori);
            this.tabControl.Controls.Add(this.tabStatistici);
            this.tabControl.Location = new System.Drawing.Point(5, 27);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1003, 612);
            this.tabControl.TabIndex = 1;
            // 
            // tabMeciuri
            // 
            this.tabMeciuri.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tabMeciuri.Controls.Add(this.groupMeciFormular);
            this.tabMeciuri.Controls.Add(this.listViewMeciuri);
            this.tabMeciuri.Controls.Add(this.listBoxFavorite);
            this.tabMeciuri.Controls.Add(this.lblFavorite);
            this.tabMeciuri.Location = new System.Drawing.Point(4, 29);
            this.tabMeciuri.Name = "tabMeciuri";
            this.tabMeciuri.Size = new System.Drawing.Size(995, 579);
            this.tabMeciuri.TabIndex = 0;
            this.tabMeciuri.Text = "Meciuri (Ctrl+M)";
            // 
            // groupMeciFormular
            // 
            this.groupMeciFormular.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupMeciFormular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupMeciFormular.Controls.Add(this.lblEchipaAcasa);
            this.groupMeciFormular.Controls.Add(this.txtEchipaAcasa);
            this.groupMeciFormular.Controls.Add(this.lblEchipaOaspete);
            this.groupMeciFormular.Controls.Add(this.txtEchipaOaspete);
            this.groupMeciFormular.Controls.Add(this.lblSport);
            this.groupMeciFormular.Controls.Add(this.comboSport);
            this.groupMeciFormular.Controls.Add(this.lblDataMeci);
            this.groupMeciFormular.Controls.Add(this.txtDataMeci);
            this.groupMeciFormular.Controls.Add(this.lblDataFormat);
            this.groupMeciFormular.Controls.Add(this.lblCotaAcasa);
            this.groupMeciFormular.Controls.Add(this.txtCotaAcasa);
            this.groupMeciFormular.Controls.Add(this.lblCotaEgal);
            this.groupMeciFormular.Controls.Add(this.txtCotaEgal);
            this.groupMeciFormular.Controls.Add(this.lblCotaOaspete);
            this.groupMeciFormular.Controls.Add(this.txtCotaOaspete);
            this.groupMeciFormular.Controls.Add(this.btnAdaugaMeci);
            this.groupMeciFormular.Controls.Add(this.lblHintMeci);
            this.groupMeciFormular.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupMeciFormular.Location = new System.Drawing.Point(8, 8);
            this.groupMeciFormular.Name = "groupMeciFormular";
            this.groupMeciFormular.Size = new System.Drawing.Size(977, 145);
            this.groupMeciFormular.TabIndex = 0;
            this.groupMeciFormular.TabStop = false;
            this.groupMeciFormular.Text = "Adauga meci nou";
            // 
            // lblEchipaAcasa
            // 
            this.lblEchipaAcasa.Location = new System.Drawing.Point(10, 25);
            this.lblEchipaAcasa.Name = "lblEchipaAcasa";
            this.lblEchipaAcasa.Size = new System.Drawing.Size(90, 20);
            this.lblEchipaAcasa.TabIndex = 0;
            this.lblEchipaAcasa.Text = "&Echipa acasa:";
            this.lblEchipaAcasa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEchipaAcasa
            // 
            this.txtEchipaAcasa.Location = new System.Drawing.Point(105, 23);
            this.txtEchipaAcasa.MaxLength = 50;
            this.txtEchipaAcasa.Name = "txtEchipaAcasa";
            this.txtEchipaAcasa.Size = new System.Drawing.Size(140, 27);
            this.txtEchipaAcasa.TabIndex = 0;
            // 
            // lblEchipaOaspete
            // 
            this.lblEchipaOaspete.Location = new System.Drawing.Point(255, 25);
            this.lblEchipaOaspete.Name = "lblEchipaOaspete";
            this.lblEchipaOaspete.Size = new System.Drawing.Size(70, 20);
            this.lblEchipaOaspete.TabIndex = 1;
            this.lblEchipaOaspete.Text = "&Oaspete:";
            this.lblEchipaOaspete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEchipaOaspete
            // 
            this.txtEchipaOaspete.Location = new System.Drawing.Point(330, 23);
            this.txtEchipaOaspete.MaxLength = 50;
            this.txtEchipaOaspete.Name = "txtEchipaOaspete";
            this.txtEchipaOaspete.Size = new System.Drawing.Size(140, 27);
            this.txtEchipaOaspete.TabIndex = 1;
            // 
            // lblSport
            // 
            this.lblSport.Location = new System.Drawing.Point(480, 25);
            this.lblSport.Name = "lblSport";
            this.lblSport.Size = new System.Drawing.Size(50, 20);
            this.lblSport.TabIndex = 2;
            this.lblSport.Text = "&Sport:";
            this.lblSport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboSport
            // 
            this.comboSport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSport.Location = new System.Drawing.Point(535, 23);
            this.comboSport.Name = "comboSport";
            this.comboSport.Size = new System.Drawing.Size(110, 28);
            this.comboSport.TabIndex = 2;
            // 
            // lblDataMeci
            // 
            this.lblDataMeci.Location = new System.Drawing.Point(655, 25);
            this.lblDataMeci.Name = "lblDataMeci";
            this.lblDataMeci.Size = new System.Drawing.Size(45, 20);
            this.lblDataMeci.TabIndex = 3;
            this.lblDataMeci.Text = "&Data:";
            this.lblDataMeci.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDataMeci
            // 
            this.txtDataMeci.ForeColor = System.Drawing.Color.Gray;
            this.txtDataMeci.Location = new System.Drawing.Point(705, 23);
            this.txtDataMeci.Name = "txtDataMeci";
            this.txtDataMeci.Size = new System.Drawing.Size(130, 27);
            this.txtDataMeci.TabIndex = 3;
            this.txtDataMeci.Text = "dd/MM/yyyy";
            this.txtDataMeci.Enter += new System.EventHandler(this.txtDataMeci_Enter);
            this.txtDataMeci.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtData_KeyPress);
            this.txtDataMeci.Leave += new System.EventHandler(this.txtDataMeci_Leave);
            // 
            // lblDataFormat
            // 
            this.lblDataFormat.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblDataFormat.ForeColor = System.Drawing.Color.Gray;
            this.lblDataFormat.Location = new System.Drawing.Point(840, 25);
            this.lblDataFormat.Name = "lblDataFormat";
            this.lblDataFormat.Size = new System.Drawing.Size(120, 20);
            this.lblDataFormat.TabIndex = 4;
            this.lblDataFormat.Text = "ex: 25/06/2025";
            // 
            // lblCotaAcasa
            // 
            this.lblCotaAcasa.Location = new System.Drawing.Point(10, 60);
            this.lblCotaAcasa.Name = "lblCotaAcasa";
            this.lblCotaAcasa.Size = new System.Drawing.Size(90, 20);
            this.lblCotaAcasa.TabIndex = 5;
            this.lblCotaAcasa.Text = "Cota &1:";
            this.lblCotaAcasa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCotaAcasa
            // 
            this.txtCotaAcasa.Location = new System.Drawing.Point(105, 58);
            this.txtCotaAcasa.Name = "txtCotaAcasa";
            this.txtCotaAcasa.Size = new System.Drawing.Size(70, 27);
            this.txtCotaAcasa.TabIndex = 4;
            this.txtCotaAcasa.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCota_KeyPress);
            // 
            // lblCotaEgal
            // 
            this.lblCotaEgal.Location = new System.Drawing.Point(185, 60);
            this.lblCotaEgal.Name = "lblCotaEgal";
            this.lblCotaEgal.Size = new System.Drawing.Size(65, 20);
            this.lblCotaEgal.TabIndex = 6;
            this.lblCotaEgal.Text = "Cota &X:";
            this.lblCotaEgal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCotaEgal
            // 
            this.txtCotaEgal.Location = new System.Drawing.Point(255, 58);
            this.txtCotaEgal.Name = "txtCotaEgal";
            this.txtCotaEgal.Size = new System.Drawing.Size(70, 27);
            this.txtCotaEgal.TabIndex = 5;
            this.txtCotaEgal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCota_KeyPress);
            // 
            // lblCotaOaspete
            // 
            this.lblCotaOaspete.Location = new System.Drawing.Point(335, 60);
            this.lblCotaOaspete.Name = "lblCotaOaspete";
            this.lblCotaOaspete.Size = new System.Drawing.Size(65, 20);
            this.lblCotaOaspete.TabIndex = 7;
            this.lblCotaOaspete.Text = "Cota &2:";
            this.lblCotaOaspete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCotaOaspete
            // 
            this.txtCotaOaspete.Location = new System.Drawing.Point(405, 58);
            this.txtCotaOaspete.Name = "txtCotaOaspete";
            this.txtCotaOaspete.Size = new System.Drawing.Size(70, 27);
            this.txtCotaOaspete.TabIndex = 6;
            this.txtCotaOaspete.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCota_KeyPress);
            // 
            // btnAdaugaMeci
            // 
            this.btnAdaugaMeci.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.btnAdaugaMeci.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAdaugaMeci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdaugaMeci.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdaugaMeci.ForeColor = System.Drawing.Color.White;
            this.btnAdaugaMeci.Location = new System.Drawing.Point(801, 72);
            this.btnAdaugaMeci.Name = "btnAdaugaMeci";
            this.btnAdaugaMeci.Size = new System.Drawing.Size(140, 40);
            this.btnAdaugaMeci.TabIndex = 7;
            this.btnAdaugaMeci.Text = "&Adauga Meci";
            this.btnAdaugaMeci.UseVisualStyleBackColor = false;
            this.btnAdaugaMeci.Click += new System.EventHandler(this.btnAdaugaMeci_Click);
            // 
            // lblHintMeci
            // 
            this.lblHintMeci.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblHintMeci.ForeColor = System.Drawing.Color.Gray;
            this.lblHintMeci.Location = new System.Drawing.Point(10, 108);
            this.lblHintMeci.Name = "lblHintMeci";
            this.lblHintMeci.Size = new System.Drawing.Size(400, 18);
            this.lblHintMeci.TabIndex = 8;
            this.lblHintMeci.Text = "ESC = curata | Ctrl+S = salveaza | Ctrl+R = restaureaza";
            // 
            // listViewMeciuri
            // 
            this.listViewMeciuri.AllowDrop = true;
            this.listViewMeciuri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewMeciuri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.listViewMeciuri.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMeciId,
            this.colMeciAcasa,
            this.colMeciOaspete,
            this.colMeciSport,
            this.colMeciData,
            this.colMeciCotaA,
            this.colMeciCotaE,
            this.colMeciCotaO,
            this.colMeciStatus});
            this.listViewMeciuri.ContextMenuStrip = this.contextMenuMeciuri;
            this.listViewMeciuri.ForeColor = System.Drawing.SystemColors.Window;
            this.listViewMeciuri.FullRowSelect = true;
            this.listViewMeciuri.GridLines = true;
            this.listViewMeciuri.HideSelection = false;
            this.listViewMeciuri.Location = new System.Drawing.Point(8, 160);
            this.listViewMeciuri.Name = "listViewMeciuri";
            this.listViewMeciuri.Size = new System.Drawing.Size(734, 405);
            this.listViewMeciuri.TabIndex = 1;
            this.listViewMeciuri.UseCompatibleStateImageBehavior = false;
            this.listViewMeciuri.View = System.Windows.Forms.View.Details;
            this.listViewMeciuri.DragDrop += new System.Windows.Forms.DragEventHandler(this.listViewMeciuri_DragDrop);
            this.listViewMeciuri.DragEnter += new System.Windows.Forms.DragEventHandler(this.listViewMeciuri_DragEnter);
            this.listViewMeciuri.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listViewMeciuri_MouseDown);
            // 
            // colMeciId
            // 
            this.colMeciId.Text = "ID";
            this.colMeciId.Width = 40;
            // 
            // colMeciAcasa
            // 
            this.colMeciAcasa.Text = "Echipa acasa";
            this.colMeciAcasa.Width = 130;
            // 
            // colMeciOaspete
            // 
            this.colMeciOaspete.Text = "Oaspete";
            this.colMeciOaspete.Width = 130;
            // 
            // colMeciSport
            // 
            this.colMeciSport.Text = "Sport";
            this.colMeciSport.Width = 80;
            // 
            // colMeciData
            // 
            this.colMeciData.Text = "Data";
            this.colMeciData.Width = 130;
            // 
            // colMeciCotaA
            // 
            this.colMeciCotaA.Text = "1";
            this.colMeciCotaA.Width = 55;
            // 
            // colMeciCotaE
            // 
            this.colMeciCotaE.Text = "X";
            this.colMeciCotaE.Width = 55;
            // 
            // colMeciCotaO
            // 
            this.colMeciCotaO.Text = "2";
            this.colMeciCotaO.Width = 55;
            // 
            // colMeciStatus
            // 
            this.colMeciStatus.Text = "Status";
            this.colMeciStatus.Width = 70;
            // 
            // contextMenuMeciuri
            // 
            this.contextMenuMeciuri.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuMeciuri.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contextToggleActiv,
            this.toolStripSeparator2,
            this.contextStergereMeci});
            this.contextMenuMeciuri.Name = "contextMenuMeciuri";
            this.contextMenuMeciuri.Size = new System.Drawing.Size(256, 58);
            this.contextMenuMeciuri.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuMeciuri_Opening);
            // 
            // contextToggleActiv
            // 
            this.contextToggleActiv.Name = "contextToggleActiv";
            this.contextToggleActiv.Size = new System.Drawing.Size(255, 24);
            this.contextToggleActiv.Text = "Activeaza / Inchide pariere";
            this.contextToggleActiv.Click += new System.EventHandler(this.contextToggleActiv_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(252, 6);
            // 
            // contextStergereMeci
            // 
            this.contextStergereMeci.Name = "contextStergereMeci";
            this.contextStergereMeci.Size = new System.Drawing.Size(255, 24);
            this.contextStergereMeci.Text = "Sterge meciul selectat";
            this.contextStergereMeci.Click += new System.EventHandler(this.contextStergereMeci_Click);
            // 
            // listBoxFavorite
            // 
            this.listBoxFavorite.AllowDrop = true;
            this.listBoxFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.listBoxFavorite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxFavorite.ForeColor = System.Drawing.Color.White;
            this.listBoxFavorite.ItemHeight = 20;
            this.listBoxFavorite.Location = new System.Drawing.Point(748, 179);
            this.listBoxFavorite.Name = "listBoxFavorite";
            this.listBoxFavorite.Size = new System.Drawing.Size(238, 384);
            this.listBoxFavorite.TabIndex = 2;
            this.listBoxFavorite.DragDrop += new System.Windows.Forms.DragEventHandler(this.listBoxFavorite_DragDrop);
            this.listBoxFavorite.DragEnter += new System.Windows.Forms.DragEventHandler(this.listBoxFavorite_DragEnter);
            this.listBoxFavorite.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxFavorite_MouseDown);
            // 
            // lblFavorite
            // 
            this.lblFavorite.AutoSize = true;
            this.lblFavorite.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFavorite.ForeColor = System.Drawing.Color.White;
            this.lblFavorite.Location = new System.Drawing.Point(789, 156);
            this.lblFavorite.Name = "lblFavorite";
            this.lblFavorite.Size = new System.Drawing.Size(160, 23);
            this.lblFavorite.TabIndex = 3;
            this.lblFavorite.Text = "⭐ Meciuri Favorite";
            // 
            // tabPariuri
            // 
            this.tabPariuri.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tabPariuri.Controls.Add(this.groupPariuFormular);
            this.tabPariuri.Controls.Add(this.listViewPariuri);
            this.tabPariuri.Location = new System.Drawing.Point(4, 29);
            this.tabPariuri.Name = "tabPariuri";
            this.tabPariuri.Size = new System.Drawing.Size(995, 579);
            this.tabPariuri.TabIndex = 1;
            this.tabPariuri.Text = "Pariuri (Ctrl+P)";
            // 
            // groupPariuFormular
            // 
            this.groupPariuFormular.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupPariuFormular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupPariuFormular.Controls.Add(this.btnVerificaBilet);
            this.groupPariuFormular.Controls.Add(this.btnPrinteazaBilet);
            this.groupPariuFormular.Controls.Add(this.lblNumeParior);
            this.groupPariuFormular.Controls.Add(this.txtNumeParior);
            this.groupPariuFormular.Controls.Add(this.lblMeciPariu);
            this.groupPariuFormular.Controls.Add(this.comboMeciPariu);
            this.groupPariuFormular.Controls.Add(this.lblTipPariu);
            this.groupPariuFormular.Controls.Add(this.comboTipPariu);
            this.groupPariuFormular.Controls.Add(this.lblSumaPariata);
            this.groupPariuFormular.Controls.Add(this.txtSumaPariata);
            this.groupPariuFormular.Controls.Add(this.lblCastigPotential);
            this.groupPariuFormular.Controls.Add(this.btnPlaseazaPariu);
            this.groupPariuFormular.Controls.Add(this.lblAvertisment);
            this.groupPariuFormular.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupPariuFormular.Location = new System.Drawing.Point(8, 8);
            this.groupPariuFormular.Name = "groupPariuFormular";
            this.groupPariuFormular.Size = new System.Drawing.Size(978, 161);
            this.groupPariuFormular.TabIndex = 0;
            this.groupPariuFormular.TabStop = false;
            this.groupPariuFormular.Text = "Plaseaza pariu nou";
            // 
            // btnVerificaBilet
            // 
            this.btnVerificaBilet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnVerificaBilet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerificaBilet.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerificaBilet.ForeColor = System.Drawing.Color.White;
            this.btnVerificaBilet.Location = new System.Drawing.Point(822, 60);
            this.btnVerificaBilet.Name = "btnVerificaBilet";
            this.btnVerificaBilet.Size = new System.Drawing.Size(140, 40);
            this.btnVerificaBilet.TabIndex = 4;
            this.btnVerificaBilet.Text = "&Verifica Bilet";
            this.btnVerificaBilet.UseVisualStyleBackColor = false;
            this.btnVerificaBilet.Click += new System.EventHandler(this.btnVerificaBilet_Click);
            // 
            // btnPrinteazaBilet
            // 
            this.btnPrinteazaBilet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnPrinteazaBilet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrinteazaBilet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrinteazaBilet.ForeColor = System.Drawing.Color.White;
            this.btnPrinteazaBilet.Location = new System.Drawing.Point(822, 106);
            this.btnPrinteazaBilet.Name = "btnPrinteazaBilet";
            this.btnPrinteazaBilet.Size = new System.Drawing.Size(140, 40);
            this.btnPrinteazaBilet.TabIndex = 4;
            this.btnPrinteazaBilet.Text = "&Printeaza bilet";
            this.btnPrinteazaBilet.UseVisualStyleBackColor = false;
            this.btnPrinteazaBilet.Click += new System.EventHandler(this.btnPrinteazaBilet_Click);
            // 
            // lblNumeParior
            // 
            this.lblNumeParior.Location = new System.Drawing.Point(10, 25);
            this.lblNumeParior.Name = "lblNumeParior";
            this.lblNumeParior.Size = new System.Drawing.Size(90, 20);
            this.lblNumeParior.TabIndex = 0;
            this.lblNumeParior.Text = "&Nume parior:";
            this.lblNumeParior.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNumeParior
            // 
            this.txtNumeParior.Location = new System.Drawing.Point(105, 23);
            this.txtNumeParior.MaxLength = 60;
            this.txtNumeParior.Name = "txtNumeParior";
            this.txtNumeParior.Size = new System.Drawing.Size(140, 27);
            this.txtNumeParior.TabIndex = 0;
            // 
            // lblMeciPariu
            // 
            this.lblMeciPariu.Location = new System.Drawing.Point(255, 25);
            this.lblMeciPariu.Name = "lblMeciPariu";
            this.lblMeciPariu.Size = new System.Drawing.Size(45, 20);
            this.lblMeciPariu.TabIndex = 1;
            this.lblMeciPariu.Text = "&Meci:";
            this.lblMeciPariu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboMeciPariu
            // 
            this.comboMeciPariu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMeciPariu.Location = new System.Drawing.Point(305, 23);
            this.comboMeciPariu.Name = "comboMeciPariu";
            this.comboMeciPariu.Size = new System.Drawing.Size(280, 28);
            this.comboMeciPariu.TabIndex = 1;
            this.comboMeciPariu.SelectedIndexChanged += new System.EventHandler(this.comboMeciPariu_SelectedIndexChanged);
            // 
            // lblTipPariu
            // 
            this.lblTipPariu.Location = new System.Drawing.Point(595, 25);
            this.lblTipPariu.Name = "lblTipPariu";
            this.lblTipPariu.Size = new System.Drawing.Size(40, 20);
            this.lblTipPariu.TabIndex = 2;
            this.lblTipPariu.Text = "&Tip:";
            this.lblTipPariu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboTipPariu
            // 
            this.comboTipPariu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTipPariu.Location = new System.Drawing.Point(640, 23);
            this.comboTipPariu.Name = "comboTipPariu";
            this.comboTipPariu.Size = new System.Drawing.Size(130, 28);
            this.comboTipPariu.TabIndex = 2;
            this.comboTipPariu.SelectedIndexChanged += new System.EventHandler(this.comboTipPariu_SelectedIndexChanged);
            // 
            // lblSumaPariata
            // 
            this.lblSumaPariata.Location = new System.Drawing.Point(10, 60);
            this.lblSumaPariata.Name = "lblSumaPariata";
            this.lblSumaPariata.Size = new System.Drawing.Size(90, 20);
            this.lblSumaPariata.TabIndex = 3;
            this.lblSumaPariata.Text = "&Suma (RON):";
            this.lblSumaPariata.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSumaPariata
            // 
            this.txtSumaPariata.Location = new System.Drawing.Point(105, 58);
            this.txtSumaPariata.Name = "txtSumaPariata";
            this.txtSumaPariata.Size = new System.Drawing.Size(100, 27);
            this.txtSumaPariata.TabIndex = 3;
            this.txtSumaPariata.TextChanged += new System.EventHandler(this.txtSumaPariata_TextChanged);
            this.txtSumaPariata.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumar_KeyPress);
            // 
            // lblCastigPotential
            // 
            this.lblCastigPotential.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCastigPotential.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(130)))), ((int)(((byte)(76)))));
            this.lblCastigPotential.Location = new System.Drawing.Point(215, 58);
            this.lblCastigPotential.Name = "lblCastigPotential";
            this.lblCastigPotential.Size = new System.Drawing.Size(380, 24);
            this.lblCastigPotential.TabIndex = 4;
            this.lblCastigPotential.Text = "Castig potential: -";
            // 
            // btnPlaseazaPariu
            // 
            this.btnPlaseazaPariu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnPlaseazaPariu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaseazaPariu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPlaseazaPariu.ForeColor = System.Drawing.Color.White;
            this.btnPlaseazaPariu.Location = new System.Drawing.Point(822, 15);
            this.btnPlaseazaPariu.Name = "btnPlaseazaPariu";
            this.btnPlaseazaPariu.Size = new System.Drawing.Size(140, 40);
            this.btnPlaseazaPariu.TabIndex = 4;
            this.btnPlaseazaPariu.Text = "&Plaseaza Pariu";
            this.btnPlaseazaPariu.UseVisualStyleBackColor = false;
            this.btnPlaseazaPariu.Click += new System.EventHandler(this.btnPlaseazaPariu_Click);
            // 
            // lblAvertisment
            // 
            this.lblAvertisment.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAvertisment.ForeColor = System.Drawing.Color.Red;
            this.lblAvertisment.Location = new System.Drawing.Point(10, 121);
            this.lblAvertisment.Name = "lblAvertisment";
            this.lblAvertisment.Size = new System.Drawing.Size(500, 18);
            this.lblAvertisment.TabIndex = 5;
            this.lblAvertisment.Text = "18+ | Pariaza responsabil! Min: 2 RON | Max: 10.000 RON";
            // 
            // listViewPariuri
            // 
            this.listViewPariuri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewPariuri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.listViewPariuri.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPariuId,
            this.colPariuNume,
            this.colPariuMeci,
            this.colPariuTip,
            this.colPariuSuma,
            this.colPariuCota,
            this.colPariuCastig,
            this.colPariuStatus});
            this.listViewPariuri.ContextMenuStrip = this.contextMenuPariuri;
            this.listViewPariuri.ForeColor = System.Drawing.SystemColors.Window;
            this.listViewPariuri.FullRowSelect = true;
            this.listViewPariuri.GridLines = true;
            this.listViewPariuri.HideSelection = false;
            this.listViewPariuri.Location = new System.Drawing.Point(8, 175);
            this.listViewPariuri.Name = "listViewPariuri";
            this.listViewPariuri.Size = new System.Drawing.Size(978, 380);
            this.listViewPariuri.TabIndex = 1;
            this.listViewPariuri.UseCompatibleStateImageBehavior = false;
            this.listViewPariuri.View = System.Windows.Forms.View.Details;
            // 
            // colPariuId
            // 
            this.colPariuId.Text = "ID";
            this.colPariuId.Width = 40;
            // 
            // colPariuNume
            // 
            this.colPariuNume.Text = "Parior";
            this.colPariuNume.Width = 110;
            // 
            // colPariuMeci
            // 
            this.colPariuMeci.Text = "Meci";
            this.colPariuMeci.Width = 220;
            // 
            // colPariuTip
            // 
            this.colPariuTip.Text = "Tip";
            this.colPariuTip.Width = 100;
            // 
            // colPariuSuma
            // 
            this.colPariuSuma.Text = "Suma";
            this.colPariuSuma.Width = 80;
            // 
            // colPariuCota
            // 
            this.colPariuCota.Text = "Cota";
            // 
            // colPariuCastig
            // 
            this.colPariuCastig.Text = "Castig potential";
            this.colPariuCastig.Width = 110;
            // 
            // colPariuStatus
            // 
            this.colPariuStatus.Text = "Status";
            this.colPariuStatus.Width = 90;
            // 
            // contextMenuPariuri
            // 
            this.contextMenuPariuri.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuPariuri.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contextMarcheazaCastigat,
            this.contextMarcheazaPierdut,
            this.toolStripSeparator3,
            this.contextStergerePariu});
            this.contextMenuPariuri.Name = "contextMenuPariuri";
            this.contextMenuPariuri.Size = new System.Drawing.Size(219, 82);
            this.contextMenuPariuri.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuPariuri_Opening);
            // 
            // contextMarcheazaCastigat
            // 
            this.contextMarcheazaCastigat.Name = "contextMarcheazaCastigat";
            this.contextMarcheazaCastigat.Size = new System.Drawing.Size(218, 24);
            this.contextMarcheazaCastigat.Text = "Marcheaza Castigat";
            this.contextMarcheazaCastigat.Click += new System.EventHandler(this.contextMarcheazaCastigat_Click);
            // 
            // contextMarcheazaPierdut
            // 
            this.contextMarcheazaPierdut.Name = "contextMarcheazaPierdut";
            this.contextMarcheazaPierdut.Size = new System.Drawing.Size(218, 24);
            this.contextMarcheazaPierdut.Text = "Marcheaza Pierdut";
            this.contextMarcheazaPierdut.Click += new System.EventHandler(this.contextMarcheazaPierdut_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(215, 6);
            // 
            // contextStergerePariu
            // 
            this.contextStergerePariu.Name = "contextStergerePariu";
            this.contextStergerePariu.Size = new System.Drawing.Size(218, 24);
            this.contextStergerePariu.Text = "Sterge pariul selectat";
            this.contextStergerePariu.Click += new System.EventHandler(this.contextStergerePariu_Click);
            // 
            // tabUtilizatori
            // 
            this.tabUtilizatori.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tabUtilizatori.Controls.Add(this.groupUtilizatorFormular);
            this.tabUtilizatori.Controls.Add(this.listViewUtilizatori);
            this.tabUtilizatori.Location = new System.Drawing.Point(4, 29);
            this.tabUtilizatori.Name = "tabUtilizatori";
            this.tabUtilizatori.Size = new System.Drawing.Size(995, 579);
            this.tabUtilizatori.TabIndex = 2;
            this.tabUtilizatori.Text = "Utilizatori (Ctrl+U)";
            // 
            // groupUtilizatorFormular
            // 
            this.groupUtilizatorFormular.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupUtilizatorFormular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupUtilizatorFormular.Controls.Add(this.lblNumeUtil);
            this.groupUtilizatorFormular.Controls.Add(this.txtNumeUtil);
            this.groupUtilizatorFormular.Controls.Add(this.lblEmailUtil);
            this.groupUtilizatorFormular.Controls.Add(this.txtEmailUtil);
            this.groupUtilizatorFormular.Controls.Add(this.lblSoldUtil);
            this.groupUtilizatorFormular.Controls.Add(this.txtSoldUtil);
            this.groupUtilizatorFormular.Controls.Add(this.btnAdaugaUtil);
            this.groupUtilizatorFormular.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupUtilizatorFormular.Location = new System.Drawing.Point(8, 8);
            this.groupUtilizatorFormular.Name = "groupUtilizatorFormular";
            this.groupUtilizatorFormular.Size = new System.Drawing.Size(978, 90);
            this.groupUtilizatorFormular.TabIndex = 0;
            this.groupUtilizatorFormular.TabStop = false;
            this.groupUtilizatorFormular.Text = "Inregistreaza utilizator nou";
            // 
            // lblNumeUtil
            // 
            this.lblNumeUtil.Location = new System.Drawing.Point(10, 30);
            this.lblNumeUtil.Name = "lblNumeUtil";
            this.lblNumeUtil.Size = new System.Drawing.Size(70, 20);
            this.lblNumeUtil.TabIndex = 0;
            this.lblNumeUtil.Text = "&Nume:";
            this.lblNumeUtil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNumeUtil
            // 
            this.txtNumeUtil.Location = new System.Drawing.Point(85, 28);
            this.txtNumeUtil.MaxLength = 60;
            this.txtNumeUtil.Name = "txtNumeUtil";
            this.txtNumeUtil.Size = new System.Drawing.Size(140, 27);
            this.txtNumeUtil.TabIndex = 0;
            // 
            // lblEmailUtil
            // 
            this.lblEmailUtil.Location = new System.Drawing.Point(235, 30);
            this.lblEmailUtil.Name = "lblEmailUtil";
            this.lblEmailUtil.Size = new System.Drawing.Size(50, 20);
            this.lblEmailUtil.TabIndex = 1;
            this.lblEmailUtil.Text = "&Email:";
            this.lblEmailUtil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEmailUtil
            // 
            this.txtEmailUtil.Location = new System.Drawing.Point(290, 28);
            this.txtEmailUtil.MaxLength = 100;
            this.txtEmailUtil.Name = "txtEmailUtil";
            this.txtEmailUtil.Size = new System.Drawing.Size(180, 27);
            this.txtEmailUtil.TabIndex = 1;
            // 
            // lblSoldUtil
            // 
            this.lblSoldUtil.Location = new System.Drawing.Point(480, 30);
            this.lblSoldUtil.Name = "lblSoldUtil";
            this.lblSoldUtil.Size = new System.Drawing.Size(85, 20);
            this.lblSoldUtil.TabIndex = 2;
            this.lblSoldUtil.Text = "Sold &initial:";
            this.lblSoldUtil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSoldUtil
            // 
            this.txtSoldUtil.Location = new System.Drawing.Point(570, 28);
            this.txtSoldUtil.Name = "txtSoldUtil";
            this.txtSoldUtil.Size = new System.Drawing.Size(90, 27);
            this.txtSoldUtil.TabIndex = 2;
            this.txtSoldUtil.Text = "0";
            this.txtSoldUtil.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumar_KeyPress);
            // 
            // btnAdaugaUtil
            // 
            this.btnAdaugaUtil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnAdaugaUtil.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAdaugaUtil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdaugaUtil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdaugaUtil.ForeColor = System.Drawing.Color.White;
            this.btnAdaugaUtil.Location = new System.Drawing.Point(820, 20);
            this.btnAdaugaUtil.Name = "btnAdaugaUtil";
            this.btnAdaugaUtil.Size = new System.Drawing.Size(140, 40);
            this.btnAdaugaUtil.TabIndex = 3;
            this.btnAdaugaUtil.Text = "&Adauga User";
            this.btnAdaugaUtil.UseVisualStyleBackColor = false;
            this.btnAdaugaUtil.Click += new System.EventHandler(this.btnAdaugaUtil_Click);
            // 
            // listViewUtilizatori
            // 
            this.listViewUtilizatori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewUtilizatori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.listViewUtilizatori.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colUtilId,
            this.colUtilNume,
            this.colUtilEmail,
            this.colUtilSold,
            this.colUtilPariuri,
            this.colUtilCastigat,
            this.colUtilPierdut,
            this.colUtilData});
            this.listViewUtilizatori.ContextMenuStrip = this.contextMenuUtil;
            this.listViewUtilizatori.ForeColor = System.Drawing.SystemColors.Window;
            this.listViewUtilizatori.FullRowSelect = true;
            this.listViewUtilizatori.GridLines = true;
            this.listViewUtilizatori.HideSelection = false;
            this.listViewUtilizatori.Location = new System.Drawing.Point(8, 105);
            this.listViewUtilizatori.Name = "listViewUtilizatori";
            this.listViewUtilizatori.Size = new System.Drawing.Size(978, 450);
            this.listViewUtilizatori.TabIndex = 1;
            this.listViewUtilizatori.UseCompatibleStateImageBehavior = false;
            this.listViewUtilizatori.View = System.Windows.Forms.View.Details;
            // 
            // colUtilId
            // 
            this.colUtilId.Text = "ID";
            this.colUtilId.Width = 40;
            // 
            // colUtilNume
            // 
            this.colUtilNume.Text = "Nume";
            this.colUtilNume.Width = 130;
            // 
            // colUtilEmail
            // 
            this.colUtilEmail.Text = "Email";
            this.colUtilEmail.Width = 180;
            // 
            // colUtilSold
            // 
            this.colUtilSold.Text = "Sold (RON)";
            this.colUtilSold.Width = 90;
            // 
            // colUtilPariuri
            // 
            this.colUtilPariuri.Text = "Nr. pariuri";
            this.colUtilPariuri.Width = 90;
            // 
            // colUtilCastigat
            // 
            this.colUtilCastigat.Text = "Castigat";
            this.colUtilCastigat.Width = 100;
            // 
            // colUtilPierdut
            // 
            this.colUtilPierdut.Text = "Pierdut";
            this.colUtilPierdut.Width = 100;
            // 
            // colUtilData
            // 
            this.colUtilData.Text = "Data inreg.";
            this.colUtilData.Width = 100;
            // 
            // contextMenuUtil
            // 
            this.contextMenuUtil.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuUtil.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.contextStergereUtil});
            this.contextMenuUtil.Name = "contextMenuUtil";
            this.contextMenuUtil.Size = new System.Drawing.Size(252, 28);
            this.contextMenuUtil.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuUtil_Opening);
            // 
            // contextStergereUtil
            // 
            this.contextStergereUtil.Name = "contextStergereUtil";
            this.contextStergereUtil.Size = new System.Drawing.Size(251, 24);
            this.contextStergereUtil.Text = "Sterge utilizatorul selectat";
            this.contextStergereUtil.Click += new System.EventHandler(this.contextStergereUtil_Click);
            // 
            // tabStatistici
            // 
            this.tabStatistici.BackColor = System.Drawing.Color.White;
            this.tabStatistici.Controls.Add(this.panelGrafic);
            this.tabStatistici.Controls.Add(this.btnActualizeazaGrafic);
            this.tabStatistici.Location = new System.Drawing.Point(4, 29);
            this.tabStatistici.Name = "tabStatistici";
            this.tabStatistici.Size = new System.Drawing.Size(995, 579);
            this.tabStatistici.TabIndex = 3;
            this.tabStatistici.Text = "Statistici (Ctrl+T)";
            // 
            // panelGrafic
            // 
            this.panelGrafic.BackColor = System.Drawing.Color.Transparent;
            this.panelGrafic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGrafic.Location = new System.Drawing.Point(10, 81);
            this.panelGrafic.Name = "panelGrafic";
            this.panelGrafic.Size = new System.Drawing.Size(983, 431);
            this.panelGrafic.TabIndex = 0;
            this.panelGrafic.Paint += new System.Windows.Forms.PaintEventHandler(this.panelGrafic_Paint);
            // 
            // btnActualizeazaGrafic
            // 
            this.btnActualizeazaGrafic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnActualizeazaGrafic.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnActualizeazaGrafic.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizeazaGrafic.ForeColor = System.Drawing.Color.White;
            this.btnActualizeazaGrafic.Location = new System.Drawing.Point(391, 29);
            this.btnActualizeazaGrafic.Name = "btnActualizeazaGrafic";
            this.btnActualizeazaGrafic.Size = new System.Drawing.Size(175, 46);
            this.btnActualizeazaGrafic.TabIndex = 1;
            this.btnActualizeazaGrafic.Text = "Actualizeaza grafic";
            this.btnActualizeazaGrafic.UseVisualStyleBackColor = false;
            this.btnActualizeazaGrafic.Click += new System.EventHandler(this.btnActualizeazaGrafic_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 658);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1013, 26);
            this.statusStrip1.TabIndex = 2;
            // 
            // statusLabel
            // 
            this.statusLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(998, 20);
            this.statusLabel.Spring = true;
            this.statusLabel.Text = "Pariaza responsabil!";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1013, 684);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DICEBet - Pariuri Sportive";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabMeciuri.ResumeLayout(false);
            this.tabMeciuri.PerformLayout();
            this.groupMeciFormular.ResumeLayout(false);
            this.groupMeciFormular.PerformLayout();
            this.contextMenuMeciuri.ResumeLayout(false);
            this.tabPariuri.ResumeLayout(false);
            this.groupPariuFormular.ResumeLayout(false);
            this.groupPariuFormular.PerformLayout();
            this.contextMenuPariuri.ResumeLayout(false);
            this.tabUtilizatori.ResumeLayout(false);
            this.groupUtilizatorFormular.ResumeLayout(false);
            this.groupUtilizatorFormular.PerformLayout();
            this.contextMenuUtil.ResumeLayout(false);
            this.tabStatistici.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        //declaratii private
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem meniuFisier;
        private System.Windows.Forms.ToolStripMenuItem meniuSalveaza;
        private System.Windows.Forms.ToolStripMenuItem meniuIncarcare;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem meniuIesire;
        private System.Windows.Forms.ToolStripMenuItem meniuActiuni;
        private System.Windows.Forms.ToolStripMenuItem meniuNouMeci;
        private System.Windows.Forms.ToolStripMenuItem meniuNouPariu;
        private System.Windows.Forms.ToolStripMenuItem meniuVizualizare;
        private System.Windows.Forms.ToolStripMenuItem meniuVizualizareMeciuri;
        private System.Windows.Forms.ToolStripMenuItem meniuVizualizarePariuri;
        private System.Windows.Forms.ToolStripMenuItem meniuAjutor;
        private System.Windows.Forms.ToolStripMenuItem meniuDespre;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabMeciuri;
        private System.Windows.Forms.TabPage tabPariuri;
        private System.Windows.Forms.TabPage tabUtilizatori;
        private System.Windows.Forms.TabPage tabStatistici;
        private System.Windows.Forms.Panel panelGrafic;
        private System.Windows.Forms.Button btnActualizeazaGrafic;
        private System.Windows.Forms.GroupBox groupMeciFormular;
        private System.Windows.Forms.Label lblEchipaAcasa;
        private System.Windows.Forms.TextBox txtEchipaAcasa;
        private System.Windows.Forms.Label lblEchipaOaspete;
        private System.Windows.Forms.TextBox txtEchipaOaspete;
        private System.Windows.Forms.Label lblSport;
        private System.Windows.Forms.ComboBox comboSport;
        private System.Windows.Forms.Label lblDataMeci;
        private System.Windows.Forms.TextBox txtDataMeci;
        private System.Windows.Forms.Label lblDataFormat;
        private System.Windows.Forms.Label lblCotaAcasa;
        private System.Windows.Forms.TextBox txtCotaAcasa;
        private System.Windows.Forms.Label lblCotaEgal;
        private System.Windows.Forms.TextBox txtCotaEgal;
        private System.Windows.Forms.Label lblCotaOaspete;
        private System.Windows.Forms.TextBox txtCotaOaspete;
        private System.Windows.Forms.Button btnAdaugaMeci;
        private System.Windows.Forms.Label lblHintMeci;
        private System.Windows.Forms.ListView listViewMeciuri;
        private System.Windows.Forms.ColumnHeader colMeciAcasa;
        private System.Windows.Forms.ColumnHeader colMeciOaspete;
        private System.Windows.Forms.ColumnHeader colMeciSport;
        private System.Windows.Forms.ColumnHeader colMeciData;
        private System.Windows.Forms.ColumnHeader colMeciCotaA;
        private System.Windows.Forms.ColumnHeader colMeciCotaE;
        private System.Windows.Forms.ColumnHeader colMeciCotaO;
        private System.Windows.Forms.ColumnHeader colMeciStatus;
        private System.Windows.Forms.ContextMenuStrip contextMenuMeciuri;
        private System.Windows.Forms.ToolStripMenuItem contextToggleActiv;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem contextStergereMeci;
        private System.Windows.Forms.GroupBox groupPariuFormular;
        private System.Windows.Forms.Label lblNumeParior;
        private System.Windows.Forms.TextBox txtNumeParior;
        private System.Windows.Forms.Label lblMeciPariu;
        private System.Windows.Forms.ComboBox comboMeciPariu;
        private System.Windows.Forms.Label lblTipPariu;
        private System.Windows.Forms.ComboBox comboTipPariu;
        private System.Windows.Forms.Label lblSumaPariata;
        private System.Windows.Forms.TextBox txtSumaPariata;
        private System.Windows.Forms.Label lblCastigPotential;
        private System.Windows.Forms.Button btnPlaseazaPariu;
        private System.Windows.Forms.Label lblAvertisment;
        private System.Windows.Forms.ListView listViewPariuri;
        private System.Windows.Forms.ColumnHeader colPariuId;
        private System.Windows.Forms.ColumnHeader colPariuNume;
        private System.Windows.Forms.ColumnHeader colPariuMeci;
        private System.Windows.Forms.ColumnHeader colPariuTip;
        private System.Windows.Forms.ColumnHeader colPariuSuma;
        private System.Windows.Forms.ColumnHeader colPariuCota;
        private System.Windows.Forms.ColumnHeader colPariuCastig;
        private System.Windows.Forms.ColumnHeader colPariuStatus;
        private System.Windows.Forms.ContextMenuStrip contextMenuPariuri;
        private System.Windows.Forms.ToolStripMenuItem contextMarcheazaCastigat;
        private System.Windows.Forms.ToolStripMenuItem contextMarcheazaPierdut;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem contextStergerePariu;
        private System.Windows.Forms.GroupBox groupUtilizatorFormular;
        private System.Windows.Forms.Label lblNumeUtil;
        private System.Windows.Forms.TextBox txtNumeUtil;
        private System.Windows.Forms.Label lblEmailUtil;
        private System.Windows.Forms.TextBox txtEmailUtil;
        private System.Windows.Forms.Label lblSoldUtil;
        private System.Windows.Forms.TextBox txtSoldUtil;
        private System.Windows.Forms.Button btnAdaugaUtil;
        private System.Windows.Forms.ListView listViewUtilizatori;
        private System.Windows.Forms.ColumnHeader colUtilId;
        private System.Windows.Forms.ColumnHeader colUtilNume;
        private System.Windows.Forms.ColumnHeader colUtilEmail;
        private System.Windows.Forms.ColumnHeader colUtilSold;
        private System.Windows.Forms.ColumnHeader colUtilPariuri;
        private System.Windows.Forms.ColumnHeader colUtilCastigat;
        private System.Windows.Forms.ColumnHeader colUtilPierdut;
        private System.Windows.Forms.ColumnHeader colUtilData;
        private System.Windows.Forms.ContextMenuStrip contextMenuUtil;
        private System.Windows.Forms.ToolStripMenuItem contextStergereUtil;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ColumnHeader colMeciId;
        private System.Windows.Forms.Button btnVerificaBilet;
        private System.Windows.Forms.Button btnPrinteazaBilet;
        private System.Windows.Forms.ListBox listBoxFavorite;
        private System.Windows.Forms.Label lblFavorite;
        private System.Windows.Forms.ToolStripMenuItem meniuClasament;
    }
}
