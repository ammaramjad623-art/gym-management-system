namespace GYM_management_system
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.AddMember = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button5 = new System.Windows.Forms.Button();
            this.PaymentMember = new System.Windows.Forms.Button();
            this.DeleteMember = new System.Windows.Forms.Button();
            this.UpdateMember = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.BackBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1243, 888);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // AddMember
            // 
            this.AddMember.BackColor = System.Drawing.SystemColors.Highlight;
            this.AddMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddMember.Location = new System.Drawing.Point(294, 22);
            this.AddMember.Name = "AddMember";
            this.AddMember.Size = new System.Drawing.Size(171, 61);
            this.AddMember.TabIndex = 6;
            this.AddMember.Text = "Add Member";
            this.AddMember.UseVisualStyleBackColor = false;
            this.AddMember.Click += new System.EventHandler(this.AddMember_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.PaymentMember);
            this.panel1.Controls.Add(this.DeleteMember);
            this.panel1.Controls.Add(this.UpdateMember);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.AddMember);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1243, 111);
            this.panel1.TabIndex = 7;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(1177, 3);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(63, 52);
            this.button5.TabIndex = 12;
            this.button5.Text = "X";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // PaymentMember
            // 
            this.PaymentMember.BackColor = System.Drawing.SystemColors.Highlight;
            this.PaymentMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentMember.Location = new System.Drawing.Point(881, 22);
            this.PaymentMember.Name = "PaymentMember";
            this.PaymentMember.Size = new System.Drawing.Size(171, 61);
            this.PaymentMember.TabIndex = 11;
            this.PaymentMember.Text = "Payment";
            this.PaymentMember.UseVisualStyleBackColor = false;
            this.PaymentMember.Click += new System.EventHandler(this.PaymentMember_Click);
            // 
            // DeleteMember
            // 
            this.DeleteMember.BackColor = System.Drawing.SystemColors.Highlight;
            this.DeleteMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteMember.Location = new System.Drawing.Point(689, 22);
            this.DeleteMember.Name = "DeleteMember";
            this.DeleteMember.Size = new System.Drawing.Size(171, 61);
            this.DeleteMember.TabIndex = 10;
            this.DeleteMember.Text = "Update/Delete";
            this.DeleteMember.UseVisualStyleBackColor = false;
            this.DeleteMember.Click += new System.EventHandler(this.DeleteMember_Click);
            // 
            // UpdateMember
            // 
            this.UpdateMember.BackColor = System.Drawing.SystemColors.Highlight;
            this.UpdateMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateMember.Location = new System.Drawing.Point(492, 22);
            this.UpdateMember.Name = "UpdateMember";
            this.UpdateMember.Size = new System.Drawing.Size(171, 61);
            this.UpdateMember.TabIndex = 9;
            this.UpdateMember.Text = "View Member";
            this.UpdateMember.UseVisualStyleBackColor = false;
            this.UpdateMember.Click += new System.EventHandler(this.UpdateMember_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(12, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(111, 84);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // BackBtn
            // 
            this.BackBtn.BackColor = System.Drawing.SystemColors.Highlight;
            this.BackBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackBtn.Location = new System.Drawing.Point(0, 693);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(171, 78);
            this.BackBtn.TabIndex = 8;
            this.BackBtn.Text = "BACK";
            this.BackBtn.UseVisualStyleBackColor = false;
            this.BackBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1243, 888);
            this.Controls.Add(this.BackBtn);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button AddMember;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button PaymentMember;
        private System.Windows.Forms.Button DeleteMember;
        private System.Windows.Forms.Button UpdateMember;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button BackBtn;
    }
}