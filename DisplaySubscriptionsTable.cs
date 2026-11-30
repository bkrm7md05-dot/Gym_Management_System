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
    public partial class DisplaySubscriptionsTable : Form
    {
        public DisplaySubscriptionsTable()
        {
            InitializeComponent();
        }

        private void DisplaySubscriptionsTable_Load(object sender, EventArgs e)
        {
            dgvSubscriptionsTable.DataSource = clsSubscription.GetAllSubscriptions();
            
        }
    }
}
