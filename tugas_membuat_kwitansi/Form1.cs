using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tugas_membuat_kwitansi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            int no_kwitansi = Convert.ToInt32(textBox3.Text);
            string penerima = textBox1.Text;
            string penyetor = textBox5.Text;
            int jumlah_uang = Convert.ToInt32(textBox2.Text);
            DateTime tanggal = dateTimePicker1.Value;
            string untuk_pembayaran = textBox4.Text;

            Form3 kwitansiPembayaran = new Form3();
            kwitansiPembayaran.no_kwitansi = no_kwitansi;
            kwitansiPembayaran.penerima = penerima;
            kwitansiPembayaran.penyetor = penyetor;
            kwitansiPembayaran.jumlah_uang = jumlah_uang;
            kwitansiPembayaran.tanggal = tanggal;
            kwitansiPembayaran.untuk_pembayaran = untuk_pembayaran;
            kwitansiPembayaran.Show();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
