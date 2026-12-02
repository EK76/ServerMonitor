namespace ServerMonitor
{
    partial class FormStorageLogs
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
            richTextBoxShowLog = new RichTextBox();
            buttonClose = new Button();
            trackBarTextSize = new TrackBar();
            labelTextSize = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBarTextSize).BeginInit();
            SuspendLayout();
            // 
            // richTextBoxShowLog
            // 
            richTextBoxShowLog.BackColor = SystemColors.Control;
            richTextBoxShowLog.BorderStyle = BorderStyle.None;
            richTextBoxShowLog.Location = new Point(2, 12);
            richTextBoxShowLog.Name = "richTextBoxShowLog";
            richTextBoxShowLog.ReadOnly = true;
            richTextBoxShowLog.Size = new Size(1023, 682);
            richTextBoxShowLog.TabIndex = 0;
            richTextBoxShowLog.Text = "";
            richTextBoxShowLog.TextChanged += this.richTextBoxShowLog_TextChanged;
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(950, 700);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 1;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // trackBarTextSize
            // 
            trackBarTextSize.Location = new Point(676, 700);
            trackBarTextSize.Maximum = 2;
            trackBarTextSize.Name = "trackBarTextSize";
            trackBarTextSize.Size = new Size(104, 45);
            trackBarTextSize.TabIndex = 2;
            trackBarTextSize.Scroll += this.trackBarTextSize_Scroll;
            trackBarTextSize.ValueChanged += trackBarTextSize_ValueChanged;
            trackBarTextSize.SizeChanged += trackBarTextSize_SizeChanged;
            // 
            // labelTextSize
            // 
            labelTextSize.AutoSize = true;
            labelTextSize.Location = new Point(569, 705);
            labelTextSize.Name = "labelTextSize";
            labelTextSize.Size = new Size(102, 15);
            labelTextSize.TabIndex = 3;
            labelTextSize.Text = "Text Size: Medium";
            // 
            // FormStorageLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1026, 727);
            Controls.Add(labelTextSize);
            Controls.Add(trackBarTextSize);
            Controls.Add(buttonClose);
            Controls.Add(richTextBoxShowLog);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormStorageLogs";
            ShowIcon = false;
            Text = "Server Monitor.";
            Load += FormStorageLogs_Load;
            ((System.ComponentModel.ISupportInitialize)trackBarTextSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBoxShowLog;
        private Button buttonClose;
        private TrackBar trackBarTextSize;
        private Label labelTextSize;
    }
}