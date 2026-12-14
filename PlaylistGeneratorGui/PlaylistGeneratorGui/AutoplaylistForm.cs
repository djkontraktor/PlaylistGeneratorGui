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

        public AutoplaylistForm(Autoplaylist playlist)
        {
            InitializeComponent();
            mPlaylist = playlist;
            PopulateControls();
        }

        private void FilterExpressionTextChanged(object sender, EventArgs e)
        {
            string filterExpression = filterExpression_TextBox.Text.Trim();
            mFilterOk = LintFilterExpression(filterExpression);
        }

        private void PopulateControls()
        {
            name_TextBox.Text = mPlaylist.Name;
            string filterExpression = mPlaylist.FilterExpression;
            filterExpression_TextBox.Text = filterExpression;
            mFilterOk = LintFilterExpression(filterExpression);
            mNameOk = !string.IsNullOrWhiteSpace(name_TextBox.Text.Trim());
        }

        private bool LintFilterExpression(string filterExpression)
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
            }

            status_Label.Text = message;
            ok_Button.Enabled = valid && mNameOk;

            return valid;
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
            mPlaylist.FilterExpression = filterExpression_TextBox.Text.Trim();
            this.Close();
        }
    }
}
