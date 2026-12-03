using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ServerMonitor
{
    public partial class FormMinimizeDisplay : Form
    {

        public static FormMinimizeDisplay Instance;
        public FormMinimizeDisplay()
        {
            InitializeComponent();
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = this.labelShowTemp.BackColor;
            this.menuStrip1.BackColor = this.menuStrip1.BackColor;
            this.TransparencyKey = this.labelShowTemp.BackColor;
            this.TransparencyKey = this.menuStrip1.BackColor;
            Instance = this;
        }

        private string systemtemp;

        public string Temperature
        {
            get => systemtemp;
            set
            {
                systemtemp = value;

                if (InvokeRequired)
                {
                    Invoke(() => labelShowTemp.Text = value);
                }
                else
                {
                    labelShowTemp.Text = value;
                }
            }
        }

        void setChecked(int checkcolor)
        {
            blackToolStripMenuItem.Checked = false;
            blueToolStripMenuItem.Checked = false;
            redToolStripMenuItem.Checked = false;
            greenToolStripMenuItem.Checked = false;
            yellowToolStripMenuItem.Checked = false;
            grayToolStripMenuItem.Checked = false;
            whiteToolStripMenuItem.Checked = false;

            blackToolStripMenuItem.Enabled= true;
            blueToolStripMenuItem.Enabled = true;
            redToolStripMenuItem.Enabled = true;
            greenToolStripMenuItem.Enabled = true;
            yellowToolStripMenuItem.Enabled = true;
            grayToolStripMenuItem.Enabled = true;
            whiteToolStripMenuItem.Enabled = true;
            switch (checkcolor)
            {
                case 1:
                    blackToolStripMenuItem.Checked = true;
                    blackToolStripMenuItem.Enabled = false;
                    break;
                case 2:
                    blueToolStripMenuItem.Checked = true;
                    blueToolStripMenuItem.Enabled = false;
                    break;
                case 3:
                    redToolStripMenuItem.Checked = true;
                    redToolStripMenuItem.Enabled = false;
                    break;
                case 4:
                    greenToolStripMenuItem.Checked = true;
                    greenToolStripMenuItem.Enabled = false;
                    break;
                case 5:
                    yellowToolStripMenuItem.Checked = true;
                    yellowToolStripMenuItem.Enabled = false;
                    break;
                case 6:
                    grayToolStripMenuItem.Checked = true;
                    grayToolStripMenuItem.Enabled = false;
                    break;
                case 7:
                    whiteToolStripMenuItem.Checked = true;
                    whiteToolStripMenuItem.Enabled = false;
                    break;
            }
        }
        private void FormMinimizeDisplay_Load(object sender, EventArgs e)
        {
            labelShowTemp.Text = FormMain.temperatureData;
        }

        private void blackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.Black;
            setChecked(1);
        }

        private void blueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.Blue;
            setChecked(2);
        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.Red;
            setChecked(3);
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.Green;
            setChecked(4);
        }

        private void yellowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.Yellow;
            setChecked(5);
        }

        private void grayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.Gray;
            setChecked(6);
        }

        private void whiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelShowTemp.ForeColor = Color.White;
            setChecked(7);
        }
    }
}
