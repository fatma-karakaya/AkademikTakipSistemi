using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AkademikTakipSistemi
{
    public partial class Form1 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Server=.\SQLEXPRESS;Database=AkademikTakipDB;Integrated Security=True;");

        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Dersler", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvDersler.DataSource = dt;
            dgvDersler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDersler.Columns["DersID"].FillWeight = 35;
            dgvDersler.Columns["DersAdi"].FillWeight = 130;
            dgvDersler.Columns["Kredi"].FillWeight = 55;
            dgvDersler.Columns["Vize"].FillWeight = 45;
            dgvDersler.Columns["Final"].FillWeight = 45;
            dgvDersler.Columns["Ortalama"].FillWeight = 85;
            dgvDersler.Columns["HarfNotu"].FillWeight = 85;
            dgvDersler.Columns["DersID"].HeaderText = "ID";
            dgvDersler.Columns["DersAdi"].HeaderText = "Ders Adı";
            dgvDersler.Columns["HarfNotu"].HeaderText = "Harf Notu";

            double toplamPuan = 0;
            int toplamKredi = 0;

            foreach (DataRow satir in dt.Rows)
            {
                int kredi = Convert.ToInt32(satir["Kredi"]);
                double ortalama = Convert.ToDouble(satir["Ortalama"]);
                toplamPuan += (ortalama / 25.0) * kredi;
                toplamKredi += kredi;
            }

            double agno = toplamKredi > 0 ? toplamPuan / toplamKredi : 0;
            lblAgno.Text = "AGNO: " + agno.ToString("0.00");

            dgvDersler.EnableHeadersVisualStyles = false;
            dgvDersler.BorderStyle = BorderStyle.None;
            dgvDersler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDersler.GridColor = Color.FromArgb(226, 232, 240);
            dgvDersler.BackgroundColor = Color.White;
            dgvDersler.RowHeadersVisible = false;

            dgvDersler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDersler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 122, 183);
            dgvDersler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDersler.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 122, 183);
            dgvDersler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvDersler.ColumnHeadersHeight = 36;

            dgvDersler.DefaultCellStyle.BackColor = Color.White;
            dgvDersler.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvDersler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 242, 252);
            dgvDersler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dgvDersler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvDersler.RowTemplate.Height = 32;

            foreach (DataGridViewRow satir in dgvDersler.Rows)
            {
                if (satir.Cells["HarfNotu"].Value != null)
                {
                    string harf = satir.Cells["HarfNotu"].Value.ToString();
                    if (harf == "FF")
                    {
                        satir.Cells["HarfNotu"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                        satir.Cells["HarfNotu"].Style.SelectionForeColor = Color.FromArgb(220, 38, 38);
                        satir.Cells["HarfNotu"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                    else if (harf == "AA" || harf == "BB")
                    {
                        satir.Cells["HarfNotu"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                        satir.Cells["HarfNotu"].Style.SelectionForeColor = Color.FromArgb(22, 163, 74);
                        satir.Cells["HarfNotu"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();

            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;

            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;

            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string dersAdi = txtDersAdi.Text.Trim();
            if (string.IsNullOrEmpty(dersAdi))
            {
                MessageBox.Show("Lütfen ders adını girin.");
                txtDersAdi.Focus();
                return;
            }

            if (!int.TryParse(txtKredi.Text, out int kredi) || kredi <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir kredi sayısı girin.");
                txtKredi.Focus();
                return;
            }

            if (!int.TryParse(txtVize.Text, out int vize) || vize < 0 || vize > 100)
            {
                MessageBox.Show("Vize notu 0 ile 100 arasında bir sayı olmalıdır.");
                txtVize.Focus();
                return;
            }

            if (!int.TryParse(txtFinal.Text, out int final) || final < 0 || final > 100)
            {
                MessageBox.Show("Final notu 0 ile 100 arasında bir sayı olmalıdır.");
                txtFinal.Focus();
                return;
            }

            double ortalama = (vize * 0.4) + (final * 0.6);
            string harfNotu = "";

            if (final < 50)
            {
                harfNotu = "FF";
            }
            else if (ortalama >= 85)
            {
                harfNotu = "AA";
            }
            else if (ortalama >= 75)
            {
                harfNotu = "BB";
            }
            else if (ortalama >= 50)
            {
                harfNotu = "CC";
            }
            else
            {
                harfNotu = "FF";
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Dersler (DersAdi, Kredi, Vize, Final, Ortalama, HarfNotu) VALUES (@p1, @p2, @p3, @p4, @p5, @p6)", baglanti);
            komut.Parameters.AddWithValue("@p1", dersAdi);
            komut.Parameters.AddWithValue("@p2", kredi);
            komut.Parameters.AddWithValue("@p3", vize);
            komut.Parameters.AddWithValue("@p4", final);
            komut.Parameters.AddWithValue("@p5", ortalama);
            komut.Parameters.AddWithValue("@p6", harfNotu);
            komut.ExecuteNonQuery();
            baglanti.Close();

            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtDersAdi.Clear();
            txtKredi.Clear();
            txtVize.Clear();
            txtFinal.Clear();
            txtDersAdi.Focus();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvDersler.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvDersler.SelectedRows[0].Cells["DersID"].Value);

                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM Dersler WHERE DersID = @id", baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
                baglanti.Close();

                Listele();
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz satırı seçin.");
            }
        }
    }
}