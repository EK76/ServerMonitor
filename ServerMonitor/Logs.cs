using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ServerMonitor
{
    public partial class FormLogs : Form
    {
        public FormLogs()
        {
            InitializeComponent();
        }

        int checkColor = 0;
        string checkString;
        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Logs_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(FormMain.connString);
            conn.Open();
            checkString = "select * from systemlogs;";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            listBoxLogs.Items.Clear();
            while (reader.Read())
            {
               checkColor = reader.GetInt32("infocode");
               listBoxLogs.Items.Add(reader.GetString("logtext"));
            }
            conn.Close();
        }
    }
}
