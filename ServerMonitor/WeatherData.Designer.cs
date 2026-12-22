namespace Sensordevice
{
    partial class FormWeatherData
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
            panelCputemp = new Panel();
            labelText1 = new Label();
            labelCputemp = new Label();
            pictureBoxTemp = new PictureBox();
            panelHdtemp = new Panel();
            labelText2 = new Label();
            labelHdtemp = new Label();
            pictureBoxHum = new PictureBox();
            panel1 = new Panel();
            labelDate = new Label();
            pictureBoxDate = new PictureBox();
            panelCputemp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTemp).BeginInit();
            panelHdtemp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHum).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDate).BeginInit();
            SuspendLayout();
            // 
            // panelCputemp
            // 
            panelCputemp.BackColor = Color.AliceBlue;
            panelCputemp.Controls.Add(labelText1);
            panelCputemp.Controls.Add(labelCputemp);
            panelCputemp.Controls.Add(pictureBoxTemp);
            panelCputemp.Location = new Point(10, 53);
            panelCputemp.Name = "panelCputemp";
            panelCputemp.Size = new Size(239, 100);
            panelCputemp.TabIndex = 2;
            // 
            // labelText1
            // 
            labelText1.AutoSize = true;
            labelText1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelText1.Location = new Point(71, 4);
            labelText1.Name = "labelText1";
            labelText1.Size = new Size(136, 30);
            labelText1.TabIndex = 2;
            labelText1.Text = "Temperature";
            // 
            // labelCputemp
            // 
            labelCputemp.AutoSize = true;
            labelCputemp.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labelCputemp.Location = new Point(58, 51);
            labelCputemp.Name = "labelCputemp";
            labelCputemp.Size = new Size(0, 32);
            labelCputemp.TabIndex = 1;
            // 
            // pictureBoxTemp
            // 
            pictureBoxTemp.BackgroundImageLayout = ImageLayout.None;
            pictureBoxTemp.Location = new Point(3, 3);
            pictureBoxTemp.Name = "pictureBoxTemp";
            pictureBoxTemp.Size = new Size(62, 45);
            pictureBoxTemp.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxTemp.TabIndex = 0;
            pictureBoxTemp.TabStop = false;
            // 
            // panelHdtemp
            // 
            panelHdtemp.BackColor = Color.Honeydew;
            panelHdtemp.Controls.Add(labelText2);
            panelHdtemp.Controls.Add(labelHdtemp);
            panelHdtemp.Controls.Add(pictureBoxHum);
            panelHdtemp.Location = new Point(255, 53);
            panelHdtemp.Name = "panelHdtemp";
            panelHdtemp.Size = new Size(238, 100);
            panelHdtemp.TabIndex = 3;
            // 
            // labelText2
            // 
            labelText2.AutoSize = true;
            labelText2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            labelText2.Location = new Point(82, 4);
            labelText2.Name = "labelText2";
            labelText2.Size = new Size(136, 30);
            labelText2.TabIndex = 2;
            labelText2.Text = "Temperature";
            // 
            // labelHdtemp
            // 
            labelHdtemp.AutoSize = true;
            labelHdtemp.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labelHdtemp.Location = new Point(71, 45);
            labelHdtemp.Name = "labelHdtemp";
            labelHdtemp.Size = new Size(0, 32);
            labelHdtemp.TabIndex = 1;
            // 
            // pictureBoxHum
            // 
            pictureBoxHum.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxHum.Location = new Point(3, 3);
            pictureBoxHum.Name = "pictureBoxHum";
            pictureBoxHum.Size = new Size(62, 50);
            pictureBoxHum.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxHum.TabIndex = 0;
            pictureBoxHum.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Azure;
            panel1.Controls.Add(labelDate);
            panel1.Controls.Add(pictureBoxDate);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(481, 35);
            panel1.TabIndex = 4;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDate.Location = new Point(56, 10);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(116, 20);
            labelDate.TabIndex = 1;
            labelDate.Text = "Loading data....";
            // 
            // pictureBoxDate
            // 
            pictureBoxDate.Location = new Point(3, 0);
            pictureBoxDate.Name = "pictureBoxDate";
            pictureBoxDate.Size = new Size(37, 29);
            pictureBoxDate.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxDate.TabIndex = 0;
            pictureBoxDate.TabStop = false;
            // 
            // FormWeatherData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 160);
            Controls.Add(panel1);
            Controls.Add(panelHdtemp);
            Controls.Add(panelCputemp);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormWeatherData";
            ShowIcon = false;
            Text = "Server Monitor";
            Load += FormWeatherData_LoadAsync;
            panelCputemp.ResumeLayout(false);
            panelCputemp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTemp).EndInit();
            panelHdtemp.ResumeLayout(false);
            panelHdtemp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHum).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDate).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelCputemp;
        private Panel panelHdtemp;
        private Panel panel1;
        private Label labelCputemp;
        private PictureBox pictureBoxTemp;
        private Label labelHdtemp;
        private PictureBox pictureBoxHum;
        private Label labelDate;
        private PictureBox pictureBoxDate;
        private Label labelText1;
        private Label labelText2;
    }
}