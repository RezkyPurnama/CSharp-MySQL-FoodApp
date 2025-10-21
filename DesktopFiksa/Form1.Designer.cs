using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DesktopFiksa
{

    public partial class Form1 : Form
    {
        private koneksidatabase databaseconnection;
        private DataTable dataTable;
        private string connectionString = "Server=localhost;Database=db_makanan;User ID=root;Password=";

        public Form1()
        {
            InitializeComponent();
            databaseconnection = new koneksidatabase();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Panggil metode untuk melakukan operasi MySQL saat formulir dimuat
            PerformMySQLOperations();
        }

        private void PerformMySQLOperations()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("Terhubung ke MySQL!");

                    // Perform your MySQL operations here

                    // Example: Execute a simple query
                    string query = "SELECT * FROM makanan;";
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    // Create a DataTable to hold the data
                    dataTable = new DataTable();

                    // Load data into DataTable
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dataTable);
                    }

                    // Bind DataTable to a DataGridView or another control
                    dataGridView1.DataSource = dataTable;

                    // Set kolom ID menjadi tidak terlihat di DataGridView
                    dataGridView1.Columns["id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Fungsi ini akan dijalankan saat tombol diklik
            try
            {
                // Menggunakan nilai dari TextBox yang diinputkan oleh pengguna
                string namaBaru = textBoxnama.Text;
                string jenisBaru = textBoxjenis.Text;
                double hargaBaru = Convert.ToDouble(textBoxharga.Text); // Sesuaikan dengan tipe data kolom

                // Misalnya, kita akan menambahkan data baru ke dalam DataTable
                DataRow newRow = dataTable.NewRow();
                newRow["nama"] = namaBaru;
                newRow["jenis"] = jenisBaru;
                newRow["harga"] = hargaBaru;

                dataTable.Rows.Add(newRow);

                // Refresh DataGridView
                dataGridView1.Refresh();

                // Simpan data ke database
                SaveDataToDatabase(newRow);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void SaveDataToDatabase(DataRow dataRow)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Misalnya, kita akan menyimpan data ke dalam tabel makanan
                    string query = "INSERT INTO makanan (nama, jenis, harga) VALUES (@nama, @jenis, @harga)";
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    // Parameterisasi nilai
                    cmd.Parameters.AddWithValue("@nama", dataRow["nama"]);
                    cmd.Parameters.AddWithValue("@jenis", dataRow["jenis"]);
                    cmd.Parameters.AddWithValue("@harga", dataRow["harga"]);

                    // Jalankan pernyataan SQL INSERT
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxjenis_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
