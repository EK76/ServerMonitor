namespace ServerMonitor
{
    partial class FormLogs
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
            buttonClose = new Button();
            listBoxLogs = new ListBox();
            SuspendLayout();
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(500, 525);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 0;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // listBoxLogs
            // 
            listBoxLogs.FormattingEnabled = true;
            listBoxLogs.Location = new Point(1, 1);
            listBoxLogs.Name = "listBoxLogs";
            listBoxLogs.SelectionMode = SelectionMode.None;
            listBoxLogs.Size = new Size(580, 514);
            listBoxLogs.TabIndex = 1;
            // 
            // FormLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 551);
            Controls.Add(listBoxLogs);
            Controls.Add(buttonClose);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogs";
            ShowIcon = false;
            Text = "Server Monitor";
            Load += Logs_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button buttonClose;
        private ListBox listBoxLogs;
    }
}