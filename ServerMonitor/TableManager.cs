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
            checkString = "select table_name as listtables from information_schema.tables where table_schema = DATABASE() and table_name like 'table%';";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                listBoxTables.Items.Add(reader.GetString("listtables"));
            }

        }
    }
}
