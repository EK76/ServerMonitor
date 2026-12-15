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
        int indexStatus;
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
            listViewLogs.Items.Clear();
            indexStatus = 0;
            while (reader.Read())
            {
                checkColor = reader.GetInt32("infocode");
                listViewLogs.Items.Add(new ListViewItem(new string[] { reader.GetString("logtext").ToString(), reader.GetDateTime("datecreated").ToString("dd-MM-yyyy HH:mm") }));
                if (checkColor == 0)
                {                   
                  listViewLogs.Items[indexStatus].ForeColor = Color.Black;
                }
                else
                {
                  listViewLogs.Items[indexStatus].ForeColor = Color.Red;
                }
                indexStatus++;
            }
            conn.Close();
        }
    }
}
