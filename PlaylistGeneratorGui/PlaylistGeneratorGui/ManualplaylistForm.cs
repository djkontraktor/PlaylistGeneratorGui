using PlaylistGenerator;

namespace PlaylistGeneratorGui
{
    public partial class ManualplaylistForm : Form
    {
        private Manualplaylist mPlaylist;

        public ManualplaylistForm(Manualplaylist playlist)
        {
            InitializeComponent();
            mPlaylist = playlist;
        }
    }
}
