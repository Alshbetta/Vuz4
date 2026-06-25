using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Football_club
{
    public partial class ZapolnennostKluba : Form
    {
        public ZapolnennostKluba()
        {
            InitializeComponent();
        }

        private static DataTable GetData(string query)
        {
            string constr = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    return dt;
                }
            }
        }

        private void ZapolnennostKluba_Load(object sender, EventArgs e)
        {
            string query = "SELECT p.p_name, COUNT(s.id_squad) as cnt"
                +" FROM Positions p LEFT JOIN Squad s ON s.id_position = p.id_position"
                +" GROUP BY p.p_name";
            DataTable dt = GetData(query);

            string[] x = (from p in dt.AsEnumerable()
                          orderby p.Field<string>("p_name") ascending
                          select p.Field<string>("p_name")).ToArray();

            int[] y = (from p in dt.AsEnumerable()
                       orderby p.Field<string>("p_name") ascending
                       select p.Field<int>("cnt")).ToArray();

            chart1.Series[0].Points.DataBindXY(x, y);
            chart1.Legends[0].Enabled = true;
            chart1.ChartAreas[0].Area3DStyle.Enable3D = true;
        }
    }
}
