using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public partial class frmApplicationTypesList : Form
    {
        public frmApplicationTypesList()
        {
            InitializeComponent();
        }

        private void frmApplicationTypesList_Load(object sender, EventArgs e)
        {
            dgvApplicationTypes.DataSource = clsApplicationTypes.GetAllApplicationTypes();
            lbApplicationTypeNumber.Text= dgvApplicationTypes.Rows.Count.ToString();

            if (dgvApplicationTypes.Rows.Count>0)
            {
                dgvApplicationTypes.Columns[0].Width = 120;
                dgvApplicationTypes.Columns[1].Width = 250;
                dgvApplicationTypes.Columns[2].Width = 120;

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUpdateApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmApplicationTypesList_Load(null, null);
        }
    }
}
