using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace belajar
{
    public partial class MainForm : Form
    {
        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=Firmansyah01.;Database=MariBelajar_db";
        private NpgsqlConnection conn;
        private string sql;
        private NpgsqlCommand cmd;

        public MainForm()
        {
            InitializeComponent();

            btn_Insert.Click += btn_Insert_Click;
            btn_Edit.Click += btn_Edit_Click;
            btn_Delete.Click += btn_Delete_Click;
            btn_Load.Click += btn_Load_Click;

            dgvData.CellClick += dgvData_CellClick;
        }

        // ========================= LOAD DATA =========================
        private void btn_Load_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    sql = @"SELECT id_karyawan, nama, id_jabatan 
                            FROM karyawan";

                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvData.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Load: " + ex.Message);
            }
        }

        // ========================= INSERT =========================
        private void btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();

                sql = "INSERT INTO karyawan (nama, id_jabatan) VALUES (@nama, @jabatan)";

                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", txt_nama.Text);
                cmd.Parameters.AddWithValue("@jabatan", txt_jabatan.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Inserted!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message);
            }
        }

        // ========================= UPDATE =========================
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dulu!");
                return;
            }

            string id = dgvData.SelectedRows[0].Cells["id_karyawan"].Value.ToString();

            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();

                sql = @"UPDATE karyawan 
                        SET nama=@nama, id_jabatan=@jabatan 
                        WHERE id_karyawan=@id";

                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", txt_nama.Text);
                cmd.Parameters.AddWithValue("@jabatan", txt_jabatan.Text);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Updated!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        // ========================= DELETE =========================
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dulu!");
                return;
            }

            string id = dgvData.SelectedRows[0].Cells["id_karyawan"].Value.ToString();

            if (MessageBox.Show("Yakin delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();

                sql = "DELETE FROM karyawan WHERE id_karyawan=@id";

                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Deleted!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        // ========================= GRID CLICK =========================
        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_nama.Text = dgvData.Rows[e.RowIndex].Cells["nama"].Value.ToString();
                txt_jabatan.Text = dgvData.Rows[e.RowIndex].Cells["id_jabatan"].Value.ToString();
            }
        }


        // You can leave your unused event handlers here
        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }

        private void btn_Insert_Click_1(object sender, EventArgs e)
        {

        }
    }
}
