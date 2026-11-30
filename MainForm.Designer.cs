namespace MyGymFullProject
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.dgvGetAllTrainees = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.deleteThisTraineeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editThisTraineeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddNewTrainee = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGetAllTrainees)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvGetAllTrainees
            // 
            this.dgvGetAllTrainees.AllowUserToAddRows = false;
            this.dgvGetAllTrainees.AllowUserToDeleteRows = false;
            this.dgvGetAllTrainees.AllowUserToResizeColumns = false;
            this.dgvGetAllTrainees.AllowUserToResizeRows = false;
            this.dgvGetAllTrainees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGetAllTrainees.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvGetAllTrainees.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvGetAllTrainees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGetAllTrainees.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvGetAllTrainees.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvGetAllTrainees.Location = new System.Drawing.Point(0, 145);
            this.dgvGetAllTrainees.Name = "dgvGetAllTrainees";
            this.dgvGetAllTrainees.RowHeadersWidth = 51;
            this.dgvGetAllTrainees.RowTemplate.Height = 24;
            this.dgvGetAllTrainees.Size = new System.Drawing.Size(1820, 631);
            this.dgvGetAllTrainees.StandardTab = true;
            this.dgvGetAllTrainees.TabIndex = 0;
            this.dgvGetAllTrainees.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGetAllTrainees_CellContentClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deleteThisTraineeToolStripMenuItem,
            this.editThisTraineeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(205, 52);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // deleteThisTraineeToolStripMenuItem
            // 
            this.deleteThisTraineeToolStripMenuItem.Name = "deleteThisTraineeToolStripMenuItem";
            this.deleteThisTraineeToolStripMenuItem.Size = new System.Drawing.Size(204, 24);
            this.deleteThisTraineeToolStripMenuItem.Text = "Delete This Trainee";
            this.deleteThisTraineeToolStripMenuItem.Click += new System.EventHandler(this.deleteThisTraineeToolStripMenuItem_Click);
            // 
            // editThisTraineeToolStripMenuItem
            // 
            this.editThisTraineeToolStripMenuItem.Name = "editThisTraineeToolStripMenuItem";
            this.editThisTraineeToolStripMenuItem.Size = new System.Drawing.Size(204, 24);
            this.editThisTraineeToolStripMenuItem.Text = "Edit This Trainee";
            this.editThisTraineeToolStripMenuItem.Click += new System.EventHandler(this.editThisTraineeToolStripMenuItem_Click);
            // 
            // btnAddNewTrainee
            // 
            this.btnAddNewTrainee.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewTrainee.Location = new System.Drawing.Point(1170, 46);
            this.btnAddNewTrainee.Name = "btnAddNewTrainee";
            this.btnAddNewTrainee.Size = new System.Drawing.Size(211, 82);
            this.btnAddNewTrainee.TabIndex = 1;
            this.btnAddNewTrainee.Text = "Add New Trainee";
            this.btnAddNewTrainee.UseVisualStyleBackColor = true;
            this.btnAddNewTrainee.Click += new System.EventHandler(this.btnAddNewTrainee_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnAddNewTrainee);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1820, 145);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(211, 98);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(183, 30);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label1.Font = new System.Drawing.Font("Stencil", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(464, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(573, 95);
            this.label1.TabIndex = 3;
            this.label1.Text = "HAMMAR GYM";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "TraineeID",
            "First Name",
            "Last Name",
            "Phone",
            "Email"});
            this.comboBox1.Location = new System.Drawing.Point(40, 98);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(150, 24);
            this.comboBox1.TabIndex = 4;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Info;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Search Here:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1820, 776);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvGetAllTrainees);
            this.Name = "MainForm";
            this.Text = "Main Screen";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGetAllTrainees)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvGetAllTrainees;
        private System.Windows.Forms.Button btnAddNewTrainee;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem deleteThisTraineeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editThisTraineeToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
    }
}

