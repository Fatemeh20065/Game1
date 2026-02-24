using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnmain_MouseClick(object sender, MouseEventArgs e)
        {
            timer1.Enabled = true;
            Button btn = (Button)sender;
            if (btn.BackColor == Color.DarkGreen)
            {
                btn.Visible = false;
                lblgolde.Text = (int.Parse(lblgolde.Text) - 1).ToString();
            }
            else
            {
                timer1.Enabled = false;
                if (MessageBox.Show("تو بازنده ای","stop",MessageBoxButtons.OK,MessageBoxIcon.Error) == DialogResult.OK)
                {
                    this.Close();
                }
                
            }
            if (lblgolde.Text == "0")
            {
                timer1.Enabled = false;
                MessageBox.Show("تو برنده ای","stop",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lbltime.Text = "0";
            Random rnd = new Random();
            int numofblue = 0;
            foreach (Button btn in panel1.Controls)
            {
                if (rnd.Next(0, 2) == 0)
                {
                    btn.BackColor = Color.DarkGreen;
                    numofblue++;
                }
            }
            lblgolde.Text = numofblue.ToString();
        }
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            lbltime.Text = (int.Parse(lbltime.Text) + 1).ToString();
        }
    }
}
