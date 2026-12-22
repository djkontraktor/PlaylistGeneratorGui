using PlaylistGenerator;

namespace PlaylistGeneratorGui
{
    public partial class AutoplaylistForm : Form
    {
        public Autoplaylist Playlist
        {
            get
            {
                return mPlaylist;
            }
        }

        private Autoplaylist mPlaylist;
        private bool mFilterOk = false;
        private bool mNameOk = false;
        private int mFilteredTrackCount = 0;

        public AutoplaylistForm(Autoplaylist playlist)
        {
            InitializeComponent();
            mPlaylist = playlist;
            PopulateControls();
        }

        private void FilterExpressionTextChanged(object sender, EventArgs e)
        {
            string filterExpression = filterExpression_TextBox.Text.Trim();
            LintFilterExpression(filterExpression);

            if (mFilterOk)
            {
                EnumerateFilterExpression(filterExpression);
            }
        }

        private void PopulateControls()
        {
            name_TextBox.Text = mPlaylist.Name;
            relativePath_TextBox.Text = mPlaylist.RelativePath;
            string filterExpression = mPlaylist.FilterExpression;
            filterExpression_TextBox.Text = filterExpression;
            LintFilterExpression(filterExpression);

            if (mFilterOk)
            {
                EnumerateFilterExpression(filterExpression);
            }

            mNameOk = !string.IsNullOrWhiteSpace(name_TextBox.Text.Trim());
        }

        private void LintFilterExpression(string filterExpression)
        {
            ArgumentNullException.ThrowIfNull(filterExpression);
            bool valid = false;

            QueryParser parser = new QueryParser(filterExpression);

            string message = "Filter expression is valid.";

            try
            {
                Node node = parser.Parse();
                valid = true;
            }
            catch (Exception ex)
            {
                message = "Error: " + ex.Message;
                filterCount_Label.Text = string.Empty;
            }

            status_Label.Text = message;
            ok_Button.Enabled = valid && mNameOk;

            mFilterOk = valid;
        }

        private void EnumerateFilterExpression(string filterExpression)
        {
            try
            {
                Node expression = new QueryParser(filterExpression).Parse();

                mFilteredTrackCount = LibraryCacher.CachedLibrary
                            .Where(t => expression.Evaluate(t))
                            .Count();

                filterCount_Label.Text = $"Number of Tracks Selected: {mFilteredTrackCount}";
            }
            catch (Exception ex)
            {
                mFilteredTrackCount = 0;
                filterCount_Label.Text = $"Tag error: {ex.Message}";
            }
        }

        private void PlaylistNameChanged(object sender, EventArgs e)
        {
            string playlistName = name_TextBox.Text.Trim();
            mNameOk = !string.IsNullOrWhiteSpace(playlistName);
            ok_Button.Enabled = mNameOk && mFilterOk;
        }

        private void OkClick(object sender, EventArgs e)
        {
            mPlaylist.Name = name_TextBox.Text.Trim();
            mPlaylist.RelativePath = Path.Combine(relativePath_TextBox.Text.Trim());
            mPlaylist.FilterExpression = filterExpression_TextBox.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
