using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ServerMonitor
{
    public partial class FormStorageLogs : Form
    {
        public FormStorageLogs()
        {
            InitializeComponent();
        }

        private void FormStorageLogs_Load(object sender, EventArgs e)
        {
            System.IO.StreamReader sr = new System.IO.StreamReader(FormMain.selectedLogFile);
            richTextBoxShowLog.Text = sr.ReadToEnd();
            sr.Close();
            trackBarTextSize.Value = 1;
            toolStripStatusLabelFile.Text = "Log File: " + FormMain.selectedLogFile + " is selected.";
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void trackBarTextSize_SizeChanged(object sender, EventArgs e)
        {
            switch (trackBarTextSize.Value)
            {
                case 8:
                    labelTextSize.Text = "Text Size: Small";
                    richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 8);
                    break;
                case 10:
                    labelTextSize.Text = "Text Size: Medium";
                    richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 10);
                    break;
                case 12:
                    labelTextSize.Text = "Text Size: Large";
                    richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 12);
                    break;
            }
        }

        private void trackBarTextSize_ValueChanged(object sender, EventArgs e)
        {
            switch (trackBarTextSize.Value)
            {
                case 0:
                    labelTextSize.Text = "Text Size: Small";
                    richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 8);
                    break;
                case 1:
                    labelTextSize.Text = "Text Size: Medium";
                    richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 10);
                    break;
                case 2:
                    labelTextSize.Text = "Text Size: Large";
                    richTextBoxShowLog.Font = new Font(richTextBoxShowLog.SelectionFont.FontFamily, 12);
                    break;
            }
        }
    }
}
