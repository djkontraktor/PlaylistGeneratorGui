namespace PlaylistGeneratorGui
{
    partial class AutoplaylistForm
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
            outer_SplitContainer = new SplitContainer();
            inner_SplitContainer = new SplitContainer();
            header_TableLayoutPanel = new TableLayoutPanel();
            relativePath_TextBox = new TextBox();
            relativePath_Label = new Label();
            name_TextBox = new TextBox();
            name_Label = new Label();
            filterExpression_TextBox = new TextBox();
            buttons_FlowLayoutPanel = new FlowLayoutPanel();
            ok_Button = new Button();
            filterCount_Label = new Label();
            status_Label = new Label();
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).BeginInit();
            outer_SplitContainer.Panel1.SuspendLayout();
            outer_SplitContainer.Panel2.SuspendLayout();
            outer_SplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inner_SplitContainer).BeginInit();
            inner_SplitContainer.Panel1.SuspendLayout();
            inner_SplitContainer.Panel2.SuspendLayout();
            inner_SplitContainer.SuspendLayout();
            header_TableLayoutPanel.SuspendLayout();
            buttons_FlowLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // outer_SplitContainer
            // 
            outer_SplitContainer.Dock = DockStyle.Fill;
            outer_SplitContainer.FixedPanel = FixedPanel.Panel2;
            outer_SplitContainer.IsSplitterFixed = true;
            outer_SplitContainer.Location = new Point(0, 0);
            outer_SplitContainer.Name = "outer_SplitContainer";
            outer_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // outer_SplitContainer.Panel1
            // 
            outer_SplitContainer.Panel1.Controls.Add(inner_SplitContainer);
            // 
            // outer_SplitContainer.Panel2
            // 
            outer_SplitContainer.Panel2.Controls.Add(buttons_FlowLayoutPanel);
            outer_SplitContainer.Size = new Size(434, 254);
            outer_SplitContainer.SplitterDistance = 218;
            outer_SplitContainer.TabIndex = 0;
            // 
            // inner_SplitContainer
            // 
            inner_SplitContainer.Dock = DockStyle.Fill;
            inner_SplitContainer.Location = new Point(0, 0);
            inner_SplitContainer.Name = "inner_SplitContainer";
            inner_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // inner_SplitContainer.Panel1
            // 
            inner_SplitContainer.Panel1.Controls.Add(header_TableLayoutPanel);
            // 
            // inner_SplitContainer.Panel2
            // 
            inner_SplitContainer.Panel2.Controls.Add(filterExpression_TextBox);
            inner_SplitContainer.Size = new Size(434, 218);
            inner_SplitContainer.SplitterDistance = 69;
            inner_SplitContainer.TabIndex = 0;
            // 
            // header_TableLayoutPanel
            // 
            header_TableLayoutPanel.ColumnCount = 2;
            header_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.2718887F));
            header_TableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76.72811F));
            header_TableLayoutPanel.Controls.Add(relativePath_TextBox, 1, 1);
            header_TableLayoutPanel.Controls.Add(relativePath_Label, 0, 1);
            header_TableLayoutPanel.Controls.Add(name_TextBox, 1, 0);
            header_TableLayoutPanel.Controls.Add(name_Label, 0, 0);
            header_TableLayoutPanel.Dock = DockStyle.Fill;
            header_TableLayoutPanel.Location = new Point(0, 0);
            header_TableLayoutPanel.Name = "header_TableLayoutPanel";
            header_TableLayoutPanel.RowCount = 2;
            header_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 47.826088F));
            header_TableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 52.173912F));
            header_TableLayoutPanel.Size = new Size(434, 69);
            header_TableLayoutPanel.TabIndex = 1;
            // 
            // relativePath_TextBox
            // 
            relativePath_TextBox.Dock = DockStyle.Fill;
            relativePath_TextBox.Location = new Point(104, 36);
            relativePath_TextBox.Name = "relativePath_TextBox";
            relativePath_TextBox.Size = new Size(327, 23);
            relativePath_TextBox.TabIndex = 3;
            // 
            // relativePath_Label
            // 
            relativePath_Label.AutoSize = true;
            relativePath_Label.Dock = DockStyle.Fill;
            relativePath_Label.Location = new Point(3, 33);
            relativePath_Label.Name = "relativePath_Label";
            relativePath_Label.Size = new Size(95, 36);
            relativePath_Label.TabIndex = 2;
            relativePath_Label.Text = "Relative Path:";
            relativePath_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // name_TextBox
            // 
            name_TextBox.Dock = DockStyle.Fill;
            name_TextBox.Location = new Point(104, 3);
            name_TextBox.Name = "name_TextBox";
            name_TextBox.Size = new Size(327, 23);
            name_TextBox.TabIndex = 1;
            name_TextBox.TextChanged += PlaylistNameChanged;
            // 
            // name_Label
            // 
            name_Label.AutoSize = true;
            name_Label.Dock = DockStyle.Fill;
            name_Label.Location = new Point(3, 0);
            name_Label.Name = "name_Label";
            name_Label.Size = new Size(95, 33);
            name_Label.TabIndex = 0;
            name_Label.Text = "Playlist Name:";
            name_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // filterExpression_TextBox
            // 
            filterExpression_TextBox.Dock = DockStyle.Fill;
            filterExpression_TextBox.Location = new Point(0, 0);
            filterExpression_TextBox.Multiline = true;
            filterExpression_TextBox.Name = "filterExpression_TextBox";
            filterExpression_TextBox.ScrollBars = ScrollBars.Vertical;
            filterExpression_TextBox.Size = new Size(434, 145);
            filterExpression_TextBox.TabIndex = 0;
            filterExpression_TextBox.TextChanged += FilterExpressionTextChanged;
            // 
            // buttons_FlowLayoutPanel
            // 
            buttons_FlowLayoutPanel.Controls.Add(ok_Button);
            buttons_FlowLayoutPanel.Controls.Add(filterCount_Label);
            buttons_FlowLayoutPanel.Controls.Add(status_Label);
            buttons_FlowLayoutPanel.Dock = DockStyle.Fill;
            buttons_FlowLayoutPanel.FlowDirection = FlowDirection.RightToLeft;
            buttons_FlowLayoutPanel.Location = new Point(0, 0);
            buttons_FlowLayoutPanel.Name = "buttons_FlowLayoutPanel";
            buttons_FlowLayoutPanel.Size = new Size(434, 32);
            buttons_FlowLayoutPanel.TabIndex = 0;
            // 
            // ok_Button
            // 
            ok_Button.Location = new Point(389, 3);
            ok_Button.Name = "ok_Button";
            ok_Button.Size = new Size(42, 23);
            ok_Button.TabIndex = 0;
            ok_Button.Text = "OK";
            ok_Button.UseVisualStyleBackColor = true;
            ok_Button.Click += OkClick;
            // 
            // filterCount_Label
            // 
            filterCount_Label.AutoSize = true;
            filterCount_Label.Location = new Point(223, 0);
            filterCount_Label.Name = "filterCount_Label";
            filterCount_Label.Size = new Size(160, 15);
            filterCount_Label.TabIndex = 2;
            filterCount_Label.Text = "Number of Tracks Selected: 0";
            // 
            // status_Label
            // 
            status_Label.AutoSize = true;
            status_Label.Location = new Point(178, 0);
            status_Label.Name = "status_Label";
            status_Label.Size = new Size(39, 15);
            status_Label.TabIndex = 1;
            status_Label.Text = "Status";
            // 
            // AutoplaylistForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 254);
            Controls.Add(outer_SplitContainer);
            Name = "AutoplaylistForm";
            Text = "Autoplaylist Editor";
            outer_SplitContainer.Panel1.ResumeLayout(false);
            outer_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).EndInit();
            outer_SplitContainer.ResumeLayout(false);
            inner_SplitContainer.Panel1.ResumeLayout(false);
            inner_SplitContainer.Panel2.ResumeLayout(false);
            inner_SplitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)inner_SplitContainer).EndInit();
            inner_SplitContainer.ResumeLayout(false);
            header_TableLayoutPanel.ResumeLayout(false);
            header_TableLayoutPanel.PerformLayout();
            buttons_FlowLayoutPanel.ResumeLayout(false);
            buttons_FlowLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer outer_SplitContainer;
        private FlowLayoutPanel buttons_FlowLayoutPanel;
        private Button ok_Button;
        private SplitContainer inner_SplitContainer;
        private Label name_Label;
        private TextBox name_TextBox;
        private TextBox filterExpression_TextBox;
        private Label status_Label;
        private Label filterCount_Label;
        private Label relativePath_Label;
        private TextBox relativePath_TextBox;
        private TableLayoutPanel header_TableLayoutPanel;
    }
}