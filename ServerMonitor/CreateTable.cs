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
    public partial class FormCreateTable : Form
    {
        public FormCreateTable()
        {
            InitializeComponent();
        }

        MySqlConnection conn = new MySqlConnection(FormMain.connString);
        string addTable, checkString2;
        private void FormCreateTable_Load(object sender, EventArgs e)
        {

        }

        private void buttonOk_Click(object sender, EventArgs e)
        {

            addTable = textBoxCreate.Text;

            conn.Open();
            checkString2 = "create table " + addTable + " like statusinfo;";
            MySqlCommand command = new MySqlCommand(checkString2, conn);
            MySqlDataReader reader = command.ExecuteReader();
            conn.Close();

            conn.Open();
            checkString2 = "insert into " + addTable + " " + FormMain.checkString;
            Clipboard.SetText(checkString2);
            MySqlCommand command2 = new MySqlCommand(checkString2, conn);
            MySqlDataReader reader2 = command2.ExecuteReader();
            conn.Close();
            MessageBox.Show("Table " + addTable + " was created.");
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBoxCreate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.Handled = !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && (!char.IsSeparator(e.KeyChar) && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)))
            {
                MessageBox.Show("Only letters and numbers are allowed!");
            }
        }
    }
}
