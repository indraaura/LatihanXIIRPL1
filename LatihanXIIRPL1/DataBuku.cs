using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LatihanXIIRPL1
{
    public partial class DataBuku : Form
    {
        public DataBuku()
        {
            InitializeComponent();
        }

        // fungsi untuk load ulang data dari database
        private void refreshData()
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root");

            try
            {
                conn.Open();
                string query = "SELECT * FROM buku ORDER BY id DESC";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvBuku.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database mysql error : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // kosongkan textbox setelah simpan
        private void clearTextBox()
        {
            txtID.Clear();
            txtISBN.Clear();
            txtPengarang.Clear();
            txtJudulBuku.Clear();
            txtPenerbit.Clear();
            txtTahunTerbit.Clear();
        }

        private void DataBuku_Load(object sender, EventArgs e)
        {
            refreshData(); // langsung load data saat form dibuka
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            DialogResult pilihan = MessageBox.Show("Tutup Form?", "Konfirmasi", MessageBoxButtons.YesNo);

            if (pilihan == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Validasi input
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("ISBN tidak boleh kosong");
                txtISBN.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPengarang.Text))
            {
                MessageBox.Show("Pengarang tidak boleh kosong");
                txtPengarang.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtJudulBuku.Text))
            {
                MessageBox.Show("Judul Buku tidak boleh kosong");
                txtJudulBuku.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPenerbit.Text))
            {
                MessageBox.Show("Penerbit tidak boleh kosong");
                txtPenerbit.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTahunTerbit.Text))
            {
                MessageBox.Show("Tahun Terbit tidak boleh kosong");
                txtTahunTerbit.Focus();
                return;
            }

            // Koneksi ke database
            MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root");

            try
            {
                conn.Open();
                string query = "INSERT INTO buku (isbn, pengarang, judul_buku, penerbit, tahun_terbit) " +
                               "VALUES (@isbn, @pengarang, @judul_buku, @penerbit, @tahun_terbit)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@isbn", txtISBN.Text);
                cmd.Parameters.AddWithValue("@pengarang", txtPengarang.Text);
                cmd.Parameters.AddWithValue("@judul_buku", txtJudulBuku.Text);
                cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text);
                cmd.Parameters.AddWithValue("@tahun_terbit", txtTahunTerbit.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Simpan Berhasil!");
                refreshData(); // update DataGridView
                clearTextBox(); // kosongkan textbox
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Database mysql error : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvBuku.SelectedRows.Count > 0)
            {
                string id = dgvBuku.SelectedRows[0].Cells["id"].Value.ToString();

                DialogResult pilihan = MessageBox.Show("Yakin ingin menghapus data ini?",
                                                       "Konfirmasi Hapus",
                                                       MessageBoxButtons.YesNo,
                                                       MessageBoxIcon.Question);

                if (pilihan == DialogResult.Yes)
                {
                    MySqlConnection conn = new MySqlConnection("server=localhost;database=dbperpustakaan;uid=root");
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM buku WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Data berhasil dihapus!");
                        refreshData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Server Database mysql error : " + ex.Message);
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu.");
            }
        }

        private void dgvBuku_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // opsional: bisa diisi kalau mau klik data lalu tampil di textbox
        }
    }
}
