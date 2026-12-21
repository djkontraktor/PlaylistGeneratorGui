using PlaylistGenerator;

namespace PlaylistGeneratorGui
{
    public partial class MainForm : Form
    {

        #region Private Properties

        private PlaylistCollection mAllPlaylists = new PlaylistCollection(new List<Autoplaylist>(), new List<Manualplaylist>());
        private string mPlaylistXmlPath;
        private string mPlaylistOutputPath;
        private string mLocalMusicRootPath;
        private string mServerUri;
        private bool mUnix = true;
        private DateTime mLastScan = DateTime.MinValue;

        #endregion

        #region Form Lifecycle

        public MainForm()
        {
            InitializeComponent();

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

            ConfigureGrid(autoPlaylists_DataGridView);
            ConfigureGrid(manualPlaylists_DataGridView);
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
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

        #region Autoplaylists

        private void AddAutoplaylist_Click(object sender, EventArgs e)
        {
            mAllPlaylists.Autoplaylists.Add(new Autoplaylist("New Autoplaylist", "", ""));
            autoPlaylists_DataGridView.Invalidate();
        }

        private void RemoveAutoplaylist_Click(object sender, EventArgs e)
        {
            Autoplaylist selected = GetSelectedAutoplaylist();

            if (selected != null)
            {
                mAllPlaylists.Autoplaylists.Remove(selected);
                autoPlaylists_DataGridView.Invalidate();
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
                        autoPlaylists_DataGridView.Invalidate();
                    }
                }
            }
        }

        #endregion

        #region Manualplaylists

        private void AddManualplaylist_Click(object sender, EventArgs e)
        {
            mAllPlaylists.Manualplaylists.Add(new Manualplaylist("New Manual Playlist", new List<string>(), ""));
            manualPlaylists_DataGridView.Invalidate();
        }

        private void RemoveManualplaylist_Click(object sender, EventArgs e)
        {
            Manualplaylist selected = GetSelectedManualplaylist();

            if (selected != null)
            {
                mAllPlaylists.Manualplaylists.Remove(selected);
                manualPlaylists_DataGridView.Invalidate();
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
                        manualPlaylists_DataGridView.Invalidate();
                    }
                }
            }
        }

        #endregion

        #region XML File

        private void ImportXml_Click(object sender, EventArgs e)
        {
            string xmlPath = PromptXmlFileSelect();

            if (!string.IsNullOrWhiteSpace(xmlPath))
            {
                LoadPlaylistXml(xmlPath);
            }
        }

        private void ExportXml_Click(object sender, EventArgs e)
        {
            string xmlPath = SelectXmlSavePath();

            if (!string.IsNullOrWhiteSpace(xmlPath))
            {
                SavePlaylistXml(xmlPath);
            }
        }

        #endregion

        #region Generate

        private void GeneratePlaylists_Click(object sender, EventArgs e)
        {
            ProgramOptions options = new ProgramOptions();

            options.PlaylistXmlPath = mPlaylistXmlPath;
            options.PlaylistSavePath = playlistOutputPath_TextBox.Text.Trim();
            options.LocalMusicRootPath = musicRoot_TextBox.Text.Trim();
            options.ServerUri = serverUri_TextBox.Text.Trim();
            options.UseUnixFormat = unixFormat_CheckBox.Checked;

            PlaylistWriter.WritePlaylistCollection(options, mAllPlaylists, LibraryCacher.CachedLibrary);
        }

        #endregion

        #region Program Options

        private void ScanLibrary_Click(object sender, EventArgs e)
        {
            LibraryScanner scanner = new LibraryScanner(mLocalMusicRootPath);
            scanner.Scan();
            LibraryCacher.UpdateSavedCache();
            mLastScan = DateTime.Now;
            UpdateScanTime();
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
            }
        }

        private void ChooseMusicRootPath_Click(object sender, EventArgs e)
        {
            string rootPath = PromptSelectDirectory("Choose your Music Library Root Path");

            if (Directory.Exists(rootPath))
            {
                mLocalMusicRootPath = rootPath;
                musicRoot_TextBox.Text = mLocalMusicRootPath;
            }

            scan_Button.Enabled = Directory.Exists(mLocalMusicRootPath);
        }

        private void ServerTextChanged(object sender, EventArgs e)
        {
            mServerUri = serverUri_TextBox.Text.Trim();
        }

        private void UseUnix_Changed(object sender, EventArgs e)
        {
            mUnix = unixFormat_CheckBox.Checked;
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

        #endregion

        #region Private Members

        private void LoadPlaylistXml(string xmlPath)
        {
            mPlaylistXmlPath = xmlPath;
            mAllPlaylists = PlaylistXmlReader.Parse(xmlPath, "**YOURSAVEPATH**");

            autoPlaylists_DataGridView.DataSource = null;
            manualPlaylists_DataGridView.DataSource = null;

            autoPlaylists_DataGridView.DataSource = mAllPlaylists.Autoplaylists;
            manualPlaylists_DataGridView.DataSource = mAllPlaylists.Manualplaylists;
        }

        private void SavePlaylistXml(string xmlPath)
        {
            PlaylistXmlWriter.Write(xmlPath, mLocalMusicRootPath, mAllPlaylists);
        }

        private Autoplaylist GetSelectedAutoplaylist()
        {
            return autoPlaylists_DataGridView.CurrentRow?.DataBoundItem as Autoplaylist;
        }

        private Manualplaylist GetSelectedManualplaylist()
        {
            return manualPlaylists_DataGridView.CurrentRow?.DataBoundItem as Manualplaylist;
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
        }

        #endregion
        
    }
}
