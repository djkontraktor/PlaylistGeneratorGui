using PlaylistGenerator;

namespace PlaylistGeneratorGui
{
    public partial class MainForm : Form
    {
        private PlaylistCollection mAllPlaylists = new PlaylistCollection(new List<Autoplaylist>(), new List<Manualplaylist>());
        private string mPlaylistOutputPath;
        private string mLocalMusicRootPath;
        private string mServerUri;
        private bool mUnix = true;

        public MainForm()
        {
            InitializeComponent();

            ConfigureGrid(autoPlaylists_DataGridView);
            ConfigureGrid(manualPlaylists_DataGridView);
        }

        #region Control Callbacks

        #region Autoplaylists

        private void AddAutoplaylist_Click(object sender, EventArgs e)
        {
            mAllPlaylists.Autoplaylists.Add(new Autoplaylist("New Autoplaylist", "", ""));
        }

        private void RemoveAutoplaylist_Click(object sender, EventArgs e)
        {
            Autoplaylist selected = GetSelectedAutoplaylist();

            if (selected != null)
            {
                mAllPlaylists.Autoplaylists.Remove(selected);
            }
        }

        private void EditAutoplaylist_Click(object sender, EventArgs e)
        {
            Autoplaylist selected = GetSelectedAutoplaylist();

            if (selected != null)
            {
                AutoplaylistForm editor = new AutoplaylistForm(selected);
                editor.ShowDialog();
            }
        }

        #endregion

        #region Manualplaylists

        private void AddManualplaylist_Click(object sender, EventArgs e)
        {
            mAllPlaylists.Manualplaylists.Add(new Manualplaylist("New Manual Playlist", new List<string>(), ""));
        }

        private void RemoveManualplaylist_Click(object sender, EventArgs e)
        {
            Manualplaylist selected = GetSelectedManualplaylist();

            if (selected != null)
            {
                mAllPlaylists.Manualplaylists.Remove(selected);
            }
        }

        private void EditManualplaylist_Click(object sender, EventArgs e)
        {
            Manualplaylist selected = GetSelectedManualplaylist();

            if (selected != null)
            {
                ManualplaylistForm editor = new ManualplaylistForm(selected);
                editor.ShowDialog();
            }
        }

        #endregion

        #region XML File

        private async void ImportXml_Click(object sender, EventArgs e)
        {
            string xmlPath = PromptXmlFileSelect();

            if (!string.IsNullOrWhiteSpace(xmlPath))
            {
                mAllPlaylists = await XmlReader.Parse(xmlPath, "**YOURROOT**", "**YOURSAVEPATH**");

                autoPlaylists_DataGridView.DataSource = null;
                manualPlaylists_DataGridView.DataSource = null;

                autoPlaylists_DataGridView.DataSource = mAllPlaylists.Autoplaylists;
                manualPlaylists_DataGridView.DataSource = mAllPlaylists.Manualplaylists;
            }
        }

        private void ExportXml_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region Generate

        private void GeneratePlaylists_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region Program Options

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
