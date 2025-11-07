namespace Yora_Gallery
{
    partial class InOrOutDoorMsg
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
            this.btnInDoor = new System.Windows.Forms.Button();
            this.btnOutDoor = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnInDoor
            // 
            this.btnInDoor.Location = new System.Drawing.Point(130, 80);
            this.btnInDoor.Name = "btnInDoor";
            this.btnInDoor.Size = new System.Drawing.Size(75, 29);
            this.btnInDoor.TabIndex = 5;
            this.btnInDoor.Text = "داخلي";
            this.btnInDoor.UseVisualStyleBackColor = true;
            this.btnInDoor.Click += new System.EventHandler(this.btnInDoor_Click);
            // 
            // btnOutDoor
            // 
            this.btnOutDoor.Location = new System.Drawing.Point(32, 80);
            this.btnOutDoor.Name = "btnOutDoor";
            this.btnOutDoor.Size = new System.Drawing.Size(75, 29);
            this.btnOutDoor.TabIndex = 4;
            this.btnOutDoor.Text = "شحن";
            this.btnOutDoor.UseVisualStyleBackColor = true;
            this.btnOutDoor.Click += new System.EventHandler(this.btnOutDoor_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-1, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 34);
            this.label1.TabIndex = 3;
            this.label1.Text = "طلب داخلي ام طلب شحن؟";
            // 
            // InOrOutDoorMsg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(239, 118);
            this.Controls.Add(this.btnInDoor);
            this.Controls.Add(this.btnOutDoor);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "InOrOutDoorMsg";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.InOrOutDoorMsg_FormClosed);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.InOrOutDoorMsg_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnInDoor;
        private System.Windows.Forms.Button btnOutDoor;
        private System.Windows.Forms.Label label1;
    }
}