namespace PlaylistGeneratorGui
{
    partial class ManualplaylistForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            viewers_SplitContainer = new SplitContainer();
            playlist_DataGridView = new DataGridView();
            library_TreeView = new TreeView();
            outer_SplitContainer = new SplitContainer();
            header_FlowLayoutPanel = new FlowLayoutPanel();
            playlistName_Label = new Label();
            playlistName_TextBox = new TextBox();
            lower_SplitContainer = new SplitContainer();
            buttons_FlowLayoutPanel = new FlowLayoutPanel();
            ok_Button = new Button();
            relativePath_Label = new Label();
            relativePath_TextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)viewers_SplitContainer).BeginInit();
            viewers_SplitContainer.Panel1.SuspendLayout();
            viewers_SplitContainer.Panel2.SuspendLayout();
            viewers_SplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)playlist_DataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).BeginInit();
            outer_SplitContainer.Panel1.SuspendLayout();
            outer_SplitContainer.Panel2.SuspendLayout();
            outer_SplitContainer.SuspendLayout();
            header_FlowLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lower_SplitContainer).BeginInit();
            lower_SplitContainer.Panel1.SuspendLayout();
            lower_SplitContainer.Panel2.SuspendLayout();
            lower_SplitContainer.SuspendLayout();
            buttons_FlowLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // viewers_SplitContainer
            // 
            viewers_SplitContainer.Dock = DockStyle.Fill;
            viewers_SplitContainer.Location = new Point(0, 0);
            viewers_SplitContainer.Name = "viewers_SplitContainer";
            viewers_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // viewers_SplitContainer.Panel1
            // 
            viewers_SplitContainer.Panel1.Controls.Add(playlist_DataGridView);
            // 
            // viewers_SplitContainer.Panel2
            // 
            viewers_SplitContainer.Panel2.Controls.Add(library_TreeView);
            viewers_SplitContainer.Size = new Size(800, 379);
            viewers_SplitContainer.SplitterDistance = 193;
            viewers_SplitContainer.TabIndex = 0;
            // 
            // playlist_DataGridView
            // 
            playlist_DataGridView.AllowDrop = true;
            playlist_DataGridView.AllowUserToAddRows = false;
            playlist_DataGridView.AllowUserToDeleteRows = false;
            playlist_DataGridView.AllowUserToResizeRows = false;
            playlist_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            playlist_DataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            playlist_DataGridView.Dock = DockStyle.Fill;
            playlist_DataGridView.EditMode = DataGridViewEditMode.EditProgrammatically;
            playlist_DataGridView.Location = new Point(0, 0);
            playlist_DataGridView.MultiSelect = false;
            playlist_DataGridView.Name = "playlist_DataGridView";
            playlist_DataGridView.RowHeadersVisible = false;
            playlist_DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            playlist_DataGridView.ShowEditingIcon = false;
            playlist_DataGridView.Size = new Size(800, 193);
            playlist_DataGridView.TabIndex = 0;
            playlist_DataGridView.DragDrop += PlaylistView_DragDrop;
            playlist_DataGridView.DragOver += PlaylistView_DragOver;
            playlist_DataGridView.KeyDown += PlaylistView_KeyDown;
            playlist_DataGridView.MouseDown += PlaylistSelect_MouseDown;
            playlist_DataGridView.MouseMove += PlaylistSelect_MouseMove;
            // 
            // library_TreeView
            // 
            library_TreeView.Dock = DockStyle.Fill;
            library_TreeView.Location = new Point(0, 0);
            library_TreeView.Name = "library_TreeView";
            library_TreeView.Size = new Size(800, 182);
            library_TreeView.TabIndex = 0;
            library_TreeView.AfterSelect += SelectedTrack_Changed;
            library_TreeView.NodeMouseDoubleClick += TreeView_DoubleClickTrack;
            // 
            // outer_SplitContainer
            // 
            outer_SplitContainer.Dock = DockStyle.Fill;
            outer_SplitContainer.FixedPanel = FixedPanel.Panel1;
            outer_SplitContainer.IsSplitterFixed = true;
            outer_SplitContainer.Location = new Point(0, 0);
            outer_SplitContainer.Name = "outer_SplitContainer";
            outer_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // outer_SplitContainer.Panel1
            // 
            outer_SplitContainer.Panel1.Controls.Add(header_FlowLayoutPanel);
            // 
            // outer_SplitContainer.Panel2
            // 
            outer_SplitContainer.Panel2.Controls.Add(lower_SplitContainer);
            outer_SplitContainer.Size = new Size(800, 450);
            outer_SplitContainer.SplitterDistance = 31;
            outer_SplitContainer.TabIndex = 1;
            // 
            // header_FlowLayoutPanel
            // 
            header_FlowLayoutPanel.Controls.Add(playlistName_Label);
            header_FlowLayoutPanel.Controls.Add(playlistName_TextBox);
            header_FlowLayoutPanel.Controls.Add(relativePath_Label);
            header_FlowLayoutPanel.Controls.Add(relativePath_TextBox);
            header_FlowLayoutPanel.Dock = DockStyle.Fill;
            header_FlowLayoutPanel.Location = new Point(0, 0);
            header_FlowLayoutPanel.Name = "header_FlowLayoutPanel";
            header_FlowLayoutPanel.Size = new Size(800, 31);
            header_FlowLayoutPanel.TabIndex = 0;
            // 
            // playlistName_Label
            // 
            playlistName_Label.AutoSize = true;
            playlistName_Label.Dock = DockStyle.Fill;
            playlistName_Label.Location = new Point(3, 0);
            playlistName_Label.Name = "playlistName_Label";
            playlistName_Label.Size = new Size(82, 29);
            playlistName_Label.TabIndex = 0;
            playlistName_Label.Text = "Playlist Name:";
            playlistName_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // playlistName_TextBox
            // 
            playlistName_TextBox.Location = new Point(91, 3);
            playlistName_TextBox.Name = "playlistName_TextBox";
            playlistName_TextBox.Size = new Size(259, 23);
            playlistName_TextBox.TabIndex = 1;
            playlistName_TextBox.TextChanged += PlaylistNameChanged;
            // 
            // lower_SplitContainer
            // 
            lower_SplitContainer.Dock = DockStyle.Fill;
            lower_SplitContainer.FixedPanel = FixedPanel.Panel2;
            lower_SplitContainer.IsSplitterFixed = true;
            lower_SplitContainer.Location = new Point(0, 0);
            lower_SplitContainer.Name = "lower_SplitContainer";
            lower_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // lower_SplitContainer.Panel1
            // 
            lower_SplitContainer.Panel1.Controls.Add(viewers_SplitContainer);
            // 
            // lower_SplitContainer.Panel2
            // 
            lower_SplitContainer.Panel2.Controls.Add(buttons_FlowLayoutPanel);
            lower_SplitContainer.Size = new Size(800, 415);
            lower_SplitContainer.SplitterDistance = 379;
            lower_SplitContainer.TabIndex = 2;
            // 
            // buttons_FlowLayoutPanel
            // 
            buttons_FlowLayoutPanel.Controls.Add(ok_Button);
            buttons_FlowLayoutPanel.Dock = DockStyle.Fill;
            buttons_FlowLayoutPanel.FlowDirection = FlowDirection.RightToLeft;
            buttons_FlowLayoutPanel.Location = new Point(0, 0);
            buttons_FlowLayoutPanel.Name = "buttons_FlowLayoutPanel";
            buttons_FlowLayoutPanel.Size = new Size(800, 32);
            buttons_FlowLayoutPanel.TabIndex = 0;
            // 
            // ok_Button
            // 
            ok_Button.Location = new Point(722, 3);
            ok_Button.Name = "ok_Button";
            ok_Button.Size = new Size(75, 23);
            ok_Button.TabIndex = 0;
            ok_Button.Text = "OK";
            ok_Button.UseVisualStyleBackColor = true;
            ok_Button.Click += OkClick;
            // 
            // relativePath_Label
            // 
            relativePath_Label.AutoSize = true;
            relativePath_Label.Dock = DockStyle.Fill;
            relativePath_Label.Location = new Point(356, 0);
            relativePath_Label.Name = "relativePath_Label";
            relativePath_Label.Size = new Size(78, 29);
            relativePath_Label.TabIndex = 2;
            relativePath_Label.Text = "Relative Path:";
            relativePath_Label.TextAlign = ContentAlignment.MiddleRight;
            // 
            // relativePath_TextBox
            // 
            relativePath_TextBox.Location = new Point(440, 3);
            relativePath_TextBox.Name = "relativePath_TextBox";
            relativePath_TextBox.Size = new Size(249, 23);
            relativePath_TextBox.TabIndex = 3;
            // 
            // ManualplaylistForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(outer_SplitContainer);
            Name = "ManualplaylistForm";
            Text = "Manual Playlist Editor";
            viewers_SplitContainer.Panel1.ResumeLayout(false);
            viewers_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)viewers_SplitContainer).EndInit();
            viewers_SplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)playlist_DataGridView).EndInit();
            outer_SplitContainer.Panel1.ResumeLayout(false);
            outer_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).EndInit();
            outer_SplitContainer.ResumeLayout(false);
            header_FlowLayoutPanel.ResumeLayout(false);
            header_FlowLayoutPanel.PerformLayout();
            lower_SplitContainer.Panel1.ResumeLayout(false);
            lower_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lower_SplitContainer).EndInit();
            lower_SplitContainer.ResumeLayout(false);
            buttons_FlowLayoutPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer viewers_SplitContainer;
        private DataGridView playlist_DataGridView;
        private TreeView library_TreeView;
        private SplitContainer outer_SplitContainer;
        private SplitContainer lower_SplitContainer;
        private FlowLayoutPanel buttons_FlowLayoutPanel;
        private FlowLayoutPanel header_FlowLayoutPanel;
        private Button ok_Button;
        private Label playlistName_Label;
        private TextBox playlistName_TextBox;
        private Label relativePath_Label;
        private TextBox relativePath_TextBox;
    }
}