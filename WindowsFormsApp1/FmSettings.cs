using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FmSettings : Form
    {
        public FmSettings()
        {
            InitializeComponent();
        }

        private void BtExit_Click(object sender, EventArgs e) // closes the form 
        {
            Close();
        }

        private void BtHowTP_Click(object sender, EventArgs e) // opens the how to play form
        {
            FmHowTP FmHowToPlay = new FmHowTP();
            FmHowToPlay.ShowDialog();
        }

    }
}
