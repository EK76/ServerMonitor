using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ServerMonitor
{
    public partial class StorageLogs : Form
    {
        public StorageLogs()
        {
            InitializeComponent();
        }

        void setTextSize(int size)
        {
            smallToolStripMenuItem.Checked = (size == 1);
            mediumToolStripMenuItem.Checked = (size == 2);
            largeToolStripMenuItem.Checked = (size == 3);
        }
        private void FormStorageLogs_Load(object sender, EventArgs e)
        {
            System.IO.StreamReader sr = new System.IO.StreamReader(FormMain.selectedLogFile);
            richTextBoxShowLog.Text = sr.ReadToEnd();
            sr.Close();
            mediumToolStripMenuItem.Checked = true;
            richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 10);
            toolStripStatusLabelFile.Text = "Log File: " + FormMain.selectedLogFile + " is selected.";
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void largeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 12);
            setTextSize(3);
        }

        private void smallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 8);
            setTextSize(1);
        }

        private void mediumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 10);
            setTextSize(2);
        }

        private void richTextBoxShowLog_SelectionChanged(object sender, EventArgs e)
        {
            copyToolStripMenuItem.Enabled = (richTextBoxShowLog.SelectionLength > 0);
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxShowLog.SelectAll();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(richTextBoxShowLog.SelectedText);
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                System.IO.StreamWriter sw = new System.IO.StreamWriter(saveFile.FileName);
                sw.Write(richTextBoxShowLog.Text);
                sw.Close();
            }
        }
    }
}
