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
    public partial class AddEditForm : Form
    {
        private enum enMode { Add = 0, Update = 1 };

        private enMode _Mode;

        private clsTrainee _Trainee;
        private int _TraineeID;


        public AddEditForm(int id)
        {
            InitializeComponent();

            _TraineeID = id;
            if (_TraineeID != -1)
            {
                _Mode = enMode.Update;

            }
            else { _Mode = enMode.Add; }
                
        }

        private void _FillSubscriptions()
        {

            

            cbSubscriptions.DataSource = clsSubscription.GetAllSubscriptions();
            cbSubscriptions.ValueMember = "ID";
            cbSubscriptions.DisplayMember = "SubscriptionName";

            

        
        }
        private void _LoadData()
        {

            _FillSubscriptions();
            cbSubscriptions.SelectedIndex = 0;

            if (_Mode == enMode.Add)
            {       
                
                

                lblFormAddress.Text = "Add New Trainee";
                _Trainee = new clsTrainee();
                _Mode = enMode.Update;
                return;
               
            }

            lblFormAddress.Text = "Edit Trainee";
            lblTraineeID.Text = _TraineeID.ToString();
            _Trainee = clsTrainee.Find(_TraineeID);

            txtFirstName.Text = _Trainee.firstName.ToString();
            txtLastName.Text = _Trainee.lastName.ToString();
            txtPhone.Text = _Trainee.phone.ToString();
            if (_Trainee.email != null)
            {
                txtEmail.Text = _Trainee.email.ToString();
            }

            // 
           
            // التحقق: هل المتدرب موجود؟
            if (_Trainee == null)
            {
                MessageBox.Show("خطأ: لم يتم العثور على بيانات المتدرب في قاعدة البيانات!");
                this.Close(); // أغلق النافذة إذا كان هناك خطأ
                return;
            }
            //cbSubscriptions.SelectedIndex = cbSubscriptions.FindString(clsSubscription.Find(_Trainee.SubscriptionID).subscriptionsName.ToString());

            var subscription = clsSubscription.Find(_Trainee.SubscriptionID);
            if (subscription != null)
            {
                cbSubscriptions.SelectedIndex = cbSubscriptions.FindString(subscription.subscriptionsName);
            }







        }

        private void AddEditForm_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            _Trainee.firstName = txtFirstName.Text;
            _Trainee.lastName= txtLastName.Text;
            _Trainee.phone = txtPhone.Text;
            
            if (txtEmail.Text != "")
            {
                _Trainee.email = txtEmail.Text;
            }
           
            _Trainee.SubscriptionID = (int)cbSubscriptions.SelectedValue;
           
            if (_Trainee.Save())
            {
                MessageBox.Show("The data Saved Successfully ");
                _Mode = enMode.Update;
                lblFormAddress.Text = "Edit Trainee";
                lblTraineeID.Text = _Trainee.ID.ToString();

            }
            else
            {
                MessageBox.Show("The data Saved Operation Failed !!! Trag Again,,, ");
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbSubscriptions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmSubscriptionDetails_Opening(object sender, CancelEventArgs e)
        {
           
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The hasty Subscription is A half of a month, Its Price = 75$ \n\nThe Phorma Subscription is A Three months, Its Price = 360$\n\nThe Monthly Subscription is month,  Its Price = 120$ \n\nThe Super Monthly Subscription is a Month including [CARDIO] all the month of a month,  Its Price = 180$\n\nThe Yearly Subscription is a year including[CARDIO] , Its Price = 1550$", "Subscriptions Details", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        Form frm = new DisplaySubscriptionsTable();
        private void btnDisplaySubscriptionsTable_Click(object sender, EventArgs e)
        {
            
            frm.ShowDialog();

        }
    }
}
