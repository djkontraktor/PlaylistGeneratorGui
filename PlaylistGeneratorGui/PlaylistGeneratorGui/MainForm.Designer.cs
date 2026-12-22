namespace PlaylistGeneratorGui
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            mainControls_SplitContainer = new SplitContainer();
            autoPlaylists_ToolStripContainer = new ToolStripContainer();
            autoPlaylists_DataGridView = new DataGridView();
            autoPlaylists_ToolStrip = new ToolStrip();
            autoPlaylists_Label = new ToolStripLabel();
            addAutoPlaylist_Button = new ToolStripButton();
            removeAutoPlaylist_Button = new ToolStripButton();
            editAutoPlaylist_Button = new ToolStripButton();
            manualPlaylists_ToolStripContainer = new ToolStripContainer();
            manualPlaylists_DataGridView = new DataGridView();
            manualPlaylists_ToolStrip = new ToolStrip();
            manualPlaylists_Label = new ToolStripLabel();
            addManualPlaylist_Button = new ToolStripButton();
            removeManualPlaylist_Button = new ToolStripButton();
            editManualPlaylist_Button = new ToolStripButton();
            outer_SplitContainer = new SplitContainer();
            programSettings_TableLayoutPanel = new TableLayoutPanel();
            unixFormat_CheckBox = new CheckBox();
            playlistOutput_Panel = new FlowLayoutPanel();
            playlistOutputPath_Label = new Label();
            playlistOutputPath_TextBox = new TextBox();
            selectPlaylistOutputPath_Button = new Button();
            musicRoot_Panel = new FlowLayoutPanel();
            localMusicRootPath_Label = new Label();
            musicRoot_TextBox = new TextBox();
            selectMusicRootPath_Button = new Button();
            scan_Button = new Button();
            lastScan_Label = new Label();
            server_FlowLayoutPanel = new FlowLayoutPanel();
            serverUri_Label = new Label();
            serverUri_TextBox = new TextBox();
            master_ToolStripContainer = new ToolStripContainer();
            toolStrip1 = new ToolStrip();
            file_DropDown = new ToolStripDropDownButton();
            importPlaylists_MenuItem = new ToolStripMenuItem();
            exportPlaylists_MenuItem = new ToolStripMenuItem();
            generatePlaylists_MenuItem = new ToolStripMenuItem();
            quitToolStripMenuItem = new ToolStripMenuItem();
            edit_DropDown = new ToolStripDropDownButton();
            undo_MenuItem = new ToolStripMenuItem();
            redo_MenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)mainControls_SplitContainer).BeginInit();
            mainControls_SplitContainer.Panel1.SuspendLayout();
            mainControls_SplitContainer.Panel2.SuspendLayout();
            mainControls_SplitContainer.SuspendLayout();
            autoPlaylists_ToolStripContainer.ContentPanel.SuspendLayout();
            autoPlaylists_ToolStripContainer.TopToolStripPanel.SuspendLayout();
            autoPlaylists_ToolStripContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)autoPlaylists_DataGridView).BeginInit();
            autoPlaylists_ToolStrip.SuspendLayout();
            manualPlaylists_ToolStripContainer.ContentPanel.SuspendLayout();
            manualPlaylists_ToolStripContainer.TopToolStripPanel.SuspendLayout();
            manualPlaylists_ToolStripContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)manualPlaylists_DataGridView).BeginInit();
            manualPlaylists_ToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).BeginInit();
            outer_SplitContainer.Panel1.SuspendLayout();
            outer_SplitContainer.Panel2.SuspendLayout();
            outer_SplitContainer.SuspendLayout();
            programSettings_TableLayoutPanel.SuspendLayout();
            playlistOutput_Panel.SuspendLayout();
            musicRoot_Panel.SuspendLayout();
            server_FlowLayoutPanel.SuspendLayout();
            master_ToolStripContainer.ContentPanel.SuspendLayout();
            master_ToolStripContainer.TopToolStripPanel.SuspendLayout();
            master_ToolStripContainer.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // mainControls_SplitContainer
            // 
            mainControls_SplitContainer.Dock = DockStyle.Fill;
            mainControls_SplitContainer.Location = new Point(0, 0);
            mainControls_SplitContainer.Name = "mainControls_SplitContainer";
            mainControls_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // mainControls_SplitContainer.Panel1
            // 
            mainControls_SplitContainer.Panel1.Controls.Add(autoPlaylists_ToolStripContainer);
            // 
            // mainControls_SplitContainer.Panel2
            // 
            mainControls_SplitContainer.Panel2.Controls.Add(manualPlaylists_ToolStripContainer);
            mainControls_SplitContainer.Size = new Size(818, 631);
            mainControls_SplitContainer.SplitterDistance = 296;
            mainControls_SplitContainer.TabIndex = 0;
            // 
            // autoPlaylists_ToolStripContainer
            // 
            // 
            // autoPlaylists_ToolStripContainer.ContentPanel
            // 
            autoPlaylists_ToolStripContainer.ContentPanel.Controls.Add(autoPlaylists_DataGridView);
            autoPlaylists_ToolStripContainer.ContentPanel.Size = new Size(818, 271);
            autoPlaylists_ToolStripContainer.Dock = DockStyle.Fill;
            autoPlaylists_ToolStripContainer.Location = new Point(0, 0);
            autoPlaylists_ToolStripContainer.Name = "autoPlaylists_ToolStripContainer";
            autoPlaylists_ToolStripContainer.Size = new Size(818, 296);
            autoPlaylists_ToolStripContainer.TabIndex = 3;
            autoPlaylists_ToolStripContainer.Text = "toolStripContainer1";
            // 
            // autoPlaylists_ToolStripContainer.TopToolStripPanel
            // 
            autoPlaylists_ToolStripContainer.TopToolStripPanel.Controls.Add(autoPlaylists_ToolStrip);
            // 
            // autoPlaylists_DataGridView
            // 
            autoPlaylists_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            autoPlaylists_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            autoPlaylists_DataGridView.Dock = DockStyle.Fill;
            autoPlaylists_DataGridView.Location = new Point(0, 0);
            autoPlaylists_DataGridView.MultiSelect = false;
            autoPlaylists_DataGridView.Name = "autoPlaylists_DataGridView";
            autoPlaylists_DataGridView.ReadOnly = true;
            autoPlaylists_DataGridView.Size = new Size(818, 271);
            autoPlaylists_DataGridView.TabIndex = 1;
            autoPlaylists_DataGridView.CellDoubleClick += AutoPlaylist_DoubleClick;
            autoPlaylists_DataGridView.CellMouseDown += AutoPlaylistMouseDown;
            autoPlaylists_DataGridView.SortCompare += AutoPlaylistsSortCompare;
            // 
            // autoPlaylists_ToolStrip
            // 
            autoPlaylists_ToolStrip.Dock = DockStyle.None;
            autoPlaylists_ToolStrip.Items.AddRange(new ToolStripItem[] { autoPlaylists_Label, addAutoPlaylist_Button, removeAutoPlaylist_Button, editAutoPlaylist_Button });
            autoPlaylists_ToolStrip.Location = new Point(3, 0);
            autoPlaylists_ToolStrip.Name = "autoPlaylists_ToolStrip";
            autoPlaylists_ToolStrip.Size = new Size(242, 25);
            autoPlaylists_ToolStrip.TabIndex = 0;
            autoPlaylists_ToolStrip.Text = "toolStrip1";
            // 
            // autoPlaylists_Label
            // 
            autoPlaylists_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            autoPlaylists_Label.Name = "autoPlaylists_Label";
            autoPlaylists_Label.Size = new Size(110, 22);
            autoPlaylists_Label.Text = "Autoplaylists";
            // 
            // addAutoPlaylist_Button
            // 
            addAutoPlaylist_Button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            addAutoPlaylist_Button.Image = (Image)resources.GetObject("addAutoPlaylist_Button.Image");
            addAutoPlaylist_Button.ImageTransparentColor = Color.Magenta;
            addAutoPlaylist_Button.Name = "addAutoPlaylist_Button";
            addAutoPlaylist_Button.Size = new Size(35, 22);
            addAutoPlaylist_Button.Text = "New";
            addAutoPlaylist_Button.Click += AddAutoplaylist_Click;
            // 
            // removeAutoPlaylist_Button
            // 
            removeAutoPlaylist_Button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            removeAutoPlaylist_Button.Image = (Image)resources.GetObject("removeAutoPlaylist_Button.Image");
            removeAutoPlaylist_Button.ImageTransparentColor = Color.Magenta;
            removeAutoPlaylist_Button.Name = "removeAutoPlaylist_Button";
            removeAutoPlaylist_Button.Size = new Size(54, 22);
            removeAutoPlaylist_Button.Text = "Remove";
            removeAutoPlaylist_Button.Click += RemoveAutoplaylist_Click;
            // 
            // editAutoPlaylist_Button
            // 
            editAutoPlaylist_Button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            editAutoPlaylist_Button.Image = (Image)resources.GetObject("editAutoPlaylist_Button.Image");
            editAutoPlaylist_Button.ImageTransparentColor = Color.Magenta;
            editAutoPlaylist_Button.Name = "editAutoPlaylist_Button";
            editAutoPlaylist_Button.Size = new Size(31, 22);
            editAutoPlaylist_Button.Text = "Edit";
            editAutoPlaylist_Button.Click += EditAutoplaylist_Click;
            // 
            // manualPlaylists_ToolStripContainer
            // 
            // 
            // manualPlaylists_ToolStripContainer.ContentPanel
            // 
            manualPlaylists_ToolStripContainer.ContentPanel.Controls.Add(manualPlaylists_DataGridView);
            manualPlaylists_ToolStripContainer.ContentPanel.Size = new Size(818, 306);
            manualPlaylists_ToolStripContainer.Dock = DockStyle.Fill;
            manualPlaylists_ToolStripContainer.Location = new Point(0, 0);
            manualPlaylists_ToolStripContainer.Name = "manualPlaylists_ToolStripContainer";
            manualPlaylists_ToolStripContainer.Size = new Size(818, 331);
            manualPlaylists_ToolStripContainer.TabIndex = 3;
            manualPlaylists_ToolStripContainer.Text = "toolStripContainer2";
            // 
            // manualPlaylists_ToolStripContainer.TopToolStripPanel
            // 
            manualPlaylists_ToolStripContainer.TopToolStripPanel.Controls.Add(manualPlaylists_ToolStrip);
            // 
            // manualPlaylists_DataGridView
            // 
            manualPlaylists_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            manualPlaylists_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            manualPlaylists_DataGridView.Dock = DockStyle.Fill;
            manualPlaylists_DataGridView.Location = new Point(0, 0);
            manualPlaylists_DataGridView.MultiSelect = false;
            manualPlaylists_DataGridView.Name = "manualPlaylists_DataGridView";
            manualPlaylists_DataGridView.ReadOnly = true;
            manualPlaylists_DataGridView.Size = new Size(818, 306);
            manualPlaylists_DataGridView.TabIndex = 1;
            manualPlaylists_DataGridView.CellDoubleClick += ManualPlaylist_DoubleClick;
            manualPlaylists_DataGridView.CellMouseDown += ManualPlaylistMouseDown;
            manualPlaylists_DataGridView.SortCompare += ManualPlaylistsSortCompare;
            // 
            // manualPlaylists_ToolStrip
            // 
            manualPlaylists_ToolStrip.Dock = DockStyle.None;
            manualPlaylists_ToolStrip.Items.AddRange(new ToolStripItem[] { manualPlaylists_Label, addManualPlaylist_Button, removeManualPlaylist_Button, editManualPlaylist_Button });
            manualPlaylists_ToolStrip.Location = new Point(3, 0);
            manualPlaylists_ToolStrip.Name = "manualPlaylists_ToolStrip";
            manualPlaylists_ToolStrip.Size = new Size(267, 25);
            manualPlaylists_ToolStrip.TabIndex = 0;
            manualPlaylists_ToolStrip.Text = "toolStrip1";
            // 
            // manualPlaylists_Label
            // 
            manualPlaylists_Label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            manualPlaylists_Label.Name = "manualPlaylists_Label";
            manualPlaylists_Label.Size = new Size(135, 22);
            manualPlaylists_Label.Text = "Manual Playlists";
            // 
            // addManualPlaylist_Button
            // 
            addManualPlaylist_Button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            addManualPlaylist_Button.Image = (Image)resources.GetObject("addManualPlaylist_Button.Image");
            addManualPlaylist_Button.ImageTransparentColor = Color.Magenta;
            addManualPlaylist_Button.Name = "addManualPlaylist_Button";
            addManualPlaylist_Button.Size = new Size(35, 22);
            addManualPlaylist_Button.Text = "New";
            addManualPlaylist_Button.Click += AddManualplaylist_Click;
            // 
            // removeManualPlaylist_Button
            // 
            removeManualPlaylist_Button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            removeManualPlaylist_Button.Image = (Image)resources.GetObject("removeManualPlaylist_Button.Image");
            removeManualPlaylist_Button.ImageTransparentColor = Color.Magenta;
            removeManualPlaylist_Button.Name = "removeManualPlaylist_Button";
            removeManualPlaylist_Button.Size = new Size(54, 22);
            removeManualPlaylist_Button.Text = "Remove";
            removeManualPlaylist_Button.Click += RemoveManualplaylist_Click;
            // 
            // editManualPlaylist_Button
            // 
            editManualPlaylist_Button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            editManualPlaylist_Button.Image = (Image)resources.GetObject("editManualPlaylist_Button.Image");
            editManualPlaylist_Button.ImageTransparentColor = Color.Magenta;
            editManualPlaylist_Button.Name = "editManualPlaylist_Button";
            editManualPlaylist_Button.Size = new Size(31, 22);
            editManualPlaylist_Button.Text = "Edit";
            editManualPlaylist_Button.Click += EditManualplaylist_Click;
            // 
            // outer_SplitContainer
            // 
            outer_SplitContainer.Dock = DockStyle.Fill;
            outer_SplitContainer.FixedPanel = FixedPanel.Panel2;
            outer_SplitContainer.IsSplitterFixed = true;
            outer_SplitContainer.Location = new Point(0, 0);
            outer_SplitContainer.Name = "outer_SplitContainer";
            // 
            // outer_SplitContainer.Panel1
            // 
            outer_SplitContainer.Panel1.Controls.Add(mainControls_SplitContainer);
            // 
            // outer_SplitContainer.Panel2
            // 
            outer_SplitContainer.Panel2.Controls.Add(programSettings_TableLayoutPanel);
            outer_SplitContainer.Size = new Size(1183, 631);
            outer_SplitContainer.SplitterDistance = 818;
            outer_SplitContainer.TabIndex = 1;
            // 
            // programSettings_TableLayoutPanel
            // 
            programSettings_TableLayoutPanel.ColumnCount = 1;
            programSettings_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            programSettings_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            programSettings_TableLayoutPanel.Controls.Add(unixFormat_CheckBox, 0, 3);
            programSettings_TableLayoutPanel.Controls.Add(playlistOutput_Panel, 0, 0);
            programSettings_TableLayoutPanel.Controls.Add(musicRoot_Panel, 0, 1);
            programSettings_TableLayoutPanel.Controls.Add(server_FlowLayoutPanel, 0, 2);
            programSettings_TableLayoutPanel.Dock = DockStyle.Fill;
            programSettings_TableLayoutPanel.Location = new Point(0, 0);
            programSettings_TableLayoutPanel.Name = "programSettings_TableLayoutPanel";
            programSettings_TableLayoutPanel.RowCount = 4;
            programSettings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 24.9999962F));
            programSettings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25.0000038F));
            programSettings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25.0000038F));
            programSettings_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 24.9999962F));
            programSettings_TableLayoutPanel.Size = new Size(361, 631);
            programSettings_TableLayoutPanel.TabIndex = 0;
            // 
            // unixFormat_CheckBox
            // 
            unixFormat_CheckBox.AutoSize = true;
            unixFormat_CheckBox.Checked = true;
            unixFormat_CheckBox.CheckState = CheckState.Checked;
            unixFormat_CheckBox.Dock = DockStyle.Fill;
            unixFormat_CheckBox.Location = new Point(3, 474);
            unixFormat_CheckBox.Name = "unixFormat_CheckBox";
            unixFormat_CheckBox.Size = new Size(355, 154);
            unixFormat_CheckBox.TabIndex = 4;
            unixFormat_CheckBox.Text = "Use Unix Path Separators?";
            unixFormat_CheckBox.TextAlign = ContentAlignment.MiddleCenter;
            unixFormat_CheckBox.UseVisualStyleBackColor = true;
            unixFormat_CheckBox.CheckStateChanged += UseUnix_Changed;
            // 
            // playlistOutput_Panel
            // 
            playlistOutput_Panel.Controls.Add(playlistOutputPath_Label);
            playlistOutput_Panel.Controls.Add(playlistOutputPath_TextBox);
            playlistOutput_Panel.Controls.Add(selectPlaylistOutputPath_Button);
            playlistOutput_Panel.Dock = DockStyle.Fill;
            playlistOutput_Panel.FlowDirection = FlowDirection.TopDown;
            playlistOutput_Panel.Location = new Point(3, 3);
            playlistOutput_Panel.Name = "playlistOutput_Panel";
            playlistOutput_Panel.Size = new Size(355, 151);
            playlistOutput_Panel.TabIndex = 8;
            // 
            // playlistOutputPath_Label
            // 
            playlistOutputPath_Label.AutoSize = true;
            playlistOutputPath_Label.Location = new Point(3, 0);
            playlistOutputPath_Label.Name = "playlistOutputPath_Label";
            playlistOutputPath_Label.Size = new Size(139, 15);
            playlistOutputPath_Label.TabIndex = 0;
            playlistOutputPath_Label.Text = "Playlist Output Directory:";
            playlistOutputPath_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // playlistOutputPath_TextBox
            // 
            playlistOutputPath_TextBox.Anchor = AnchorStyles.Left;
            playlistOutputPath_TextBox.Location = new Point(3, 18);
            playlistOutputPath_TextBox.Name = "playlistOutputPath_TextBox";
            playlistOutputPath_TextBox.ReadOnly = true;
            playlistOutputPath_TextBox.Size = new Size(343, 23);
            playlistOutputPath_TextBox.TabIndex = 5;
            // 
            // selectPlaylistOutputPath_Button
            // 
            selectPlaylistOutputPath_Button.Location = new Point(3, 47);
            selectPlaylistOutputPath_Button.Name = "selectPlaylistOutputPath_Button";
            selectPlaylistOutputPath_Button.Size = new Size(75, 23);
            selectPlaylistOutputPath_Button.TabIndex = 6;
            selectPlaylistOutputPath_Button.Text = "Select";
            selectPlaylistOutputPath_Button.UseVisualStyleBackColor = true;
            selectPlaylistOutputPath_Button.Click += ChoosePlaylistOutputPath_Click;
            // 
            // musicRoot_Panel
            // 
            musicRoot_Panel.Controls.Add(localMusicRootPath_Label);
            musicRoot_Panel.Controls.Add(musicRoot_TextBox);
            musicRoot_Panel.Controls.Add(selectMusicRootPath_Button);
            musicRoot_Panel.Controls.Add(scan_Button);
            musicRoot_Panel.Controls.Add(lastScan_Label);
            musicRoot_Panel.Dock = DockStyle.Fill;
            musicRoot_Panel.FlowDirection = FlowDirection.TopDown;
            musicRoot_Panel.Location = new Point(3, 160);
            musicRoot_Panel.Name = "musicRoot_Panel";
            musicRoot_Panel.Size = new Size(355, 151);
            musicRoot_Panel.TabIndex = 9;
            // 
            // localMusicRootPath_Label
            // 
            localMusicRootPath_Label.AutoSize = true;
            localMusicRootPath_Label.Location = new Point(3, 0);
            localMusicRootPath_Label.Name = "localMusicRootPath_Label";
            localMusicRootPath_Label.Size = new Size(160, 15);
            localMusicRootPath_Label.TabIndex = 1;
            localMusicRootPath_Label.Text = "Music Library Root Directory:";
            localMusicRootPath_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // musicRoot_TextBox
            // 
            musicRoot_TextBox.Anchor = AnchorStyles.Left;
            musicRoot_TextBox.Location = new Point(3, 18);
            musicRoot_TextBox.Name = "musicRoot_TextBox";
            musicRoot_TextBox.ReadOnly = true;
            musicRoot_TextBox.Size = new Size(343, 23);
            musicRoot_TextBox.TabIndex = 6;
            // 
            // selectMusicRootPath_Button
            // 
            selectMusicRootPath_Button.Location = new Point(3, 47);
            selectMusicRootPath_Button.Name = "selectMusicRootPath_Button";
            selectMusicRootPath_Button.Size = new Size(75, 23);
            selectMusicRootPath_Button.TabIndex = 7;
            selectMusicRootPath_Button.Text = "Select";
            selectMusicRootPath_Button.UseVisualStyleBackColor = true;
            selectMusicRootPath_Button.Click += ChooseMusicRootPath_Click;
            // 
            // scan_Button
            // 
            scan_Button.Location = new Point(3, 76);
            scan_Button.Name = "scan_Button";
            scan_Button.Size = new Size(98, 23);
            scan_Button.TabIndex = 8;
            scan_Button.Text = "Scan Library";
            scan_Button.UseVisualStyleBackColor = true;
            scan_Button.Click += ScanLibrary_Click;
            // 
            // lastScan_Label
            // 
            lastScan_Label.AutoSize = true;
            lastScan_Label.Location = new Point(3, 102);
            lastScan_Label.Name = "lastScan_Label";
            lastScan_Label.Size = new Size(93, 15);
            lastScan_Label.TabIndex = 9;
            lastScan_Label.Text = "Last Scan: Never";
            // 
            // server_FlowLayoutPanel
            // 
            server_FlowLayoutPanel.Controls.Add(serverUri_Label);
            server_FlowLayoutPanel.Controls.Add(serverUri_TextBox);
            server_FlowLayoutPanel.Dock = DockStyle.Fill;
            server_FlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            server_FlowLayoutPanel.Location = new Point(3, 317);
            server_FlowLayoutPanel.Name = "server_FlowLayoutPanel";
            server_FlowLayoutPanel.Size = new Size(355, 151);
            server_FlowLayoutPanel.TabIndex = 0;
            // 
            // serverUri_Label
            // 
            serverUri_Label.AutoSize = true;
            serverUri_Label.Location = new Point(3, 0);
            serverUri_Label.Name = "serverUri_Label";
            serverUri_Label.Size = new Size(98, 15);
            serverUri_Label.TabIndex = 2;
            serverUri_Label.Text = "Music Server URI:";
            serverUri_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // serverUri_TextBox
            // 
            serverUri_TextBox.Anchor = AnchorStyles.Left;
            serverUri_TextBox.Location = new Point(3, 18);
            serverUri_TextBox.Name = "serverUri_TextBox";
            serverUri_TextBox.Size = new Size(343, 23);
            serverUri_TextBox.TabIndex = 7;
            serverUri_TextBox.TextChanged += ServerTextChanged;
            // 
            // master_ToolStripContainer
            // 
            // 
            // master_ToolStripContainer.ContentPanel
            // 
            master_ToolStripContainer.ContentPanel.Controls.Add(outer_SplitContainer);
            master_ToolStripContainer.ContentPanel.Size = new Size(1183, 631);
            master_ToolStripContainer.Dock = DockStyle.Fill;
            master_ToolStripContainer.Location = new Point(0, 0);
            master_ToolStripContainer.Name = "master_ToolStripContainer";
            master_ToolStripContainer.Size = new Size(1183, 656);
            master_ToolStripContainer.TabIndex = 2;
            master_ToolStripContainer.Text = "toolStripContainer1";
            // 
            // master_ToolStripContainer.TopToolStripPanel
            // 
            master_ToolStripContainer.TopToolStripPanel.Controls.Add(toolStrip1);
            // 
            // toolStrip1
            // 
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.Items.AddRange(new ToolStripItem[] { file_DropDown, edit_DropDown });
            toolStrip1.Location = new Point(3, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(90, 25);
            toolStrip1.TabIndex = 0;
            // 
            // file_DropDown
            // 
            file_DropDown.DisplayStyle = ToolStripItemDisplayStyle.Text;
            file_DropDown.DropDownItems.AddRange(new ToolStripItem[] { importPlaylists_MenuItem, exportPlaylists_MenuItem, generatePlaylists_MenuItem, quitToolStripMenuItem });
            file_DropDown.Image = (Image)resources.GetObject("file_DropDown.Image");
            file_DropDown.ImageTransparentColor = Color.Magenta;
            file_DropDown.Name = "file_DropDown";
            file_DropDown.Size = new Size(38, 22);
            file_DropDown.Text = "File";
            // 
            // importPlaylists_MenuItem
            // 
            importPlaylists_MenuItem.Name = "importPlaylists_MenuItem";
            importPlaylists_MenuItem.ShortcutKeys = Keys.Control | Keys.O;
            importPlaylists_MenuItem.Size = new Size(244, 22);
            importPlaylists_MenuItem.Text = "Import Playlists .xml";
            importPlaylists_MenuItem.Click += importPlaylists_MenuItem_Click;
            // 
            // exportPlaylists_MenuItem
            // 
            exportPlaylists_MenuItem.Name = "exportPlaylists_MenuItem";
            exportPlaylists_MenuItem.ShortcutKeys = Keys.Control | Keys.S;
            exportPlaylists_MenuItem.Size = new Size(244, 22);
            exportPlaylists_MenuItem.Text = "Export Playlists .xml";
            exportPlaylists_MenuItem.Click += exportPlaylists_MenuItem_Click;
            // 
            // generatePlaylists_MenuItem
            // 
            generatePlaylists_MenuItem.Name = "generatePlaylists_MenuItem";
            generatePlaylists_MenuItem.ShortcutKeys = Keys.Control | Keys.G;
            generatePlaylists_MenuItem.Size = new Size(244, 22);
            generatePlaylists_MenuItem.Text = "Generate .m3u8 Playlists";
            generatePlaylists_MenuItem.Click += generatePlaylists_MenuItem_Click;
            // 
            // quitToolStripMenuItem
            // 
            quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            quitToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Q;
            quitToolStripMenuItem.Size = new Size(244, 22);
            quitToolStripMenuItem.Text = "Quit";
            quitToolStripMenuItem.Click += quitToolStripMenuItem_Click;
            // 
            // edit_DropDown
            // 
            edit_DropDown.DisplayStyle = ToolStripItemDisplayStyle.Text;
            edit_DropDown.DropDownItems.AddRange(new ToolStripItem[] { undo_MenuItem, redo_MenuItem });
            edit_DropDown.Image = (Image)resources.GetObject("edit_DropDown.Image");
            edit_DropDown.ImageTransparentColor = Color.Magenta;
            edit_DropDown.Name = "edit_DropDown";
            edit_DropDown.Size = new Size(40, 22);
            edit_DropDown.Text = "Edit";
            // 
            // undo_MenuItem
            // 
            undo_MenuItem.Name = "undo_MenuItem";
            undo_MenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            undo_MenuItem.Size = new Size(144, 22);
            undo_MenuItem.Text = "Undo";
            undo_MenuItem.Click += undo_MenuItem_Click;
            // 
            // redo_MenuItem
            // 
            redo_MenuItem.Name = "redo_MenuItem";
            redo_MenuItem.ShortcutKeys = Keys.Control | Keys.Y;
            redo_MenuItem.Size = new Size(144, 22);
            redo_MenuItem.Text = "Redo";
            redo_MenuItem.Click += redo_MenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1183, 656);
            Controls.Add(master_ToolStripContainer);
            Name = "MainForm";
            Text = "m3u8 Tool v0.1";
            mainControls_SplitContainer.Panel1.ResumeLayout(false);
            mainControls_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)mainControls_SplitContainer).EndInit();
            mainControls_SplitContainer.ResumeLayout(false);
            autoPlaylists_ToolStripContainer.ContentPanel.ResumeLayout(false);
            autoPlaylists_ToolStripContainer.TopToolStripPanel.ResumeLayout(false);
            autoPlaylists_ToolStripContainer.TopToolStripPanel.PerformLayout();
            autoPlaylists_ToolStripContainer.ResumeLayout(false);
            autoPlaylists_ToolStripContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)autoPlaylists_DataGridView).EndInit();
            autoPlaylists_ToolStrip.ResumeLayout(false);
            autoPlaylists_ToolStrip.PerformLayout();
            manualPlaylists_ToolStripContainer.ContentPanel.ResumeLayout(false);
            manualPlaylists_ToolStripContainer.TopToolStripPanel.ResumeLayout(false);
            manualPlaylists_ToolStripContainer.TopToolStripPanel.PerformLayout();
            manualPlaylists_ToolStripContainer.ResumeLayout(false);
            manualPlaylists_ToolStripContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)manualPlaylists_DataGridView).EndInit();
            manualPlaylists_ToolStrip.ResumeLayout(false);
            manualPlaylists_ToolStrip.PerformLayout();
            outer_SplitContainer.Panel1.ResumeLayout(false);
            outer_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).EndInit();
            outer_SplitContainer.ResumeLayout(false);
            programSettings_TableLayoutPanel.ResumeLayout(false);
            programSettings_TableLayoutPanel.PerformLayout();
            playlistOutput_Panel.ResumeLayout(false);
            playlistOutput_Panel.PerformLayout();
            musicRoot_Panel.ResumeLayout(false);
            musicRoot_Panel.PerformLayout();
            server_FlowLayoutPanel.ResumeLayout(false);
            server_FlowLayoutPanel.PerformLayout();
            master_ToolStripContainer.ContentPanel.ResumeLayout(false);
            master_ToolStripContainer.TopToolStripPanel.ResumeLayout(false);
            master_ToolStripContainer.TopToolStripPanel.PerformLayout();
            master_ToolStripContainer.ResumeLayout(false);
            master_ToolStripContainer.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ToolStrip manualPlaylists_ToolStrip;
        private ToolStrip autoPlaylists_ToolStrip;
        private ToolStripButton addAutoPlaylist_Button;
        private ToolStripLabel autoPlaylists_Label;
        private ToolStripLabel manualPlaylists_Label;
        private ToolStripButton addManualPlaylist_Button;
        private ToolStripButton removeAutoPlaylist_Button;
        private ToolStripButton removeManualPlaylist_Button;
        private ToolStripButton editManualPlaylist_Button;
        private ToolStripButton editAutoPlaylist_Button;
        private DataGridView autoPlaylists_DataGridView;
        private DataGridView manualPlaylists_DataGridView;
        private SplitContainer outer_SplitContainer;
        private SplitContainer mainControls_SplitContainer;
        private TableLayoutPanel programSettings_TableLayoutPanel;
        private Label playlistOutputPath_Label;
        private Label localMusicRootPath_Label;
        private Label serverUri_Label;
        private CheckBox unixFormat_CheckBox;
        private TextBox playlistOutputPath_TextBox;
        private TextBox musicRoot_TextBox;
        private TextBox serverUri_TextBox;
        private FlowLayoutPanel playlistOutput_Panel;
        private FlowLayoutPanel musicRoot_Panel;
        private Button selectMusicRootPath_Button;
        private Button selectPlaylistOutputPath_Button;
        private FlowLayoutPanel server_FlowLayoutPanel;
        private Button scan_Button;
        private Label lastScan_Label;
        private ToolStripContainer autoPlaylists_ToolStripContainer;
        private ToolStripContainer manualPlaylists_ToolStripContainer;
        private ToolStripContainer master_ToolStripContainer;
        private ToolStrip toolStrip1;
        private ToolStripDropDownButton edit_DropDown;
        private ToolStripMenuItem undo_MenuItem;
        private ToolStripMenuItem redo_MenuItem;
        private ToolStripDropDownButton file_DropDown;
        private ToolStripMenuItem exportPlaylists_MenuItem;
        private ToolStripMenuItem importPlaylists_MenuItem;
        private ToolStripMenuItem generatePlaylists_MenuItem;
        private ToolStripMenuItem quitToolStripMenuItem;
    }
}
