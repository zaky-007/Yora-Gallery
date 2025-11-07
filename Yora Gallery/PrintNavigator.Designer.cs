namespace Yora_Gallery
{
    partial class PrintNavigator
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.اسمالمنتجDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.السعرDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.الكميةDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.الإجماليDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receiptBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.receiptBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.اسمالمنتجDataGridViewTextBoxColumn,
            this.السعرDataGridViewTextBoxColumn,
            this.الكميةDataGridViewTextBoxColumn,
            this.الإجماليDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.receiptBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(538, 150);
            this.dataGridView1.TabIndex = 1;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // اسمالمنتجDataGridViewTextBoxColumn
            // 
            this.اسمالمنتجDataGridViewTextBoxColumn.DataPropertyName = "اسم_المنتج";
            this.اسمالمنتجDataGridViewTextBoxColumn.HeaderText = "اسم_المنتج";
            this.اسمالمنتجDataGridViewTextBoxColumn.Name = "اسمالمنتجDataGridViewTextBoxColumn";
            // 
            // السعرDataGridViewTextBoxColumn
            // 
            this.السعرDataGridViewTextBoxColumn.DataPropertyName = "السعر";
            this.السعرDataGridViewTextBoxColumn.HeaderText = "السعر";
            this.السعرDataGridViewTextBoxColumn.Name = "السعرDataGridViewTextBoxColumn";
            // 
            // الكميةDataGridViewTextBoxColumn
            // 
            this.الكميةDataGridViewTextBoxColumn.DataPropertyName = "الكمية";
            this.الكميةDataGridViewTextBoxColumn.HeaderText = "الكمية";
            this.الكميةDataGridViewTextBoxColumn.Name = "الكميةDataGridViewTextBoxColumn";
            // 
            // الإجماليDataGridViewTextBoxColumn
            // 
            this.الإجماليDataGridViewTextBoxColumn.DataPropertyName = "الإجمالي";
            this.الإجماليDataGridViewTextBoxColumn.HeaderText = "الإجمالي";
            this.الإجماليDataGridViewTextBoxColumn.Name = "الإجماليDataGridViewTextBoxColumn";
            this.الإجماليDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receiptBindingSource
            // 
            this.receiptBindingSource.DataSource = typeof(Yora_Gallery.Receipt);
            // 
            // PrintNavigator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(10, 10);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PrintNavigator";
            this.Text = "PrintNavigator";
            this.Load += new System.EventHandler(this.PrintNavigator_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.receiptBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn اسمالمنتجDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn السعرDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn الكميةDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn الإجماليDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource receiptBindingSource;
    }
}