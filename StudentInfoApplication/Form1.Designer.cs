namespace StudentInfoApplication
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.lblFname = new System.Windows.Forms.Label();
            this.lblIDlist = new System.Windows.Forms.Label();
            this.lblFnameLst = new System.Windows.Forms.Label();
            this.lblLnameLst = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtLast = new System.Windows.Forms.TextBox();
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.lstID = new System.Windows.Forms.ListBox();
            this.lstFirst = new System.Windows.Forms.ListBox();
            this.lstLast = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Felix Titling", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.HotPink;
            this.label1.Location = new System.Drawing.Point(133, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(343, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Information";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(38, 89);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(100, 21);
            this.lblID.TabIndex = 1;
            this.lblID.Text = "Student ID*";
            this.lblID.Click += new System.EventHandler(this.lblID_Click);
            // 
            // lblLname
            // 
            this.lblLname.AutoSize = true;
            this.lblLname.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLname.Location = new System.Drawing.Point(211, 89);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(99, 21);
            this.lblLname.TabIndex = 2;
            this.lblLname.Text = "Last Name*";
            // 
            // lblFname
            // 
            this.lblFname.AutoSize = true;
            this.lblFname.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFname.Location = new System.Drawing.Point(384, 89);
            this.lblFname.Name = "lblFname";
            this.lblFname.Size = new System.Drawing.Size(101, 21);
            this.lblFname.TabIndex = 3;
            this.lblFname.Text = "First Name*";
            // 
            // lblIDlist
            // 
            this.lblIDlist.AutoSize = true;
            this.lblIDlist.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDlist.Location = new System.Drawing.Point(43, 176);
            this.lblIDlist.Name = "lblIDlist";
            this.lblIDlist.Size = new System.Drawing.Size(95, 21);
            this.lblIDlist.TabIndex = 4;
            this.lblIDlist.Text = "Student ID:";
            // 
            // lblFnameLst
            // 
            this.lblFnameLst.AutoSize = true;
            this.lblFnameLst.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFnameLst.Location = new System.Drawing.Point(214, 176);
            this.lblFnameLst.Name = "lblFnameLst";
            this.lblFnameLst.Size = new System.Drawing.Size(96, 21);
            this.lblFnameLst.TabIndex = 5;
            this.lblFnameLst.Text = "First Name:";
            // 
            // lblLnameLst
            // 
            this.lblLnameLst.AutoSize = true;
            this.lblLnameLst.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLnameLst.Location = new System.Drawing.Point(384, 176);
            this.lblLnameLst.Name = "lblLnameLst";
            this.lblLnameLst.Size = new System.Drawing.Size(94, 21);
            this.lblLnameLst.TabIndex = 6;
            this.lblLnameLst.Text = "Last Name:";
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(42, 113);
            this.txtID.Multiline = true;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(167, 23);
            this.txtID.TabIndex = 7;
            // 
            // txtLast
            // 
            this.txtLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLast.Location = new System.Drawing.Point(215, 113);
            this.txtLast.Multiline = true;
            this.txtLast.Name = "txtLast";
            this.txtLast.Size = new System.Drawing.Size(167, 23);
            this.txtLast.TabIndex = 8;
            // 
            // txtFirst
            // 
            this.txtFirst.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirst.Location = new System.Drawing.Point(388, 113);
            this.txtFirst.Multiline = true;
            this.txtFirst.Name = "txtFirst";
            this.txtFirst.Size = new System.Drawing.Size(167, 23);
            this.txtFirst.TabIndex = 9;
            // 
            // lstID
            // 
            this.lstID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstID.FormattingEnabled = true;
            this.lstID.ItemHeight = 16;
            this.lstID.Location = new System.Drawing.Point(42, 200);
            this.lstID.Name = "lstID";
            this.lstID.Size = new System.Drawing.Size(167, 164);
            this.lstID.TabIndex = 10;
            // 
            // lstFirst
            // 
            this.lstFirst.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstFirst.FormattingEnabled = true;
            this.lstFirst.ItemHeight = 16;
            this.lstFirst.Location = new System.Drawing.Point(215, 200);
            this.lstFirst.Name = "lstFirst";
            this.lstFirst.Size = new System.Drawing.Size(167, 164);
            this.lstFirst.TabIndex = 11;
            // 
            // lstLast
            // 
            this.lstLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstLast.FormattingEnabled = true;
            this.lstLast.ItemHeight = 16;
            this.lstLast.Location = new System.Drawing.Point(388, 200);
            this.lstLast.Name = "lstLast";
            this.lstLast.Size = new System.Drawing.Size(167, 164);
            this.lstLast.TabIndex = 12;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.PaleVioletRed;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(473, 142);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(82, 31);
            this.button1.TabIndex = 13;
            this.button1.Text = "Submit";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Sitka Small", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(473, 379);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(82, 31);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(594, 490);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lstLast);
            this.Controls.Add(this.lstFirst);
            this.Controls.Add(this.lstID);
            this.Controls.Add(this.txtFirst);
            this.Controls.Add(this.txtLast);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblLnameLst);
            this.Controls.Add(this.lblFnameLst);
            this.Controls.Add(this.lblIDlist);
            this.Controls.Add(this.lblFname);
            this.Controls.Add(this.lblLname);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label lblFname;
        private System.Windows.Forms.Label lblIDlist;
        private System.Windows.Forms.Label lblFnameLst;
        private System.Windows.Forms.Label lblLnameLst;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtLast;
        private System.Windows.Forms.TextBox txtFirst;
        private System.Windows.Forms.ListBox lstID;
        private System.Windows.Forms.ListBox lstFirst;
        private System.Windows.Forms.ListBox lstLast;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnClear;
    }
}

