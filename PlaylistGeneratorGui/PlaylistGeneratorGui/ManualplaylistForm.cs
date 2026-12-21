using PlaylistGenerator;

namespace PlaylistGeneratorGui
{
    public partial class ManualplaylistForm : Form
    {

        public Manualplaylist Playlist
        {
            get
            {
                return mPlaylist;
            }
        }

        private Manualplaylist mPlaylist;
        private Track mSelectedTrack;
        private string mLocalMusicRoot;
        private int mDragRowIndex = -1;

        public ManualplaylistForm(Manualplaylist playlist, string localMusicRoot)
        {
            InitializeComponent();

            playlist_DataGridView.Columns.Add("index", "#");
            playlist_DataGridView.Columns.Add("track", "Track");
            playlist_DataGridView.Columns.Add("artist", "Artist");
            playlist_DataGridView.Columns.Add("album", "Album");
            playlist_DataGridView.Columns.Add("path", "path");

            foreach (DataGridViewColumn col in playlist_DataGridView.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            playlist_DataGridView.Columns["index"].SortMode = DataGridViewColumnSortMode.Programmatic;
            playlist_DataGridView.Columns["path"].Visible = false;

            mPlaylist = playlist;
            mLocalMusicRoot = localMusicRoot;
            playlistName_TextBox.Text = playlist.Name;
            relativePath_TextBox.Text = playlist.RelativePath;
            PopulateControls();
        }

        #region Control Callbacks

        private void PlaylistNameChanged(object sender, EventArgs e)
        {
            ok_Button.Enabled = !string.IsNullOrWhiteSpace(playlistName_TextBox.Text.Trim());
        }

        private void SelectedTrack_Changed(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is Track track)
            {
                mSelectedTrack = track;
            }
            else
            {
                mSelectedTrack = null;
            }
        }

        private void TreeView_DoubleClickTrack(object sender, TreeNodeMouseClickEventArgs e)
        {
            // Only process track nodes.
            if (e.Node.Tag is not Track track)
            {
                return;
            }

            // Append track to the end of the DataGridView.
            int rowIndex = playlist_DataGridView.Rows.Add();

            DataGridViewRow row = playlist_DataGridView.Rows[rowIndex];

            row.Cells["index"].Value = rowIndex + 1;
            row.Cells["track"].Value = track.Title;
            row.Cells["artist"].Value = track.Artist;
            row.Cells["album"].Value = track.Album;
            row.Cells["path"].Value = track.Path;

            // Keep a reference to the original Track.
            row.Tag = track;

            RenumberPlaylist();
        }

        private void PlaylistSelect_MouseDown(object sender, MouseEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            DataGridView.HitTestInfo hit = dgv.HitTest(e.X, e.Y);
            mDragRowIndex = hit.RowIndex;
        }

        private void PlaylistSelect_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || mDragRowIndex < 0)
            {
                return;
            }

            DataGridView dgv = (DataGridView)sender;

            dgv.DoDragDrop(dgv.Rows[mDragRowIndex], DragDropEffects.Move);

            mDragRowIndex = -1;
        }

        private void PlaylistView_DragOver(object sender, DragEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            e.Effect = e.Data?.GetDataPresent(typeof(DataGridViewRow)) == true ? DragDropEffects.Move : DragDropEffects.None;
        }

        private void PlaylistView_DragDrop(object sender, DragEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;

            if (e.Data?.GetData(typeof(DataGridViewRow)) is not DataGridViewRow row)
            {
                return;
            }

            Point clientPoint = dgv.PointToClient(new Point(e.X, e.Y));

            int targetIndex = dgv.HitTest(clientPoint.X, clientPoint.Y).RowIndex;

            if (targetIndex < 0)
            {
                return;
            }

            int sourceIndex = row.Index;

            if (sourceIndex == targetIndex)
            {
                return;
            }

            dgv.Rows.RemoveAt(sourceIndex);

            if (targetIndex > sourceIndex)
            {
                targetIndex--;
            }

            dgv.Rows.Insert(targetIndex, row);

            dgv.ClearSelection();
            row.Selected = true;
            dgv.CurrentCell = row.Cells[0];
            RenumberPlaylist();
        }

        private void PlaylistView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete)
            {
                return;
            }

            DataGridView dgv = (DataGridView)sender;

            if (dgv.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgv.SelectedRows[0];

            if (!row.IsNewRow)
            {
                dgv.Rows.Remove(row);
                RenumberPlaylist();
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void OkClick(object sender, EventArgs e)
        {
            mPlaylist.Name = playlistName_TextBox.Text.Trim();
            mPlaylist.RelativePath = Path.Combine(relativePath_TextBox.Text.Trim());
            mPlaylist.Tracklist.Clear();

            foreach (DataGridViewRow row in playlist_DataGridView.Rows)
            {
                string path = row.Cells["path"].Value.ToString();
                mPlaylist.Tracklist.Add(path);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        #endregion

        #region Private Members

        private void PopulateControls()
        {
            UpdateLibraryViewer();
            UpdatePlaylistViewer();
        }

        private void UpdatePlaylistViewer()
        {
            playlist_DataGridView.Rows.Clear();
            int i = 1;

            foreach (string path in mPlaylist.Tracklist)
            {
                string realPath = path.Replace("**YOURROOT**", mLocalMusicRoot);

                if (!File.Exists(realPath))
                {
                    throw new FileNotFoundException("Track not found on disk: " + realPath);
                }

                Track? track = LibraryCacher.FindTrack(realPath);

                if (track != null)
                {
                    playlist_DataGridView.Rows.Add(i, track.Title, track.Artist, track.Album, track.Path);
                    i++;
                }
            }

            playlist_DataGridView.Sort(playlist_DataGridView.Columns["index"], System.ComponentModel.ListSortDirection.Ascending);

            playlist_DataGridView.Update();
        }

        private void RenumberPlaylist()
        {
            int number = 1;

            foreach (DataGridViewRow row in playlist_DataGridView.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells["index"].Value = number++;
                }
            }
        }

        private void UpdateLibraryViewer()
        {
            library_TreeView.BeginUpdate();

            try
            {
                library_TreeView.Nodes.Clear();

                IOrderedEnumerable<IGrouping<string, Track>> artists = LibraryCacher.CachedLibrary
                    .GroupBy(t => t.Artist)
                    .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase);

                foreach (IGrouping<string, Track> artist in artists)
                {
                    TreeNode artistNode = new TreeNode(artist.Key);

                    IOrderedEnumerable<IGrouping<string, Track>> albums = artist
                        .GroupBy(t => t.Album)
                        .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase);

                    foreach (IGrouping<string, Track> album in albums)
                    {
                        TreeNode albumNode = new TreeNode(album.Key);

                        IOrderedEnumerable<Track> sortedTracks = album.OrderBy(t => t.TrackNumber);

                        foreach (Track track in sortedTracks)
                        {
                            TreeNode trackNode = new TreeNode($"{track.TrackNumber}. {track.Title}")
                            {
                                Tag = track,
                            };

                            albumNode.Nodes.Add(trackNode);
                        }

                        artistNode.Nodes.Add(albumNode);
                    }

                    library_TreeView.Nodes.Add(artistNode);
                }
            }
            finally
            {
                library_TreeView.EndUpdate();
            }
        }

        #endregion

    }
}
