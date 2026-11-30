using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TraineesBusinessLayer;

namespace MyGymFullProject
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }
        private void _FillTrainees()
        {
            dgvGetAllTrainees.DataSource = clsTrainee.GetAllTrainees();
        }
        private void dgvGetAllTrainees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _FillTrainees();

        }

        private void _LoadData()
        {


            dgvGetAllTrainees.DataSource = clsTrainee.Search(txtSearch.Text, comboBox1.Text);
            
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            _FillTrainees();
        }

     private void deleteThisTraineeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = (int)dgvGetAllTrainees.CurrentRow.Cells[0].Value;
            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا المتدرب؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsTrainee.DeleteTrainee(id))
                {
                    MessageBox.Show("تم الحذف بنجاح!");
                    _FillTrainees();
                }
                else
                {
                    MessageBox.Show("فشلت عملية الحذف.");
                }
            }


        }

        private void editThisTraineeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new AddEditForm((int)dgvGetAllTrainees.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _FillTrainees();
        }

        private void btnAddNewTrainee_Click(object sender, EventArgs e)
        {
            Form frm = new AddEditForm(-1);
            frm.ShowDialog();
            _FillTrainees();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
