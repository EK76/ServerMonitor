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
    public partial class FormTableManager : Form
    {
        public FormTableManager()
        {
            InitializeComponent();
        }

        string checkString;
        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormTableManager_Load(object sender, EventArgs e)
        {
            listBoxTables.Items.Clear();
            MySqlConnection conn = new MySqlConnection(FormMain.connString);
            conn.Open();
            checkString = "show tables where Tables_in_serverstatus like '%table%';";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                listBoxTables.Items.Add(reader.GetString("Tables_in_serverstatus"));
            }
            conn.Close();
        }

        private void listBoxTables_Click(object sender, EventArgs e)
        {
            buttonDelete.Enabled = listBoxTables.SelectedItems.Count > 0;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // MessageBox.Show("Are you sure that  you want to delete the selected tables?");
            DialogResult dialogResult = MessageBox.Show("Are you sure that  you want to delete the selected tables?", "Server Monitor", MessageBoxButtons.YesNo);
            MySqlConnection conn = new MySqlConnection(FormMain.connString);
            if (dialogResult == DialogResult.Yes)
            {
                foreach (var deleteTable in listBoxTables.SelectedItems)
                {
                    conn.Open();
                    checkString = "drop table " + deleteTable;
                    MySqlCommand command = new MySqlCommand(checkString, conn);
                    MySqlDataReader reader = command.ExecuteReader();
                    conn.Close();
                }
                listBoxTables.Items.Clear();
                conn.Open();
                checkString = "show tables where Tables_in_serverstatus like '%tempdata%';";
                MySqlCommand command2 = new MySqlCommand(checkString, conn);
                MySqlDataReader reader2 = command2.ExecuteReader();
                while (reader2.Read())
                {
                    listBoxTables.Items.Add(reader2.GetString("Tables_in_serverstatus"));
                }
                conn.Close();
                buttonDelete.Enabled = false;
            }

        }

        private void listBoxTables_Leave(object sender, EventArgs e)
        {
            // buttonDelete.Enabled = false;
        }
    }
}
