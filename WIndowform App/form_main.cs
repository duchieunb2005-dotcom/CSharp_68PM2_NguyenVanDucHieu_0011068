using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WIndowform_App
{
    public partial class form_main : Form
    {
        public form_main()
        {
            InitializeComponent();
        }

        private void btn_qlsv_Click(object sender, EventArgs e)
        {
            UCQLSV ucqlsv = new UCQLSV();
            LoadUserControl(ucqlsv);

        }

        private void btn_qllh_Click(object sender, EventArgs e)
        {
            UCQLSV ucqllh = new UCQLSV();
            LoadUserControl(ucqllh);

        }

        private void LoadUserControl(UserControl uc)
        {
            panel_main.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel_main.Controls.Add(uc);

        }
    }
}
