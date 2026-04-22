using System;
using System.Windows.Forms;

namespace ProiectPAWPAW
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form1 f = new Form1();
            f.ShowDialog();

            this.Close();
        }

        private void FormStart_Load(object sender, EventArgs e)
        {
        }

    }
}
