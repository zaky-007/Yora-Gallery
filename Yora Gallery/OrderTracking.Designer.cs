namespace Yora_Gallery
{
    partial class OrderTracking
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
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.rjBtnCharge = new Yora_Gallery.RJButton();
            this.rjBtnCollect = new Yora_Gallery.RJButton();
            this.rjBtnBack = new Yora_Gallery.RJButton();
            this.panel8 = new System.Windows.Forms.Panel();
            this.radioAll = new System.Windows.Forms.RadioButton();
            this.radioNotDelevered = new System.Windows.Forms.RadioButton();
            this.radioDelevered = new System.Windows.Forms.RadioButton();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerPhoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chargeCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderTrackingSelectionBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderTrackingSelectionBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.panel6.Controls.Add(this.panel5);
            this.panel6.Location = new System.Drawing.Point(12, 12);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1008, 78);
            this.panel6.TabIndex = 8;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.Controls.Add(this.rjBtnCharge);
            this.panel5.Controls.Add(this.rjBtnCollect);
            this.panel5.Controls.Add(this.rjBtnBack);
            this.panel5.Controls.Add(this.panel8);
            this.panel5.Controls.Add(this.comboBox2);
            this.panel5.Controls.Add(this.comboBox1);
            this.panel5.Controls.Add(this.label1);
            this.panel5.Location = new System.Drawing.Point(13, 14);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(980, 53);
            this.panel5.TabIndex = 2;
            this.panel5.Paint += new System.Windows.Forms.PaintEventHandler(this.panel5_Paint);
            // 
            // rjBtnCharge
            // 
            this.rjBtnCharge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnCharge.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnCharge.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnCharge.BorderRadius = 20;
            this.rjBtnCharge.BorderSize = 0;
            this.rjBtnCharge.FlatAppearance.BorderSize = 0;
            this.rjBtnCharge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rjBtnCharge.ForeColor = System.Drawing.Color.White;
            this.rjBtnCharge.Location = new System.Drawing.Point(198, 5);
            this.rjBtnCharge.Name = "rjBtnCharge";
            this.rjBtnCharge.Size = new System.Drawing.Size(78, 40);
            this.rjBtnCharge.TabIndex = 7;
            this.rjBtnCharge.Text = "شحن";
            this.rjBtnCharge.TextColor = System.Drawing.Color.White;
            this.rjBtnCharge.UseVisualStyleBackColor = false;
            this.rjBtnCharge.Click += new System.EventHandler(this.rjBtnCharge_Click);
            // 
            // rjBtnCollect
            // 
            this.rjBtnCollect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnCollect.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnCollect.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnCollect.BorderRadius = 20;
            this.rjBtnCollect.BorderSize = 0;
            this.rjBtnCollect.FlatAppearance.BorderSize = 0;
            this.rjBtnCollect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rjBtnCollect.ForeColor = System.Drawing.Color.White;
            this.rjBtnCollect.Location = new System.Drawing.Point(114, 5);
            this.rjBtnCollect.Name = "rjBtnCollect";
            this.rjBtnCollect.Size = new System.Drawing.Size(78, 40);
            this.rjBtnCollect.TabIndex = 6;
            this.rjBtnCollect.Text = "تحصيل";
            this.rjBtnCollect.TextColor = System.Drawing.Color.White;
            this.rjBtnCollect.UseVisualStyleBackColor = false;
            this.rjBtnCollect.Click += new System.EventHandler(this.rjBtnCollect_Click);
            // 
            // rjBtnBack
            // 
            this.rjBtnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnBack.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnBack.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.rjBtnBack.BorderRadius = 20;
            this.rjBtnBack.BorderSize = 0;
            this.rjBtnBack.FlatAppearance.BorderSize = 0;
            this.rjBtnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rjBtnBack.ForeColor = System.Drawing.Color.White;
            this.rjBtnBack.Location = new System.Drawing.Point(3, 5);
            this.rjBtnBack.Name = "rjBtnBack";
            this.rjBtnBack.Size = new System.Drawing.Size(78, 40);
            this.rjBtnBack.TabIndex = 5;
            this.rjBtnBack.Text = "رجوع";
            this.rjBtnBack.TextColor = System.Drawing.Color.White;
            this.rjBtnBack.UseVisualStyleBackColor = false;
            this.rjBtnBack.Click += new System.EventHandler(this.rjBtnBack_Click);
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.radioAll);
            this.panel8.Controls.Add(this.radioNotDelevered);
            this.panel8.Controls.Add(this.radioDelevered);
            this.panel8.Enabled = false;
            this.panel8.Location = new System.Drawing.Point(303, 3);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(239, 46);
            this.panel8.TabIndex = 3;
            // 
            // radioAll
            // 
            this.radioAll.AutoSize = true;
            this.radioAll.Font = new System.Drawing.Font("Microsoft Uighur", 12F);
            this.radioAll.Location = new System.Drawing.Point(181, 8);
            this.radioAll.Name = "radioAll";
            this.radioAll.Size = new System.Drawing.Size(46, 27);
            this.radioAll.TabIndex = 4;
            this.radioAll.TabStop = true;
            this.radioAll.Text = "الكل";
            this.radioAll.UseVisualStyleBackColor = true;
            this.radioAll.CheckedChanged += new System.EventHandler(this.radioAll_CheckedChanged);
            // 
            // radioNotDelevered
            // 
            this.radioNotDelevered.AutoSize = true;
            this.radioNotDelevered.Font = new System.Drawing.Font("Microsoft Uighur", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioNotDelevered.Location = new System.Drawing.Point(6, 9);
            this.radioNotDelevered.Name = "radioNotDelevered";
            this.radioNotDelevered.Size = new System.Drawing.Size(81, 27);
            this.radioNotDelevered.TabIndex = 3;
            this.radioNotDelevered.TabStop = true;
            this.radioNotDelevered.Text = "لم يتم الشحن";
            this.radioNotDelevered.UseVisualStyleBackColor = true;
            this.radioNotDelevered.CheckedChanged += new System.EventHandler(this.radioNotDelevered_CheckedChanged);
            // 
            // radioDelevered
            // 
            this.radioDelevered.AutoSize = true;
            this.radioDelevered.Font = new System.Drawing.Font("Microsoft Uighur", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioDelevered.Location = new System.Drawing.Point(102, 8);
            this.radioDelevered.Name = "radioDelevered";
            this.radioDelevered.Size = new System.Drawing.Size(66, 27);
            this.radioDelevered.TabIndex = 1;
            this.radioDelevered.TabStop = true;
            this.radioDelevered.Text = "تم الشحن";
            this.radioDelevered.UseVisualStyleBackColor = true;
            this.radioDelevered.CheckedChanged += new System.EventHandler(this.radioDelevered_CheckedChanged);
            // 
            // comboBox2
            // 
            this.comboBox2.Enabled = false;
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "الطلبات المدفوعة",
            "الطلبات غير المدفوعة"});
            this.comboBox2.Location = new System.Drawing.Point(568, 9);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboBox2.Size = new System.Drawing.Size(155, 28);
            this.comboBox2.TabIndex = 2;
            this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "طلبات الشحن",
            "طلبات داخلي",
            "طلب محدد",
            "مبيعات اليوم"});
            this.comboBox1.Location = new System.Drawing.Point(729, 9);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboBox1.Size = new System.Drawing.Size(137, 28);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(903, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "بحث";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(181)))), ((int)(((byte)(244)))));
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(12, 104);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1116, 492);
            this.panel1.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(12, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1089, 465);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1,
            this.idDataGridViewTextBoxColumn,
            this.customerNameDataGridViewTextBoxColumn,
            this.customerAddress,
            this.customerPhoneDataGridViewTextBoxColumn,
            this.orderDateDataGridViewTextBoxColumn,
            this.totalDataGridViewTextBoxColumn,
            this.chargeCost,
            this.status,
            this.Column1,
            this.rest});
            this.dataGridView1.DataSource = this.orderTrackingSelectionBindingSource1;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.Control;
            this.dataGridView1.Location = new System.Drawing.Point(3, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView1.Size = new System.Drawing.Size(1083, 459);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "isSelected";
            this.dataGridViewCheckBoxColumn1.HeaderText = "";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            this.dataGridViewCheckBoxColumn1.Width = 20;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Width = 50;
            // 
            // customerNameDataGridViewTextBoxColumn
            // 
            this.customerNameDataGridViewTextBoxColumn.DataPropertyName = "customerName";
            this.customerNameDataGridViewTextBoxColumn.HeaderText = "اسم العميل";
            this.customerNameDataGridViewTextBoxColumn.Name = "customerNameDataGridViewTextBoxColumn";
            this.customerNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.customerNameDataGridViewTextBoxColumn.Width = 130;
            // 
            // customerAddress
            // 
            this.customerAddress.DataPropertyName = "customerAddress";
            this.customerAddress.HeaderText = "عنوان";
            this.customerAddress.Name = "customerAddress";
            this.customerAddress.Width = 200;
            // 
            // customerPhoneDataGridViewTextBoxColumn
            // 
            this.customerPhoneDataGridViewTextBoxColumn.DataPropertyName = "customerPhone";
            this.customerPhoneDataGridViewTextBoxColumn.HeaderText = "هاتف";
            this.customerPhoneDataGridViewTextBoxColumn.Name = "customerPhoneDataGridViewTextBoxColumn";
            this.customerPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.customerPhoneDataGridViewTextBoxColumn.Width = 90;
            // 
            // orderDateDataGridViewTextBoxColumn
            // 
            this.orderDateDataGridViewTextBoxColumn.DataPropertyName = "orderDate";
            this.orderDateDataGridViewTextBoxColumn.HeaderText = "تاريخ";
            this.orderDateDataGridViewTextBoxColumn.Name = "orderDateDataGridViewTextBoxColumn";
            this.orderDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.orderDateDataGridViewTextBoxColumn.Width = 130;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            this.totalDataGridViewTextBoxColumn.DataPropertyName = "total";
            this.totalDataGridViewTextBoxColumn.HeaderText = "إجمالي";
            this.totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            this.totalDataGridViewTextBoxColumn.ReadOnly = true;
            this.totalDataGridViewTextBoxColumn.Width = 70;
            // 
            // chargeCost
            // 
            this.chargeCost.DataPropertyName = "chargeCost";
            this.chargeCost.HeaderText = "تكلفة الشحن";
            this.chargeCost.Name = "chargeCost";
            this.chargeCost.Width = 90;
            // 
            // status
            // 
            this.status.DataPropertyName = "status";
            this.status.HeaderText = "الحالة";
            this.status.Name = "status";
            this.status.Width = 110;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "payed";
            this.Column1.HeaderText = "المدفوع";
            this.Column1.Name = "Column1";
            this.Column1.Width = 70;
            // 
            // rest
            // 
            this.rest.DataPropertyName = "rest";
            this.rest.HeaderText = "المتبقي";
            this.rest.Name = "rest";
            this.rest.Width = 70;
            // 
            // orderTrackingSelectionBindingSource1
            // 
            this.orderTrackingSelectionBindingSource1.DataSource = typeof(Yora_Gallery.ShippingOrder);
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = global::Yora_Gallery.Properties.Resources._78480535_2690471294376258_3222865646995898368_n2;
            this.panel3.Location = new System.Drawing.Point(1031, 1);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(97, 97);
            this.panel3.TabIndex = 9;
            // 
            // OrderTracking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(133)))), ((int)(((byte)(193)))));
            this.ClientSize = new System.Drawing.Size(1138, 609);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderTracking";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.OrderTracking_FormClosed);
            this.Load += new System.EventHandler(this.OrderTracking_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OrderTracking_KeyDown);
            this.panel6.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderTrackingSelectionBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.RadioButton radioNotDelevered;
        private System.Windows.Forms.RadioButton radioDelevered;
        private System.Windows.Forms.DataGridViewCheckBoxColumn isSelectedDataGridViewCheckBoxColumn;
        private System.Windows.Forms.BindingSource orderTrackingSelectionBindingSource1;
        private System.Windows.Forms.RadioButton radioAll;
        private RJButton rjBtnBack;
        private RJButton rjBtnCollect;
        private RJButton rjBtnCharge;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerPhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn chargeCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn rest;
    }
}