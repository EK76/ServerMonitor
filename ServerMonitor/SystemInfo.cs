using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ServerMonitor
{
    public partial class FormSysteminfo : Form
    {
        public FormSysteminfo()
        {
            InitializeComponent();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormSysteminfo_Load(object sender, EventArgs e)
        {
            string output, error;
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = "ssh.exe";
                startInfo.Arguments = "admin@filestorage /home/admin/.dotnet/dotnet /home/admin/servermonitor/systeminfo.cs 4";
                startInfo.UseShellExecute = false;
                startInfo.RedirectStandardOutput = true;
                startInfo.RedirectStandardError = true;
                startInfo.CreateNoWindow = true;

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();
                    output = process.StandardOutput.ReadToEnd();
                    error = process.StandardError.ReadToEnd();
                    process.WaitForExit();
                }

                if (!string.IsNullOrWhiteSpace(error))
                {
                    richTextBoxSysteminfo.Text = error;
                }
                else
                {
                    richTextBoxSysteminfo.Text = output;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Filestorage server is not working!");
            }
        }
    }
}
