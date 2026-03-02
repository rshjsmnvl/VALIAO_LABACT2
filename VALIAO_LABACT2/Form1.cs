using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VALIAO_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = new Bitmap(ofd.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Transfers values to ListBoxes
            listBox1.Items.Add(txtCourseNumber.Text);
            listBox2.Items.Add(txtCourseCode.Text);
            listBox3.Items.Add(txtCourseDesc.Text);
            listBox4.Items.Add(txtUnitLec.Text);
            listBox5.Items.Add(txtUnitLab.Text);
            listBox6.Items.Add(txtCreditUnits.Text);
            listBox7.Items.Add(txtTime.Text);
            listBox8.Items.Add(txtDay.Text);

            // Transfers values from Mid TextBoxes to Bottom TextBoxes
            txtTotalLab.Text = txtLab.Text;
            txtTotalCiscoLab.Text = txtCiscoLab.Text;
            txtTotalExamBooklet.Text = txtExamBooklet.Text;

            txtTotalUnits.Text = txtUnits.Text;
            txtTotalTuition.Text = txtTuition.Text;
            txtTotalMisc.Text = txtMisc.Text;

            // Total Other School Fees
            double labFee, ciscoFee, bookletFee;

            double.TryParse(txtTotalLab.Text, out labFee);
            double.TryParse(txtTotalCiscoLab.Text, out ciscoFee);
            double.TryParse(txtTotalExamBooklet.Text, out bookletFee);

            double OtherFeesResult = labFee + ciscoFee + bookletFee;
            txtTotalOtherFee.Text = OtherFeesResult.ToString("N2");

            // Total Tuition and Fees (Grand Total)
            double tuition, misc;

            double.TryParse(txtTuition.Text, out tuition);
            double.TryParse(txtMisc.Text, out misc);

            double txtTuitionFees = tuition + misc + OtherFeesResult;
            txtGrandTotal.Text = txtTuitionFees.ToString("N2");

            // Informs the user
            MessageBox.Show("Record Added Successfully and Fees Calculated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] programs = {
                "BS Civil Engineering",
                "BS Electrical Engineering",
                "BS Mechanical Engineering",
                "BS Computer Engineering",
                "BS Electronics Engineering"
            };

            // Inserts data into the ComboBox
            comboBoxPrograms.Items.AddRange(programs);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
