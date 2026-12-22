using PlaylistGenerator;

namespace PlaylistGeneratorGui
{
    public partial class MainForm : Form
    {

        #region Private Properties

        private PlaylistCollection mAllPlaylists = new PlaylistCollection(new List<Autoplaylist>(), new List<Manualplaylist>());
        private UndoRedoManager<PlaylistCollection> mUndoHistory;
        private string mPlaylistXmlPath;
        private string mPlaylistOutputPath;
        private string mLocalMusicRootPath;
        private string mServerUri;
        private bool mUnix = true;
        private DateTime mLastScan = DateTime.MinValue;
        private List<DataGridView> mAllPlaylistGridViews = new List<DataGridView>();
        private bool mStaleBit;
        private bool mDataStale
        {
            get
            {
                return mStaleBit;
            }
            set
            {
                string staleChar = value ? "*" : string.Empty;
                this.Text = $"{staleChar}m3u8 Tool v0.1";
                mStaleBit = value;
            }
        }

        #endregion

        #region Form Lifecycle

        public MainForm()
        {
            InitializeComponent();

            mAllPlaylistGridViews = new List<DataGridView> { autoPlaylists_DataGridView, manualPlaylists_DataGridView };
            InitGridViews();

            this.FormClosing += MainForm_FormClosing;

            ProgramOptions options = AppData.Load(out bool _);

            mPlaylistXmlPath = options.PlaylistXmlPath;
            mPlaylistOutputPath = options.PlaylistSavePath;
            playlistOutputPath_TextBox.Text = mPlaylistOutputPath;
            mLocalMusicRootPath = options.LocalMusicRootPath;
            musicRoot_TextBox.Text = mLocalMusicRootPath;
            mServerUri = options.ServerUri;
            serverUri_TextBox.Text = mServerUri;
            mUnix = options.UseUnixFormat;
            unixFormat_CheckBox.Checked = mUnix;

            mLastScan = LibraryCacher.LoadLastSave();
            UpdateScanTime();

            if (File.Exists(mPlaylistXmlPath))
            {
                LoadPlaylistXml(mPlaylistXmlPath);
            }

            scan_Button.Enabled = Directory.Exists(mLocalMusicRootPath);

            mUndoHistory = new UndoRedoManager<PlaylistCollection>(collection => collection.DeepClone(), maxHistory: 100);

            mUndoHistory.SaveState(mAllPlaylists);

            UpdateUndoRedoEnableState();

            mDataStale = false;
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (mDataStale)
            {
                ConfirmClose(e);

                if (e.Cancel)
                {
                    return;
                }
            }

            ProgramOptions options = new ProgramOptions();

            options.PlaylistXmlPath = mPlaylistXmlPath;
            options.PlaylistSavePath = playlistOutputPath_TextBox.Text.Trim();
            options.LocalMusicRootPath = musicRoot_TextBox.Text.Trim();
            options.ServerUri = serverUri_TextBox.Text.Trim();
            options.UseUnixFormat = unixFormat_CheckBox.Checked;

            AppData.Save(options);
        }

        #endregion

        #region Control Callbacks

        #region Sorting

        private void AutoPlaylistsSortCompare(object sender, DataGridViewSortCompareEventArgs e)
        {
            string[] columns = { "subdirectory", "name" };

            foreach (string columnName in columns)
            {
                int columnIndex = autoPlaylists_DataGridView.Columns[columnName].Index;

                object value1 = autoPlaylists_DataGridView.Rows[e.RowIndex1].Cells[columnIndex].Value;
                object value2 = autoPlaylists_DataGridView.Rows[e.RowIndex2].Cells[columnIndex].Value;

                int result = Comparer<object>.Default.Compare(value1, value2);

                if (result != 0)
                {
                    e.SortResult = result;
                    e.Handled = true;
                    return;
                }
            }

            e.SortResult = 0;
            e.Handled = true;
        }

        private void ManualPlaylistsSortCompare(object sender, DataGridViewSortCompareEventArgs e)
        {
            string[] columns = { "subdirectory", "name" };

            foreach (string columnName in columns)
            {
                int columnIndex = manualPlaylists_DataGridView.Columns[columnName].Index;

                object value1 = manualPlaylists_DataGridView.Rows[e.RowIndex1].Cells[columnIndex].Value;
                object value2 = manualPlaylists_DataGridView.Rows[e.RowIndex2].Cells[columnIndex].Value;

                int result = Comparer<object>.Default.Compare(value1, value2);

                if (result != 0)
                {
                    e.SortResult = result;
                    e.Handled = true;
                    return;
                }
            }

            e.SortResult = 0;
            e.Handled = true;
        }

        #endregion

        #region Undo/Redo

        private void undo_MenuItem_Click(object sender, EventArgs e)
        {
            mAllPlaylists = mUndoHistory.Undo();
            UpdateGridViews();
            UpdateUndoRedoEnableState();
            mDataStale = true;
        }

        private void redo_MenuItem_Click(object sender, EventArgs e)
        {
            mAllPlaylists = mUndoHistory.Redo();
            UpdateGridViews();
            UpdateUndoRedoEnableState();
            mDataStale = true;
        }

        #endregion

        #region Autoplaylists

        private void AddAutoplaylist_Click(object sender, EventArgs e)
        {
            mAllPlaylists.Autoplaylists.Add(new Autoplaylist("New Autoplaylist", "", ""));
            mUndoHistory.SaveState(mAllPlaylists);
            UpdateUndoRedoEnableState();
            UpdateAutoplaylistGridView();
            mDataStale = true;
        }

        private void RemoveAutoplaylist_Click(object sender, EventArgs e)
        {
            Autoplaylist selected = GetSelectedAutoplaylist();

            if (selected != null)
            {
                mAllPlaylists.Autoplaylists.Remove(selected);
                mUndoHistory.SaveState(mAllPlaylists);
                UpdateUndoRedoEnableState();
                UpdateAutoplaylistGridView();
                mDataStale = true;
            }
        }

        private void EditAutoplaylist_Click(object sender, EventArgs e)
        {
            Autoplaylist selected = GetSelectedAutoplaylist();

            if (selected != null)
            {
                using (AutoplaylistForm editor = new AutoplaylistForm(selected))
                {
                    if (editor.ShowDialog().Equals(DialogResult.OK))
                    {
                        mAllPlaylists.Autoplaylists.Remove(selected);
                        mAllPlaylists.Autoplaylists.Add(editor.Playlist);
                        mUndoHistory.SaveState(mAllPlaylists);
                        UpdateUndoRedoEnableState();
                        UpdateAutoplaylistGridView();
                        mDataStale = true;
                    }
                }
            }
        }

        #endregion

        #region Manualplaylists

        private void AddManualplaylist_Click(object sender, EventArgs e)
        {
            mAllPlaylists.Manualplaylists.Add(new Manualplaylist("New Manual Playlist", new List<string>(), ""));
            mUndoHistory.SaveState(mAllPlaylists);
            UpdateUndoRedoEnableState();
            UpdateManualplaylistGridView();
            mDataStale = true;
        }

        private void RemoveManualplaylist_Click(object sender, EventArgs e)
        {
            Manualplaylist selected = GetSelectedManualplaylist();

            if (selected != null)
            {
                mAllPlaylists.Manualplaylists.Remove(selected);
                mUndoHistory.SaveState(mAllPlaylists);
                UpdateUndoRedoEnableState();
                UpdateManualplaylistGridView();
                mDataStale = true;
            }
        }

        private void EditManualplaylist_Click(object sender, EventArgs e)
        {
            Manualplaylist selected = GetSelectedManualplaylist();

            if (selected != null)
            {
                using (ManualplaylistForm editor = new ManualplaylistForm(selected, mLocalMusicRootPath))
                {
                    if (editor.ShowDialog().Equals(DialogResult.OK))
                    {
                        mAllPlaylists.Manualplaylists.Remove(selected);
                        mAllPlaylists.Manualplaylists.Add(editor.Playlist);
                        mUndoHistory.SaveState(mAllPlaylists);
                        UpdateUndoRedoEnableState();
                        UpdateManualplaylistGridView();
                        mDataStale = true;
                    }
                }
            }
        }

        #endregion

        #region XML File

        private void importPlaylists_MenuItem_Click(object sender, EventArgs e)
        {
            string xmlPath = PromptXmlFileSelect();

            if (!string.IsNullOrWhiteSpace(xmlPath))
            {
                LoadPlaylistXml(xmlPath);
                mUndoHistory.Clear();
                mDataStale = false;
            }
        }

        private void exportPlaylists_MenuItem_Click(object sender, EventArgs e)
        {
            string xmlPath = SelectXmlSavePath();

            if (!string.IsNullOrWhiteSpace(xmlPath))
            {
                SavePlaylistXml(xmlPath);
                mDataStale = false;
            }
        }

        #endregion

        #region Generate

        private async void generatePlaylists_MenuItem_Click(object sender, EventArgs e)
        {
            SetControlsBusyState(true);

            ProgramOptions options = new ProgramOptions();

            options.PlaylistXmlPath = mPlaylistXmlPath;
            options.PlaylistSavePath = playlistOutputPath_TextBox.Text.Trim();
            options.LocalMusicRootPath = musicRoot_TextBox.Text.Trim();
            options.ServerUri = serverUri_TextBox.Text.Trim();
            options.UseUnixFormat = unixFormat_CheckBox.Checked;

            await Task.Run(() => PlaylistWriter.WritePlaylistCollection(options, mAllPlaylists, LibraryCacher.CachedLibrary));

            SetControlsBusyState(false);
        }

        #endregion

        #region Program Options

        private async void ScanLibrary_Click(object sender, EventArgs e)
        {
            SetControlsBusyState(true);

            LibraryScanner scanner = new LibraryScanner(mLocalMusicRootPath);

            await Task.Run(() => scanner.Scan());
            await Task.Run(() => LibraryCacher.UpdateSavedCache());

            mLastScan = DateTime.Now;
            UpdateScanTime();

            SetControlsBusyState(false);
        }

        private void UpdateScanTime()
        {
            lastScan_Label.Text = $"Last Scan: {mLastScan.ToString()}";
        }

        private void ChoosePlaylistOutputPath_Click(object sender, EventArgs e)
        {
            string outPath = PromptSelectDirectory("Choose a Playlist Output Path");

            if (Directory.Exists(outPath))
            {
                mPlaylistOutputPath = outPath;
                playlistOutputPath_TextBox.Text = mPlaylistOutputPath;
                mDataStale = true;
            }
        }

        private void ChooseMusicRootPath_Click(object sender, EventArgs e)
        {
            string rootPath = PromptSelectDirectory("Choose your Music Library Root Path");

            if (Directory.Exists(rootPath))
            {
                mLocalMusicRootPath = rootPath;
                musicRoot_TextBox.Text = mLocalMusicRootPath;
                mDataStale = true;
            }

            scan_Button.Enabled = Directory.Exists(mLocalMusicRootPath);
        }

        private void ServerTextChanged(object sender, EventArgs e)
        {
            mServerUri = serverUri_TextBox.Text.Trim();
            mDataStale = true;
        }

        private void UseUnix_Changed(object sender, EventArgs e)
        {
            mUnix = unixFormat_CheckBox.Checked;
            mDataStale = true;
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #endregion

        #region Dialogs

        private static string PromptXmlFileSelect()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select XML File";
                dialog.Filter = "XML Files (*.xml)|*.xml";
                dialog.FilterIndex = 1;
                dialog.CheckFileExists = true;
                dialog.CheckPathExists = true;
                dialog.Multiselect = false;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return string.Empty;
                }

                string path = dialog.FileName;

                if (!System.IO.File.Exists(path) || !string.Equals(Path.GetExtension(path), ".xml", StringComparison.OrdinalIgnoreCase))
                {
                    return string.Empty;
                }

                return path;
            }
        }

        private static string SelectXmlSavePath()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Save XML File";
                dialog.Filter = "XML Files (*.xml)|*.xml";
                dialog.DefaultExt = "xml";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.CheckPathExists = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return string.Empty;
                }

                return Path.GetFullPath(dialog.FileName);
            }
        }

        public static string PromptSelectDirectory(string prompt, string initialPath = "")
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = prompt;
                dialog.ShowNewFolderButton = true;

                if (!string.IsNullOrWhiteSpace(initialPath) && Directory.Exists(initialPath))
                {
                    dialog.SelectedPath = initialPath;
                }

                if (dialog.ShowDialog() == DialogResult.OK && Directory.Exists(dialog.SelectedPath))
                {
                    return Path.GetFullPath(dialog.SelectedPath);
                }
            }

            return string.Empty;
        }

        private void ConfirmClose(FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(this,
                "You have unsaved changes. Are you sure you want to quit without saving?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        #endregion

        #region Private Members

        private void LoadPlaylistXml(string xmlPath)
        {
            mPlaylistXmlPath = xmlPath;
            mAllPlaylists = PlaylistXmlReader.Parse(xmlPath, "**YOURSAVEPATH**");

            UpdateGridViews();
        }

        private void SavePlaylistXml(string xmlPath)
        {
            PlaylistXmlWriter.Write(xmlPath, mLocalMusicRootPath, mAllPlaylists);
        }

        private Autoplaylist GetSelectedAutoplaylist()
        {
            return autoPlaylists_DataGridView.CurrentRow?.Tag as Autoplaylist;
        }

        private Manualplaylist GetSelectedManualplaylist()
        {
            return manualPlaylists_DataGridView.CurrentRow?.Tag as Manualplaylist;
        }

        private void InitGridViews()
        {
            autoPlaylists_DataGridView.Columns.Add("name", "Name");
            autoPlaylists_DataGridView.Columns.Add("filter", "Filter Expression");
            autoPlaylists_DataGridView.Columns.Add("subdirectory", "Subdirectory");

            manualPlaylists_DataGridView.Columns.Add("name", "Name");
            manualPlaylists_DataGridView.Columns.Add("count", "Track Count");
            manualPlaylists_DataGridView.Columns.Add("subdirectory", "Subdirectory");

            foreach (DataGridView dgv in mAllPlaylistGridViews)
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.RowHeadersVisible = false;
                dgv.ColumnHeadersVisible = true;
                dgv.AllowUserToResizeRows = false;
                dgv.Columns["name"].SortMode = DataGridViewColumnSortMode.Programmatic;
                dgv.Columns["subdirectory"].SortMode = DataGridViewColumnSortMode.Programmatic;

                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
        }

        private void UpdateGridViews()
        {
            UpdateAutoplaylistGridView();
            UpdateManualplaylistGridView();
        }

        private void UpdateAutoplaylistGridView()
        {
            autoPlaylists_DataGridView.Rows.Clear();

            foreach (Autoplaylist autoplaylist in mAllPlaylists.Autoplaylists)
            {
                int index = autoPlaylists_DataGridView.Rows.Add(autoplaylist.Name, autoplaylist.FilterExpression, autoplaylist.RelativePath);
                autoPlaylists_DataGridView.Rows[index].Tag = autoplaylist;
            }

            autoPlaylists_DataGridView.Sort(autoPlaylists_DataGridView.Columns["subdirectory"], System.ComponentModel.ListSortDirection.Ascending);

            autoPlaylists_DataGridView.Invalidate();
        }

        private void UpdateManualplaylistGridView()
        {
            manualPlaylists_DataGridView.Rows.Clear();

            foreach (Manualplaylist manualplaylist in mAllPlaylists.Manualplaylists)
            {
                int index = manualPlaylists_DataGridView.Rows.Add(manualplaylist.Name, manualplaylist.Tracklist.Count, manualplaylist.RelativePath);
                manualPlaylists_DataGridView.Rows[index].Tag = manualplaylist;
            }

            manualPlaylists_DataGridView.Sort(manualPlaylists_DataGridView.Columns["subdirectory"], System.ComponentModel.ListSortDirection.Ascending);

            manualPlaylists_DataGridView.Invalidate();
        }

        private void SetControlsBusyState(bool busy)
        {
            selectPlaylistOutputPath_Button.Enabled = !busy;
            selectMusicRootPath_Button.Enabled = !busy;
            importPlaylists_MenuItem.Enabled = !busy;
            exportPlaylists_MenuItem.Enabled = !busy;
            serverUri_TextBox.Enabled = !busy;
            unixFormat_CheckBox.Enabled = !busy;
            addAutoPlaylist_Button.Enabled = !busy;
            removeAutoPlaylist_Button.Enabled = !busy;
            editAutoPlaylist_Button.Enabled = !busy;
            addManualPlaylist_Button.Enabled = !busy;
            removeManualPlaylist_Button.Enabled = !busy;
            editManualPlaylist_Button.Enabled = !busy;
            scan_Button.Enabled = busy ? false : Directory.Exists(mLocalMusicRootPath);
        }

        private void UpdateUndoRedoEnableState()
        {
            undo_MenuItem.Enabled = mUndoHistory.CanUndo;
            redo_MenuItem.Enabled = mUndoHistory.CanRedo;
        }

        #endregion

    }
}
