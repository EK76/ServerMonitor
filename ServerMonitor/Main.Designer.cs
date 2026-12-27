namespace ServerMonitor
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            saveDataToolStripMenuItem = new ToolStripMenuItem();
            openTabletoolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            defaultToolStripMenuItem = new ToolStripMenuItem();
            chooseDayToolStripMenuItem = new ToolStripMenuItem();
            viewLogsToolStripMenuItem = new ToolStripMenuItem();
            logsToolStripMenuItem = new ToolStripMenuItem();
            storageBackupsToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            controlSsrverToolStripMenuItem = new ToolStripMenuItem();
            updateServerToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            rebootServerToolStripMenuItem = new ToolStripMenuItem();
            shutdownServerToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            restartFileStorageServiceToolStripMenuItem = new ToolStripMenuItem();
            backupDataToTableToolStripMenuItem = new ToolStripMenuItem();
            tableManagerToolStripMenuItem = new ToolStripMenuItem();
            systemInfoToolStripMenuItem = new ToolStripMenuItem();
            clearLogsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutServerMonitorToolStripMenuItem = new ToolStripMenuItem();
            labelStatus = new Label();
            chartTempView = new System.Windows.Forms.DataVisualization.Charting.Chart();
            notifyIcon1 = new NotifyIcon(components);
            labelShowValue = new Label();
            labelMin = new Label();
            labelMax = new Label();
            labelMedium = new Label();
            labelTempshow = new Label();
            labelDate = new Label();
            labelShowIP = new Label();
            refreshFilestorageServerIPAdressToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTempView).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, toolStripMenuItem1, toolsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1533, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveDataToolStripMenuItem, openTabletoolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // saveDataToolStripMenuItem
            // 
            saveDataToolStripMenuItem.Name = "saveDataToolStripMenuItem";
            saveDataToolStripMenuItem.Size = new Size(134, 22);
            saveDataToolStripMenuItem.Text = "Save Data";
            saveDataToolStripMenuItem.Click += saveDataToolStripMenuItem_Click;
            // 
            // openTabletoolStripMenuItem
            // 
            openTabletoolStripMenuItem.Name = "openTabletoolStripMenuItem";
            openTabletoolStripMenuItem.Size = new Size(134, 22);
            openTabletoolStripMenuItem.Text = "Open Table";
            openTabletoolStripMenuItem.SelectedChanged += openTabletoolStripMenuItem_SelectedChanged;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(134, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { defaultToolStripMenuItem, chooseDayToolStripMenuItem, viewLogsToolStripMenuItem, refreshFilestorageServerIPAdressToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(44, 20);
            toolStripMenuItem1.Text = "View";
            // 
            // defaultToolStripMenuItem
            // 
            defaultToolStripMenuItem.Enabled = false;
            defaultToolStripMenuItem.Name = "defaultToolStripMenuItem";
            defaultToolStripMenuItem.Size = new Size(257, 22);
            defaultToolStripMenuItem.Text = "Default";
            defaultToolStripMenuItem.Click += defaultToolStripMenuItem_Click;
            // 
            // chooseDayToolStripMenuItem
            // 
            chooseDayToolStripMenuItem.Name = "chooseDayToolStripMenuItem";
            chooseDayToolStripMenuItem.Size = new Size(257, 22);
            chooseDayToolStripMenuItem.Text = "Choose Day";
            chooseDayToolStripMenuItem.SelectedChanged += chooseDayToolStripMenuItem_SelectedChanged;
            // 
            // viewLogsToolStripMenuItem
            // 
            viewLogsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logsToolStripMenuItem, storageBackupsToolStripMenuItem });
            viewLogsToolStripMenuItem.Name = "viewLogsToolStripMenuItem";
            viewLogsToolStripMenuItem.Size = new Size(257, 22);
            viewLogsToolStripMenuItem.Text = "View Logs";
            // 
            // logsToolStripMenuItem
            // 
            logsToolStripMenuItem.Name = "logsToolStripMenuItem";
            logsToolStripMenuItem.Size = new Size(161, 22);
            logsToolStripMenuItem.Text = "Logs";
            logsToolStripMenuItem.Click += logsToolStripMenuItem_Click;
            // 
            // storageBackupsToolStripMenuItem
            // 
            storageBackupsToolStripMenuItem.Name = "storageBackupsToolStripMenuItem";
            storageBackupsToolStripMenuItem.Size = new Size(161, 22);
            storageBackupsToolStripMenuItem.Text = "Storage Backups";
            storageBackupsToolStripMenuItem.SelectedChanged += storageBackupsToolStripMenuItem_SelectedChanged;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { controlSsrverToolStripMenuItem, backupDataToTableToolStripMenuItem, tableManagerToolStripMenuItem, systemInfoToolStripMenuItem, clearLogsToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(47, 20);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // controlSsrverToolStripMenuItem
            // 
            controlSsrverToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { updateServerToolStripMenuItem, toolStripMenuItem2, rebootServerToolStripMenuItem, shutdownServerToolStripMenuItem, toolStripMenuItem3, restartFileStorageServiceToolStripMenuItem });
            controlSsrverToolStripMenuItem.Name = "controlSsrverToolStripMenuItem";
            controlSsrverToolStripMenuItem.Size = new Size(187, 22);
            controlSsrverToolStripMenuItem.Text = "Control Ssrver";
            // 
            // updateServerToolStripMenuItem
            // 
            updateServerToolStripMenuItem.Name = "updateServerToolStripMenuItem";
            updateServerToolStripMenuItem.Size = new Size(214, 22);
            updateServerToolStripMenuItem.Text = "Update Server";
            updateServerToolStripMenuItem.Click += updateServerToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(211, 6);
            // 
            // rebootServerToolStripMenuItem
            // 
            rebootServerToolStripMenuItem.Name = "rebootServerToolStripMenuItem";
            rebootServerToolStripMenuItem.Size = new Size(214, 22);
            rebootServerToolStripMenuItem.Text = "Reboot Server";
            rebootServerToolStripMenuItem.Click += rebootServerToolStripMenuItem_Click;
            // 
            // shutdownServerToolStripMenuItem
            // 
            shutdownServerToolStripMenuItem.Name = "shutdownServerToolStripMenuItem";
            shutdownServerToolStripMenuItem.Size = new Size(214, 22);
            shutdownServerToolStripMenuItem.Text = "Shutdown Server";
            shutdownServerToolStripMenuItem.Click += shutdownServerToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(211, 6);
            // 
            // restartFileStorageServiceToolStripMenuItem
            // 
            restartFileStorageServiceToolStripMenuItem.Name = "restartFileStorageServiceToolStripMenuItem";
            restartFileStorageServiceToolStripMenuItem.Size = new Size(214, 22);
            restartFileStorageServiceToolStripMenuItem.Text = "Restart File Storage Service";
            restartFileStorageServiceToolStripMenuItem.Click += restartFileStorageServiceToolStripMenuItem_Click;
            // 
            // backupDataToTableToolStripMenuItem
            // 
            backupDataToTableToolStripMenuItem.Name = "backupDataToTableToolStripMenuItem";
            backupDataToTableToolStripMenuItem.Size = new Size(187, 22);
            backupDataToTableToolStripMenuItem.Text = "Backup Data To Table";
            backupDataToTableToolStripMenuItem.Click += backupDataToTableToolStripMenuItem_Click;
            // 
            // tableManagerToolStripMenuItem
            // 
            tableManagerToolStripMenuItem.Name = "tableManagerToolStripMenuItem";
            tableManagerToolStripMenuItem.Size = new Size(187, 22);
            tableManagerToolStripMenuItem.Text = "Table Manager";
            tableManagerToolStripMenuItem.Click += tableManagerToolStripMenuItem_Click;
            // 
            // systemInfoToolStripMenuItem
            // 
            systemInfoToolStripMenuItem.Name = "systemInfoToolStripMenuItem";
            systemInfoToolStripMenuItem.Size = new Size(187, 22);
            systemInfoToolStripMenuItem.Text = "System Info";
            systemInfoToolStripMenuItem.Click += systemInfoToolStripMenuItem_Click;
            // 
            // clearLogsToolStripMenuItem
            // 
            clearLogsToolStripMenuItem.Name = "clearLogsToolStripMenuItem";
            clearLogsToolStripMenuItem.Size = new Size(187, 22);
            clearLogsToolStripMenuItem.Text = "Clear Logs";
            clearLogsToolStripMenuItem.Click += clearLogsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutServerMonitorToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutServerMonitorToolStripMenuItem
            // 
            aboutServerMonitorToolStripMenuItem.Name = "aboutServerMonitorToolStripMenuItem";
            aboutServerMonitorToolStripMenuItem.Size = new Size(188, 22);
            aboutServerMonitorToolStripMenuItem.Text = "About Server Monitor";
            aboutServerMonitorToolStripMenuItem.Click += aboutServerMonitorToolStripMenuItem_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStatus.Location = new Point(12, 43);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(126, 21);
            labelStatus.TabIndex = 1;
            labelStatus.Text = "Loading data....";
            // 
            // chartTempView
            // 
            chartArea1.Name = "ChartArea1";
            chartTempView.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTempView.Legends.Add(legend1);
            chartTempView.Location = new Point(0, 109);
            chartTempView.Name = "chartTempView";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.MarkerSize = 8;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "CPU temp";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Legend = "Legend1";
            series2.MarkerSize = 8;
            series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series2.Name = "HD temp";
            chartTempView.Series.Add(series1);
            chartTempView.Series.Add(series2);
            chartTempView.Size = new Size(1173, 702);
            chartTempView.TabIndex = 3;
            chartTempView.Text = "chart1";
            chartTempView.GetToolTipText += chartTempView_GetToolTipText;
            // 
            // notifyIcon1
            // 
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.BalloonTipText = "Test";
            notifyIcon1.BalloonTipTitle = "Server Monitor";
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Click += notifyIcon1_Click;
            // 
            // labelShowValue
            // 
            labelShowValue.AutoSize = true;
            labelShowValue.Location = new Point(742, 59);
            labelShowValue.Name = "labelShowValue";
            labelShowValue.Size = new Size(127, 17);
            labelShowValue.TabIndex = 4;
            labelShowValue.Text = "Default is choosen.";
            // 
            // labelMin
            // 
            labelMin.AutoSize = true;
            labelMin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelMin.Location = new Point(1179, 109);
            labelMin.Name = "labelMin";
            labelMin.Size = new Size(45, 17);
            labelMin.TabIndex = 5;
            labelMin.Text = "label1";
            // 
            // labelMax
            // 
            labelMax.AutoSize = true;
            labelMax.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelMax.Location = new Point(1179, 144);
            labelMax.Name = "labelMax";
            labelMax.Size = new Size(45, 17);
            labelMax.TabIndex = 6;
            labelMax.Text = "label2";
            // 
            // labelMedium
            // 
            labelMedium.AutoSize = true;
            labelMedium.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelMedium.Location = new Point(1179, 182);
            labelMedium.Name = "labelMedium";
            labelMedium.Size = new Size(45, 17);
            labelMedium.TabIndex = 7;
            labelMedium.Text = "label3";
            // 
            // labelTempshow
            // 
            labelTempshow.AutoSize = true;
            labelTempshow.Location = new Point(1191, 458);
            labelTempshow.Name = "labelTempshow";
            labelTempshow.Size = new Size(179, 17);
            labelTempshow.TabIndex = 8;
            labelTempshow.Text = "Display temperature status,";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(744, 83);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(45, 17);
            labelDate.TabIndex = 9;
            labelDate.Text = "label1";
            // 
            // labelShowIP
            // 
            labelShowIP.AutoSize = true;
            labelShowIP.Location = new Point(15, 76);
            labelShowIP.Name = "labelShowIP";
            labelShowIP.Size = new Size(45, 17);
            labelShowIP.TabIndex = 10;
            labelShowIP.Text = "label1";
            // 
            // refreshFilestorageServerIPAdressToolStripMenuItem
            // 
            refreshFilestorageServerIPAdressToolStripMenuItem.Name = "refreshFilestorageServerIPAdressToolStripMenuItem";
            refreshFilestorageServerIPAdressToolStripMenuItem.Size = new Size(257, 22);
            refreshFilestorageServerIPAdressToolStripMenuItem.Text = "Refresh Filestorage Server IP adress";
            refreshFilestorageServerIPAdressToolStripMenuItem.Click += refreshFilestorageServerIPAdressToolStripMenuItem_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1533, 814);
            Controls.Add(labelShowIP);
            Controls.Add(labelDate);
            Controls.Add(labelTempshow);
            Controls.Add(labelMedium);
            Controls.Add(labelMax);
            Controls.Add(labelMin);
            Controls.Add(labelShowValue);
            Controls.Add(chartTempView);
            Controls.Add(labelStatus);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FormMain";
            ShowIcon = false;
            Text = "Server Monitor";
            Load += FormMain_Load;
            Resize += FormMain_Resize;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartTempView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem saveDataToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem controlSsrverToolStripMenuItem;
        private ToolStripMenuItem updateServerToolStripMenuItem;
        private ToolStripMenuItem shutdownServerToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutServerMonitorToolStripMenuItem;
        private Label labelStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTempView;
        private ToolStripMenuItem backupDataToTableToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem openTabletoolStripMenuItem;
        private ToolStripMenuItem tableManagerToolStripMenuItem;
        private ToolStripMenuItem defaultToolStripMenuItem;
        private ToolStripMenuItem chooseDayToolStripMenuItem;
        private ToolStripMenuItem systemInfoToolStripMenuItem;
        private NotifyIcon notifyIcon1;
        private Label labelShowValue;
        private ToolStripMenuItem viewLogsToolStripMenuItem;
        private ToolStripMenuItem rebootServerToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem clearLogsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem restartFileStorageServiceToolStripMenuItem;
        private Label labelMin;
        private Label labelMax;
        private Label labelMedium;
        private ToolStripMenuItem logsToolStripMenuItem;
        private ToolStripMenuItem storageBackupsToolStripMenuItem;
        private Label labelTempshow;
        private Label labelDate;
        private Label labelShowIP;
        private ToolStripMenuItem refreshFilestorageServerIPAdressToolStripMenuItem;
    }
}
