using System;
using System.Windows.Forms;

namespace LatihanXIIRPL1
{
    public partial class FormMenuUtama : Form
    {
        public FormMenuUtama()
        {
            InitializeComponent();

            // Hubungkan event handler
            bukuToolStripMenuItem.Click += bukuToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
        }

        private void FormMenuUtama_Load(object sender, EventArgs e)
        {
            // Bisa ditambahkan logika lain saat form utama load
        }

        private void bukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // buka form DataBuku
            DataBuku formBuku = new DataBuku();
            formBuku.ShowDialog(); // Show() kalau mau non-modal
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit(); // keluar dari aplikasi
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
