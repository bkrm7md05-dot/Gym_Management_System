namespace MyGymFullProject
{
    partial class DisplaySubscriptionsTable
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvSubscriptionsTable = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubscriptionsTable)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSubscriptionsTable
            // 
            this.dgvSubscriptionsTable.AllowUserToAddRows = false;
            this.dgvSubscriptionsTable.AllowUserToDeleteRows = false;
            this.dgvSubscriptionsTable.AllowUserToOrderColumns = true;
            this.dgvSubscriptionsTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSubscriptionsTable.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvSubscriptionsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubscriptionsTable.Location = new System.Drawing.Point(4, 40);
            this.dgvSubscriptionsTable.Name = "dgvSubscriptionsTable";
            this.dgvSubscriptionsTable.ReadOnly = true;
            this.dgvSubscriptionsTable.RowHeadersWidth = 51;
            this.dgvSubscriptionsTable.RowTemplate.Height = 24;
            this.dgvSubscriptionsTable.Size = new System.Drawing.Size(824, 505);
            this.dgvSubscriptionsTable.TabIndex = 0;
            // 
            // DisplaySubscriptionsTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(828, 319);
            this.Controls.Add(this.dgvSubscriptionsTable);
            this.Name = "DisplaySubscriptionsTable";
            this.Text = "Subscriptions Details";
            this.Load += new System.EventHandler(this.DisplaySubscriptionsTable_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubscriptionsTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSubscriptionsTable;
    }
}