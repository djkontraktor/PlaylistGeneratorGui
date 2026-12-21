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
            name_FlowLayoutPanel = new FlowLayoutPanel();
            name_Label = new Label();
            name_TextBox = new TextBox();
            filterExpression_TextBox = new TextBox();
            buttons_FlowLayoutPanel = new FlowLayoutPanel();
            ok_Button = new Button();
            status_Label = new Label();
            filterCount_Label = new Label();
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).BeginInit();
            outer_SplitContainer.Panel1.SuspendLayout();
            outer_SplitContainer.Panel2.SuspendLayout();
            outer_SplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inner_SplitContainer).BeginInit();
            inner_SplitContainer.Panel1.SuspendLayout();
            inner_SplitContainer.Panel2.SuspendLayout();
            inner_SplitContainer.SuspendLayout();
            name_FlowLayoutPanel.SuspendLayout();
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
            inner_SplitContainer.Panel1.Controls.Add(name_FlowLayoutPanel);
            // 
            // inner_SplitContainer.Panel2
            // 
            inner_SplitContainer.Panel2.Controls.Add(filterExpression_TextBox);
            inner_SplitContainer.Size = new Size(434, 218);
            inner_SplitContainer.SplitterDistance = 35;
            inner_SplitContainer.TabIndex = 0;
            // 
            // name_FlowLayoutPanel
            // 
            name_FlowLayoutPanel.Controls.Add(name_Label);
            name_FlowLayoutPanel.Controls.Add(name_TextBox);
            name_FlowLayoutPanel.Dock = DockStyle.Fill;
            name_FlowLayoutPanel.Location = new Point(0, 0);
            name_FlowLayoutPanel.Name = "name_FlowLayoutPanel";
            name_FlowLayoutPanel.Size = new Size(434, 35);
            name_FlowLayoutPanel.TabIndex = 0;
            // 
            // name_Label
            // 
            name_Label.AutoSize = true;
            name_Label.Dock = DockStyle.Fill;
            name_Label.Location = new Point(3, 0);
            name_Label.Name = "name_Label";
            name_Label.Size = new Size(82, 15);
            name_Label.TabIndex = 0;
            name_Label.Text = "Playlist Name:";
            name_Label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // name_TextBox
            // 
            name_TextBox.Dock = DockStyle.Fill;
            name_TextBox.Location = new Point(91, 3);
            name_TextBox.Name = "name_TextBox";
            name_TextBox.Size = new Size(337, 23);
            name_TextBox.TabIndex = 1;
            name_TextBox.TextChanged += PlaylistNameChanged;
            // 
            // filterExpression_TextBox
            // 
            filterExpression_TextBox.Dock = DockStyle.Fill;
            filterExpression_TextBox.Location = new Point(0, 0);
            filterExpression_TextBox.Multiline = true;
            filterExpression_TextBox.Name = "filterExpression_TextBox";
            filterExpression_TextBox.ScrollBars = ScrollBars.Vertical;
            filterExpression_TextBox.Size = new Size(434, 179);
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
            // status_Label
            // 
            status_Label.AutoSize = true;
            status_Label.Location = new Point(178, 0);
            status_Label.Name = "status_Label";
            status_Label.Size = new Size(39, 15);
            status_Label.TabIndex = 1;
            status_Label.Text = "Status";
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
            name_FlowLayoutPanel.ResumeLayout(false);
            name_FlowLayoutPanel.PerformLayout();
            buttons_FlowLayoutPanel.ResumeLayout(false);
            buttons_FlowLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer outer_SplitContainer;
        private FlowLayoutPanel buttons_FlowLayoutPanel;
        private Button ok_Button;
        private SplitContainer inner_SplitContainer;
        private FlowLayoutPanel name_FlowLayoutPanel;
        private Label name_Label;
        private TextBox name_TextBox;
        private TextBox filterExpression_TextBox;
        private Label status_Label;
        private Label filterCount_Label;
    }
}