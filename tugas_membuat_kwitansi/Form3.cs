using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tugas_membuat_kwitansi
{
    public partial class Form3 : Form
    {
        public int no_kwitansi;
        public string penerima;
        public string penyetor;
        public int jumlah_uang;
        public DateTime tanggal;
        public string untuk_pembayaran;

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox1.Text = no_kwitansi.ToString();
            textBox6.Text = penyetor;
            textBox2.Text = penerima;
            textBox3.Text = jumlah_uang.ToString();
            textBox4.Text = untuk_pembayaran;
            textBox5.Text = tanggal.ToString("dd/MM/yyyy"); ;
            label13.Text = jumlah_uang.ToString();
            label14.Text = penerima;
            label16.Text = penyetor;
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelKwitansi_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.Black, 1))
            {
                e.Graphics.DrawLine(pen, -100, 60, 800, 60);

                e.Graphics.DrawLine(pen, 48, 255, 150, 255);

                e.Graphics.DrawLine(pen, 48, 255, 150, 255);
            }
        }

        private void label13_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                button2.Visible = false;

                panelKwitansi.PerformLayout();
                panelKwitansi.Refresh();
                Application.DoEvents();

                foreach(Control ctrl in panelKwitansi.Controls)
                {
                    ctrl.Update();

                    if(ctrl is Label lbl && lbl.Text.Contains("...."))
                    {
                        lbl.BackColor = Color.Transparent;
                        lbl.Parent = panelKwitansi;
                    }

                    PrintDocument pd = new PrintDocument();
                    pd.PrintPage += (s, ev) =>
                    {
                        using (Bitmap bmp = new Bitmap(panelKwitansi.Width, panelKwitansi.Height)) {

                            panelKwitansi.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));

                            float pageWidth = ev.PageBounds.Width;
                            float pageHeight = ev.PageBounds.Height;
                            float scale = Math.Min(pageWidth / bmp.Width, pageHeight / bmp.Height);

                            float scaledWidth = bmp.Width * scale;
                            float scaledHeight = bmp.Height * scale;

                            float x = (pageWidth - scaledWidth) / 2;
                            float y = 20;

                            ev.Graphics.DrawImage(bmp, x, y, scaledWidth, scaledHeight);
                        }
                    };

                    pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    pd.PrinterSettings.PrintFileName = @"D:\OneDrive\Gambar\kwitansi-pembayaran.pdf";
                    pd.PrinterSettings.PrintToFile = true;

                    pd.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                    pd.DefaultPageSettings.Landscape = false;


                    pd.Print();

                    MessageBox.Show("Kwirtansi berhasil dicetak ke PDF." , "Sukses" , MessageBoxButtons.OK , MessageBoxIcon.Information);
                }
            } catch(Exception ex)
            {
                MessageBox.Show("Gagal mencetak kwitansi. ERROR" + ex.Message , "Gagal" , MessageBoxButtons.OK , MessageBoxIcon.Error);
            } finally
            {
                               button2.Visible = true;
            }

        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click_1(object sender, EventArgs e)
        {

        }

        private void label15_Click_1(object sender, EventArgs e)
        {

        }
    }
}
