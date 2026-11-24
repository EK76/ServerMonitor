using Google.Protobuf.WellKnownTypes;
using MQTTnet;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System.Net;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ServerMonitor
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        public static string connString = "SERVER = filestorage; DATABASE = serverstatus; UID = adminuser; PASSWORD =Test0880!;";
        int addPoint;

        string checkString, checkString2;
        List<decimal> cpuvalues = new List<decimal>();
        List<decimal> hdvalues = new List<decimal>();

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
                    message = message.Substring(5);
                    notifyIcon1.Text = message;
                });

                return Task.CompletedTask;
            };

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("192.168.0.153", 1883)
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
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            MySqlCommand command2 = new MySqlCommand(checkString, conn);
            MySqlDataReader reader2 = command2.ExecuteReader();
            while (reader2.Read())
            {
                counterItems++;

                if (counterItems == 1)
                {
                    listBoxInfo.Items.Clear();
                }
                listBoxInfo.Items.Add($"CPU temp: {reader2.GetDecimal("cputemp").ToString() + " °C"} {"HD temp:  " + reader2.GetDecimal("hdtemp").ToString() + " °C "} {reader2.GetDateTime("datecreated").ToString("dd-MM-yyyy HH:mm")}");
                cpuvalues.Add(reader2.GetDecimal("cputemp"));
                hdvalues.Add(reader2.GetDecimal("hdtemp"));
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

            chartTempView.ChartAreas[0].AxisY.Minimum = 0;
            chartTempView.ChartAreas[0].AxisY.Maximum = 100;
            chartTempView.ChartAreas["ChartArea1"].AxisX.Maximum = lastValue - 1;
            chartTempView.Series[0].LegendText = "CPU";
            chartTempView.Series[1].LegendText = "HD";
        }

        void showDate(string checkString2)
        {
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            MySqlCommand command = new MySqlCommand(checkString2, conn);
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                chooseDaytoolStripComboBox.Items.Add(reader.GetDateTime("showdate").ToString());
            }
            conn.Close();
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
            checkString2 = "select count(*) as 'numbers' from information_schema.TABLES where TABLE_SCHEMA='serverstatus'";
            MySqlCommand command = new MySqlCommand(checkString2, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            checkAmount = reader.GetInt32("numbers");
            conn.Close();

            DialogResult dialogResult = MessageBox.Show("Are you sure that you want to create table bases on current data?", "File Storage", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                if (checkAmount < 5)
                {
                    addTable = "tempdata_" + DateTime.Now.ToString("MM_dd_yyyy_HH_mm_ss");

                    conn.Open();
                    checkString2 = "create table " + addTable + " like statusinfo;";
                    MySqlCommand command2 = new MySqlCommand(checkString2, conn);
                    MySqlDataReader reader2 = command2.ExecuteReader();
                    conn.Close();

                    conn.Open();
                    checkString2 = "insert into " + addTable + " " + checkString;
                    MySqlCommand command3 = new MySqlCommand(checkString2, conn);
                    MySqlDataReader reader3 = command3.ExecuteReader();
                    conn.Close();
                    MessageBox.Show("Table " + addTable + " was created.");
                }
                else
                {
                    MessageBox.Show("You have reach allowed amount of backupped tables (10).");
                }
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
            }
        }

        private void notifyIcon1_Click(object sender, EventArgs e)
        {
            Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }

        private void defaultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            checkString = "select * from (select * from statusinfo order by datecreated desc limit 24) as sub order by datecreated asc;";
            showTable(checkString);
            labelShowValue.Text = "The default is choosen.";
            chooseDaytoolStripComboBox.Text = "";
        }

        private void chooseDaytoolStripComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime convertDay;
            string convertDay2;
            convertDay = DateTime.Parse(chooseDaytoolStripComboBox.Text);
            convertDay2 = convertDay.ToString("yyyy-MM-dd");
            checkString = "select * from statusinfo where datecreated like '%" + convertDay2 + "%'";
            labelShowValue.Text = "The date " + convertDay.ToString("dd-MM-yyyy") + "is choosen.";
            showTable(checkString);
        }

        private void openTabletoolStripMenuItem_SelectedChanged(object sender, EventArgs e)
        {

        }
        private void viewLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLogs viewlogs = new FormLogs();
            viewlogs.ShowDialog();
        }
    }
}
