using IN_OUT.INOUT;
using IN_OUT.Master;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IN_OUT
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }


        private void LoadFormInPanel(Form frm)
        {
            panel1.Controls.Clear();      // close/remove all open forms
            frm.TopLevel = false;          // important
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panel1.Controls.Add(frm);
            frm.Show();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

            LoadFormInPanel(new Dashboard());
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            // Exit the application
            Application.Exit();
        }

        private void aDDToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new AddParty());
        }

        private void modifyToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ModifyParty());
        }

        private void listToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ListParty());
        }

        private void addToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new AddJob());
        }

        private void modifyToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ModifyJob());
        }

        private void listToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ListJob());
        }

        private void aDDToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new AddOUT());
        }

        private void mODIFYToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ModifyOUT());
        }

        private void lISTToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ListOUT());
        }

        private void aDDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new AddIN());
        }

        private void mODIFYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ModifyIN());
        }

        private void lISTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ListIN());
        }
    }
}
