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
            listViewLogs = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            SuspendLayout();
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(649, 525);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 0;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // listViewLogs
            // 
            listViewLogs.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            listViewLogs.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listViewLogs.Location = new Point(2, 6);
            listViewLogs.Name = "listViewLogs";
            listViewLogs.Size = new Size(722, 513);
            listViewLogs.TabIndex = 2;
            listViewLogs.UseCompatibleStateImageBehavior = false;
            listViewLogs.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Log";
            columnHeader1.Width = 560;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Date";
            columnHeader2.Width = 157;
            // 
            // FormLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(726, 551);
            Controls.Add(listViewLogs);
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
        private ListView listViewLogs;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
    }
}