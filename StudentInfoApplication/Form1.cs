using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInfoApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblID_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtFirst.Text == "" || txtLast.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            StudentInfo student = new StudentInfo(
                txtID.Text,
                txtFirst.Text,
                txtLast.Text
            );

            lstID.Items.Add(student.StudentID);
            lstFirst.Items.Add(student.FirstName);
            lstLast.Items.Add(student.LastName);

            txtID.Clear();
            txtFirst.Clear();
            txtLast.Clear();
    }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
            "Are you sure you want to clear all data?",
            "Confirm",
            MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                lstID.Items.Clear();
                lstFirst.Items.Clear();
                lstLast.Items.Clear();
            }
        }
    }
}
