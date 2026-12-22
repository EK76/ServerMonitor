using MQTTnet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using System.Threading.Tasks;

namespace Sensordevice
{
    public partial class FormWeatherData : Form
    {
        private void RoundPanel(Panel panel, int radius)
        {
            if (panel.Width <= 0 || panel.Height <= 0)
                return;

            int diameter = Math.Min(radius * 2,
                Math.Min(panel.Width, panel.Height));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(panel.Width - diameter, 0,
                            diameter, diameter, 270, 90);
                path.AddArc(panel.Width - diameter,
                            panel.Height - diameter,
                            diameter, diameter, 0, 90);
                path.AddArc(0, panel.Height - diameter,
                            diameter, diameter, 90, 90);

                path.CloseFigure();

                Region oldRegion = panel.Region;
                panel.Region = new Region(path);
                oldRegion?.Dispose();
            }
        }
        public static FormWeatherData Instance;

        public FormWeatherData()
        {
            InitializeComponent();
           /* SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = this.labelWeatherData.BackColor;
            this.menuStrip1.BackColor = this.menuStrip1.BackColor;
            this.TransparencyKey = this.labelWeatherData.BackColor;
            this.TransparencyKey = this.menuStrip1.BackColor;
            Instance = this;*/
            this.BackColor = Color.FromArgb(245, 247, 250);

            RoundPanel(panelCputemp, 20);
            RoundPanel(panelHdtemp, 20);

            panelCputemp.Resize += (s, e) =>
                RoundPanel(panelCputemp, 20);

            panelHdtemp.Resize += (s, e) =>
                RoundPanel(panelHdtemp, 20);
        }

        private MqttClient mqttClient;

        private async Task StartMqttAsync()
        {
            var factory = new MqttClientFactory();
            mqttClient = (MqttClient)factory.CreateMqttClient();

            mqttClient.ApplicationMessageReceivedAsync += e =>
            {
                string topic = e.ApplicationMessage.Topic;
                string message = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

                if (IsDisposed || Disposing || !IsHandleCreated)
                    return Task.CompletedTask;

                BeginInvoke((Action)(() =>
                {
                    var pos = message.IndexOf('|');

                    if (pos < 16 || message.Length < 16)
                        return;

                    var dateMessage = message.Substring(1, 15);

                    var cputempMessage = message.Substring(16, pos - 16);
                    cputempMessage = string.Join("", cputempMessage.Split('t', 'e', 'm', 'p'));

                    var hdtempMessage = message.Substring(pos + 1).Trim();
                    hdtempMessage = string.Join("", hdtempMessage.Split('t', 'e', 'm', 'p'));

                    labelDate.Text = dateMessage;
                    labelCputemp.Text = cputempMessage;
                    labelHdtemp.Text = hdtempMessage;
                }));

                return Task.CompletedTask;
            };

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("Filestorage", 1883)
                .Build();

            await mqttClient.ConnectAsync(options);

            await mqttClient.SubscribeAsync("tempdata");
        }
        private async void FormWeatherData_LoadAsync(object sender, EventArgs e)
        {
            await StartMqttAsync();
            pictureBoxDate.Image = System.Drawing.Image.FromFile("Pictures\\calender.png");
            pictureBoxTemp.Image = System.Drawing.Image.FromFile("Pictures\\temp.png");
            pictureBoxHum.Image = System.Drawing.Image.FromFile("Pictures\\temp.png");
        }
      
    }
}
