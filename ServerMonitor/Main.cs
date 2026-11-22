using Google.Protobuf.WellKnownTypes;
using MQTTnet;
using MySql.Data.MySqlClient;
using System.Net;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.Mime.MediaTypeNames;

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

        string checkString;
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
            checkString = "select * from statusinfo order by datecreated desc";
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
            //  toolStripStatusLabelRows.Text = "Number of rows: " + counterItems.ToString();
            if (counterItems == 0)
            {
                MessageBox.Show("The search gave no result!", "Ken's Sensor Devicecle.");
            }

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
            checkString = "select * from statusinfo";
            showTable(checkString);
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

            DialogResult dialogResult = MessageBox.Show("Are you sure that you want to create table bases on current data?", "File Storage", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                addTable = "table_" + DateTime.Now.ToString("MM_dd_yyyy_HH_mm_ss");
                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();
                checkString2 = "create table " + addTable + " like statusinfo;";
                MySqlCommand command = new MySqlCommand(checkString2, conn);
                MySqlDataReader reader = command.ExecuteReader();
                conn.Close();

                conn.Open();
                checkString2 = "insert into " + addTable + " " + checkString;
                MySqlCommand command2 = new MySqlCommand(checkString2, conn);
                MySqlDataReader reader2 = command2.ExecuteReader();
                conn.Close();
                MessageBox.Show("Table " + addTable + " was created.");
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
    }
}
