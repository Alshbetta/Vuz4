using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Football_club
{
    public partial class Players : Form
    {
        public Players()
        {
            InitializeComponent();
        }

        private void playersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.playersBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void Players_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Players". При необходимости она может быть перемещена или удалена.
            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            playersBindingSource.Filter = "p_fname like '%" + textBox1.Text + "%' or p_sname like '%" + textBox1.Text + "%' or p_patronym like '%" + textBox1.Text + "%'";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EditPlayer f = new EditPlayer(playersDataGridView.Rows[playersDataGridView.CurrentCell.RowIndex].Cells[0].Value.ToString());
            f.ShowDialog();

            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EditPlayer f = new EditPlayer("0");
            f.ShowDialog();

            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Вы уверены что хотите удалить?", "Удаление", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString);
                SqlCommand cmd = new SqlCommand("Empty", myConnection);

                cmd.CommandText = "DELETE FROM Players WHERE id_player = @id;";
                cmd.Parameters.AddWithValue("id", playersDataGridView.Rows[playersDataGridView.CurrentCell.RowIndex].Cells[0].Value.ToString());
                myConnection.Open();
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                myConnection.Close();

                this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
            }
        }
    }
}
