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
            splitContainer1 = new SplitContainer();
            playlist_DataGridView = new DataGridView();
            library_TreeView = new TreeView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)playlist_DataGridView).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(playlist_DataGridView);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(library_TreeView);
            splitContainer1.Size = new Size(800, 450);
            splitContainer1.SplitterDistance = 231;
            splitContainer1.TabIndex = 0;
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
            playlist_DataGridView.Size = new Size(800, 231);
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
            library_TreeView.Size = new Size(800, 215);
            library_TreeView.TabIndex = 0;
            library_TreeView.AfterSelect += SelectedTrack_Changed;
            library_TreeView.NodeMouseDoubleClick += TreeView_DoubleClickTrack;
            // 
            // ManualplaylistForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Name = "ManualplaylistForm";
            Text = "Manual Playlist Editor";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)playlist_DataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DataGridView playlist_DataGridView;
        private TreeView library_TreeView;
    }
}