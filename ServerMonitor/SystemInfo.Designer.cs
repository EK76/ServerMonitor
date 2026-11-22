namespace ServerMonitor
{
    partial class FormSysteminfo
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
            labelText1 = new Label();
            richTextBoxSysteminfo = new RichTextBox();
            SuspendLayout();
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(450, 324);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 0;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // labelText1
            // 
            labelText1.AutoSize = true;
            labelText1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelText1.Location = new Point(12, 23);
            labelText1.Name = "labelText1";
            labelText1.Size = new Size(291, 25);
            labelText1.TabIndex = 4;
            labelText1.Text = "Info about Filestorage's system.";
            // 
            // richTextBoxSysteminfo
            // 
            richTextBoxSysteminfo.BackColor = SystemColors.Control;
            richTextBoxSysteminfo.BorderStyle = BorderStyle.None;
            richTextBoxSysteminfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBoxSysteminfo.Location = new Point(0, 68);
            richTextBoxSysteminfo.Name = "richTextBoxSysteminfo";
            richTextBoxSysteminfo.Size = new Size(525, 250);
            richTextBoxSysteminfo.TabIndex = 5;
            richTextBoxSysteminfo.Text = "";
            // 
            // FormSysteminfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 350);
            Controls.Add(richTextBoxSysteminfo);
            Controls.Add(labelText1);
            Controls.Add(buttonClose);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSysteminfo";
            ShowIcon = false;
            Text = "Server Monitor";
            Load += FormSysteminfo_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonClose;
        private Label labelText1;
        private RichTextBox richTextBoxSysteminfo;
    }
}