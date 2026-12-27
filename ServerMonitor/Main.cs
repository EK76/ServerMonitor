using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using MQTTnet;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using MySqlX.XDevAPI.Relational;
using Sensordevice;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.Marshalling.IIUnknownCacheStrategy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Application = System.Windows.Forms.Application;

namespace ServerMonitor
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        public static string connString = "SERVER = filestorage; DATABASE = serverstatus; UID = adminuser; PASSWORD =Test0880!;";
        public static string selectedLogFile, temperatureData;
        int addPoint, point;

        public static string checkString;
        string checkString2, menuFile;
        List<decimal> cpuvalues = new List<decimal>();
        List<decimal> hdvalues = new List<decimal>();
        List<string> datevalues = new List<string>();
        List<string> addMenus = new List<string>();
        List<string> addFiles = new List<string>();
        MySqlConnection conn = new MySqlConnection(connString);
        private IMqttClient mqttClient;

        private async Task StartMqttAsync()
        {
            var factory = new MqttClientFactory();
            mqttClient = factory.CreateMqttClient();

            mqttClient.ApplicationMessageReceivedAsync += e =>
            {
                string topic = e.ApplicationMessage.Topic;
                string message = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

                BeginInvoke(() =>
                {
                    labelStatus.Text = message;
                    if (FormMinimizeDisplay.Instance != null)
                    {
                        FormMinimizeDisplay.Instance.Temperature = message;
                    }
                    message = message.Substring(10);
                    notifyIcon1.Text = message;

                });

                return Task.CompletedTask;
            };

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("Filestorage", 1883)
                .Build();

            await mqttClient.ConnectAsync(options);

            await mqttClient.SubscribeAsync("tempdata");
        }
        void showTable(string checkString)
        {

            int counterItems = 0;
            int lastValue = 0;

            cpuvalues.Clear();
            hdvalues.Clear();
            datevalues.Clear();
            MySqlConnection conn = new MySqlConnection(connString);
            Clipboard.SetText(checkString);

            conn.Open();
            MySqlCommand command2 = new MySqlCommand(checkString, conn);
            MySqlDataReader reader2 = command2.ExecuteReader();
            while (reader2.Read())
            {
                counterItems++;
                cpuvalues.Add(reader2.GetDecimal("cputemp"));
                hdvalues.Add(reader2.GetDecimal("hdtemp"));
                datevalues.Add(reader2.GetDateTime("datecreated").ToString("dd-MM-yyyy HH:mm"));
            }
            conn.Close();

            if (counterItems == 0)
            {
                MessageBox.Show("The search gave no result!", "Ken's Sensor Devicecle.");
            }
            chartTempView.Series[0].Points.Clear();
            chartTempView.Series[1].Points.Clear();
            chartTempView.ChartAreas["ChartArea1"].AxisX.LabelStyle.Enabled = false;

            addPoint = 0;
            foreach (var addValue in cpuvalues)
            {
                chartTempView.Series[0].Points.AddXY(addPoint, addValue);
                addPoint++;
                lastValue++;
            }

            addPoint = 0;
            foreach (var addValue in hdvalues)
            {
                chartTempView.Series[1].Points.AddXY(addPoint, addValue);
                addPoint++;
                lastValue++;
            }
            chartTempView.ChartAreas[0].AxisY.Title = "Temperatur °C";
            chartTempView.ChartAreas[0].AxisY.Minimum = 0;
            chartTempView.ChartAreas[0].AxisY.Maximum = 100;
            chartTempView.ChartAreas[0].AxisY.Interval = 10;
            chartTempView.ChartAreas[0].AxisY.MinorGrid.Interval = chartTempView.ChartAreas[0].AxisY.Interval / 2;
            chartTempView.ChartAreas[0].AxisX.Enabled = AxisEnabled.False;
            labelMedium.Text = "Medium value CPU temp: " + Math.Round(cpuvalues.Average(), 1) + " °C HD temp: " + Math.Round(hdvalues.Average(), 1) + " °C";
            labelMin.Text = "Min value CPU temp: " + cpuvalues.Min() + " °C HD temp: " + hdvalues.Min() + " °C";
            labelMax.Text = "Max value: CPU temp: " + cpuvalues.Max() + " °C HD temp: " + hdvalues.Min() + " °C";
            labelDate.Text = "Start date: " + datevalues.First() + " End date: " + datevalues.Last();
        }

        void showIP()
        {
            string ipdress;
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "ssh.exe";
            startInfo.Arguments = "admin@filestorage /home/admin/.dotnet/dotnet /home/admin/servermonitor/systeminfo.cs 7";
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            startInfo.CreateNoWindow = true;

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;
                process.Start();
                ipdress = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
            }
            ipdress = ipdress.Substring(0, 13);
            labelShowIP.Text = "Filestorage's IP address: " + ipdress;
        }
        void showDate(string checkString2)
        {

            /*    MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();
                MySqlCommand command = new MySqlCommand(checkString2, conn);
                MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    chooseDaytoolStripComboBox.Items.Add(reader.GetDateTime("showdate").ToString("yyyy-MM-dd"));
                }
                conn.Close();*/
        }

        void addMenuTables()
        {
            conn.Open();
            checkString = "show tables where Tables_in_serverstatus not in('statusinfo','systemlogs')";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            addMenus.Clear();
            openTabletoolStripMenuItem.DropDownItems.Clear();
            while (reader.Read())
            {
                addMenus.Add(reader.GetString("Tables_in_serverstatus"));
            }
            conn.Close();

            foreach (var tableName in addMenus)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(tableName);
                item.Click += TableMenu_Click;
                openTabletoolStripMenuItem.DropDownItems.Add(item);
            }
        }


        void addMenuTables2()
        {
            int maxFiles = 10, index = 0;
            string logFolder = @"\\filestorage\storage\System\logs";
            var latestFiles = Directory.GetFiles(logFolder)
                .Where(f => Path.GetFileName(f) != "database.log")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.LastWriteTime)
                .Take(maxFiles)
                .ToList();

            storageBackupsToolStripMenuItem.DropDownItems.Clear();
            addFiles.Clear();
            foreach (var logfile in latestFiles)
            {
                DateTime fileLogCreation = logfile.CreationTime;
                addFiles.Add(logfile.FullName);
                ToolStripMenuItem item = new ToolStripMenuItem(fileLogCreation.ToString("dd-MM-yyyy"));
                item.Tag = index;
                item.Click += LogFileClick;
                storageBackupsToolStripMenuItem.DropDownItems.Add(item);
                index++;
            }
        }

        void addMenuTables3()
        {
            DateTime convertDay;
            string convertDay2;
            showTable(checkString);
            checkString2 = "select date(datecreated) as 'showdate' from statusinfo group by date(datecreated) having count(*) > 1;";
            showDate(checkString2);
            defaultToolStripMenuItem.Enabled = true;

            conn.Open();
            MySqlCommand command = new MySqlCommand(checkString2, conn);
            MySqlDataReader reader = command.ExecuteReader();
            addMenus.Clear();
            chooseDayToolStripMenuItem.DropDownItems.Clear();
            while (reader.Read())
            {
                addMenus.Add(reader.GetDateTime("showdate").ToString("yyyy-MM-dd"));
            }
            conn.Close();

            foreach (var tableName in addMenus)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(tableName);
                item.Click += TableMenu3_Click;
                chooseDayToolStripMenuItem.DropDownItems.Add(item);
            }
        }

        private void TableMenu_Click(object sender, EventArgs e)
        {
            string selectedDate = ((ToolStripMenuItem)sender).Text;
            DateTime convertDay;
            string convertDay2;
            convertDay = DateTime.Parse(selectedDate);
            convertDay2 = convertDay.ToString("yyyy-MM-dd");
            checkString = "select * from statusinfo where datecreated like '%" + convertDay2 + "%'";
            labelShowValue.Text = "The date " + convertDay.ToString("dd-MM-yyyy") + " is choosen.";
            showTable(checkString);
            //labelShowValue.Text = "Table " + selectedDate + " is choosen.";
            defaultToolStripMenuItem.Enabled = true;
        }

        private void TableMenu3_Click(object sender, EventArgs e)
        {
            string selectedTable = ((ToolStripMenuItem)sender).Text;
            checkString = "select * from statusinfo where datecreated like '%" + selectedTable + "%'";
            showTable(checkString);
            labelShowValue.Text = "The date " + selectedTable + " is choosen.";
            defaultToolStripMenuItem.Enabled = true;
            labelDate.Visible = false;
        }

        private void LogFileClick(object sender, EventArgs e)
        {
            int selectedIndex = (int)((ToolStripMenuItem)sender).Tag;
            selectedLogFile = addFiles[selectedIndex];
            StorageLogs logForm = new StorageLogs();
            logForm.ShowDialog();
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutServerMonitorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout about = new FormAbout();
            about.ShowDialog();
        }

        private async void FormMain_Load(object sender, EventArgs e)
        {
            checkString = "select * from (select * from statusinfo order by datecreated desc limit 24) as sub order by datecreated asc;";
            showTable(checkString);
            checkString2 = "select date(datecreated) as 'showdate' from statusinfo group by date(datecreated) having count(*) > 1;";
            showDate(checkString2);
            await StartMqttAsync();
            showIP();
            //addMenuTables();
        }

        private void tableManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTableManager tablemanager = new FormTableManager();
            tablemanager.ShowDialog();
        }

        private void backupDataToTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string addTable, checkString2;
            int checkAmount;
            MySqlConnection conn = new MySqlConnection(connString);

            conn.Open();
            checkString2 = "select count(*) as 'numbers' from information_schema.TABLES where TABLE_SCHEMA='serverstatus' and TABLE_NAME not in ('statusinfo', 'systemlogs');";
            MySqlCommand command = new MySqlCommand(checkString2, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            checkAmount = reader.GetInt32("numbers");
            conn.Close();

            if (checkAmount < 5)
            {
                FormCreateTable createtable = new FormCreateTable();
                createtable.Show();
            }
            else
            {
                MessageBox.Show("You have reach allowed amount of backupped tables (10).");
            }
        }

        private void updateServerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUpdatedevice updatedevice = new FormUpdatedevice();
            updatedevice.ShowDialog();
        }

        private void systemInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSysteminfo systeminfo = new FormSysteminfo();
            systeminfo.ShowDialog();
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                Hide();
                notifyIcon1.Visible = true;
                FormWeatherData weatherData = new FormWeatherData();
                weatherData.Show();
            }
        }
        private void notifyIcon1_Click(object sender, EventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
            this.ShowInTaskbar = true;
            FormWeatherData weatherData = Application.OpenForms.OfType<FormWeatherData>().FirstOrDefault();
            if (weatherData != null && !weatherData.IsDisposed)
            {
                weatherData.Close();
            }
        }

        private void defaultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            checkString = "select * from (select * from statusinfo order by datecreated desc limit 24) as sub order by datecreated asc;";
            showTable(checkString);
            labelShowValue.Text = "The default is choosen.";
            defaultToolStripMenuItem.Enabled = false;
            labelDate.Visible = true;
        }

        private void openTabletoolStripMenuItem_SelectedChanged(object sender, EventArgs e)
        {
            addMenuTables();
        }
        private void clearLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure that you want to clear the system logs", "File Storage", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                conn.Open();
                checkString2 = "delete from systemlogs;";
                MySqlCommand command = new MySqlCommand(checkString2, conn);
                MySqlDataReader reader = command.ExecuteReader();
                conn.Close();
                MessageBox.Show("View logs have cleared!");
            }
        }

        private void rebootServerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure that you want to reboot the Filestorage?", "File Storage", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = "ssh.exe";
                    startInfo.Arguments = "admin@filestorage /home/admin/.dotnet/dotnet /home/admin/servermonitor/systeminfo.cs 2";
                    startInfo.UseShellExecute = false;
                    startInfo.RedirectStandardOutput = true;
                    startInfo.RedirectStandardError = true;
                    startInfo.CreateNoWindow = true;

                    using (Process process = new Process())
                    {
                        process.StartInfo = startInfo;
                        process.Start();
                        process.WaitForExit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filestorage server is not working!");
            }
        }

        private void shutdownServerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure that you want to shutdown the Filestorage?", "File Storage", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = "ssh.exe";
                    startInfo.Arguments = "admin@filestorage /home/admin/.dotnet/dotnet /home/admin/servermonitor/systeminfo.cs 3";
                    startInfo.UseShellExecute = false;
                    startInfo.RedirectStandardOutput = true;
                    startInfo.RedirectStandardError = true;
                    startInfo.CreateNoWindow = true;

                    using (Process process = new Process())
                    {
                        process.StartInfo = startInfo;
                        process.Start();
                        process.WaitForExit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filestorage server is not working!");
            }
        }

        private void restartFileStorageServiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure that you want to restart the Filestorage service?", "File Storage", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = "ssh.exe";
                    startInfo.Arguments = "admin@filestorage /home/admin/.dotnet/dotnet /home/admin/servermonitor/systeminfo.cs 1";
                    startInfo.UseShellExecute = false;
                    startInfo.RedirectStandardOutput = true;
                    startInfo.RedirectStandardError = true;
                    startInfo.CreateNoWindow = true;

                    using (Process process = new Process())
                    {
                        process.StartInfo = startInfo;
                        process.Start();
                        process.WaitForExit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filestorage server is not working!");
            }
        }

        private void chartTempView_GetToolTipText(object sender, ToolTipEventArgs e)
        {
            var showValue = chartTempView.HitTest(e.X, e.Y);

            if ((e.HitTestResult.ChartElementType == ChartElementType.DataPoint))
            {

                var dataPoint = e.HitTestResult.Series.Points[e.HitTestResult.PointIndex];
                point = showValue.PointIndex;
                Series activeSeries = e.HitTestResult.Series;
                e.Text = string.Format("Date: {0}\n" + activeSeries.Name + ": {1} " + "°C", datevalues[(int)dataPoint.XValue], dataPoint.YValues[0]);
                labelTempshow.Text = string.Format("Date: {0}\n" + activeSeries.Name + ": {1} " + "°C", datevalues[(int)dataPoint.XValue], dataPoint.YValues[0]);
            }
            else
            {
                labelTempshow.Text = "";
            }
        }

        private void saveDataToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void logsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLogs viewlogs = new FormLogs();
            viewlogs.ShowDialog();
        }

        private void storageBackupsToolStripMenuItem_SelectedChanged(object sender, EventArgs e)
        {
            addMenuTables2();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormMinimizeDisplay minimizeDisplay = new FormMinimizeDisplay();
            minimizeDisplay.Show();
        }

        private void chooseDayToolStripMenuItem_SelectedChanged(object sender, EventArgs e)
        {
            addMenuTables3();
        }

        private void refreshFilestorageServerIPAdressToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showIP();
        }
    }
}

