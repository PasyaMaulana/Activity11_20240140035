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

namespace CRUDMahasiswaADO
{
    public partial class FormTanggalMasuk : Form
    {
        static string connectionString = @"Data Source=PASYA\PASYA;Initial Catalog=DBAkademikADO;User ID=sa;Password=040707";

        SqlConnection conn = new SqlConnection(connectionString);
        SqlDataAdapter da;
        DataTable dtMahasiswa;

        RekapMahasiswa rekapMahasiswa= new RekapMahasiswa();

        string prodi { get; set; }
        DateTime tglmasuk { get; set; }


        public FormTanggalMasuk(string Prodi, DateTime TglMasuk)
        {
            InitializeComponent();

            prodi = Prodi;
            tglmasuk = TglMasuk;

            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                SqlCommand cmd = new SqlCommand("sp_Report", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@inProdi", prodi);
                cmd.Parameters.AddWithValue("@inTglMsuk", tglmasuk.Year);

                da = new SqlDataAdapter(cmd);

                dtMahasiswa = new DataTable();
                da.Fill(dtMahasiswa);

                conn.Close();

                rekapMahasiswa.SetDataSource(dtMahasiswa);
                crystalReportViewer1.ReportSource = rekapMahasiswa;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                //simpanLog(ex.Message);
                MessageBox.Show("Gagal load data: " + ex.Message);
            }

        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void FormTanggalMasuk_Load(object sender, EventArgs e)
        {

        }
    }
}
