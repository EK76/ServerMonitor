namespace ServerMonitor
{
    partial class FormTableManager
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
            buttonDelete = new Button();
            buttonClose = new Button();
            listBoxTables = new ListBox();
            labelNumbers = new Label();
            SuspendLayout();
            // 
            // buttonDelete
            // 
            buttonDelete.Enabled = false;
            buttonDelete.Location = new Point(164, 542);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 23);
            buttonDelete.TabIndex = 0;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(259, 542);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 1;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // listBoxTables
            // 
            listBoxTables.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBoxTables.FormattingEnabled = true;
            listBoxTables.Location = new Point(8, 12);
            listBoxTables.Name = "listBoxTables";
            listBoxTables.SelectionMode = SelectionMode.MultiExtended;
            listBoxTables.Size = new Size(330, 524);
            listBoxTables.TabIndex = 2;
            listBoxTables.Click += listBoxTables_Click;
            listBoxTables.Leave += listBoxTables_Leave;
            // 
            // labelNumbers
            // 
            labelNumbers.AutoSize = true;
            labelNumbers.Location = new Point(3, 548);
            labelNumbers.Name = "labelNumbers";
            labelNumbers.Size = new Size(99, 15);
            labelNumbers.TabIndex = 3;
            labelNumbers.Text = "Number of rows: ";
            // 
            // FormTableManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 574);
            Controls.Add(labelNumbers);
            Controls.Add(listBoxTables);
            Controls.Add(buttonClose);
            Controls.Add(buttonDelete);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTableManager";
            ShowIcon = false;
            Text = "Server Monitor";
            Load += FormTableManager_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private ComboBox comboBoxPointSize;
        private ComboBox comboBoxLineSize;
        private ComboBox comboBoxColor;
        private Label labelText1;
        private Label label1Text2;
        private Label labelText3;
        private ComboBox comboBoxLogs;
        private Label labelTexr4;
        private Button buttonDelete;
        private Button buttonClose;
        private ListBox listBoxTables;
        private Label labelNumbers;
    }
}