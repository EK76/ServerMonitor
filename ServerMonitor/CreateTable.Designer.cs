namespace ServerMonitor
{
    partial class FormCreateTable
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
            buttonOk = new Button();
            buttonCancel = new Button();
            textBoxCreate = new TextBox();
            labelText = new Label();
            SuspendLayout();
            // 
            // buttonOk
            // 
            buttonOk.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buttonOk.Location = new Point(120, 116);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(75, 23);
            buttonOk.TabIndex = 0;
            buttonOk.Text = "Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buttonCancel.Location = new Point(225, 116);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 1;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // textBoxCreate
            // 
            textBoxCreate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            textBoxCreate.Location = new Point(29, 62);
            textBoxCreate.Name = "textBoxCreate";
            textBoxCreate.Size = new Size(271, 25);
            textBoxCreate.TabIndex = 2;
            textBoxCreate.KeyPress += textBoxCreate_KeyPress;
            // 
            // labelText
            // 
            labelText.AutoSize = true;
            labelText.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelText.Location = new Point(29, 28);
            labelText.Name = "labelText";
            labelText.Size = new Size(171, 17);
            labelText.TabIndex = 3;
            labelText.Text = "Type a name for the table.";
            // 
            // FormCreateTable
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(328, 153);
            Controls.Add(labelText);
            Controls.Add(textBoxCreate);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCreateTable";
            ShowIcon = false;
            Text = "Server Monitor";
            Load += FormCreateTable_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOk;
        private Button buttonCancel;
        private TextBox textBoxCreate;
        private Label labelText;
    }
}