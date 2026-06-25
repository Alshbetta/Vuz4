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
    public partial class Personal : Form
    {
        public Personal()
        {
            InitializeComponent();
        }

        private void personalBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.personalBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void Personal_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Posts". При необходимости она может быть перемещена или удалена.
            this.postsTableAdapter.Fill(this.football_clubDataSet.Posts);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Personal". При необходимости она может быть перемещена или удалена.
            this.personalTableAdapter.Fill(this.football_clubDataSet.Personal);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            personalBindingSource.Filter = "p_fname like '%" + textBox1.Text + "%' or p_sname like '%" + textBox1.Text + "%' or p_patronym like '%" + textBox1.Text + "%'";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Вы уверены что хотите удалить?", "Удаление", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString);
                SqlCommand cmd = new SqlCommand("Empty", myConnection);

                cmd.CommandText = "DELETE FROM Personal WHERE id_personal = @id;";
                cmd.Parameters.AddWithValue("id", personalDataGridView.Rows[personalDataGridView.CurrentCell.RowIndex].Cells[0].Value.ToString());
                myConnection.Open();
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                myConnection.Close();

                this.personalTableAdapter.Fill(this.football_clubDataSet.Personal);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EditPersonal f = new EditPersonal(personalDataGridView.Rows[personalDataGridView.CurrentCell.RowIndex].Cells[0].Value.ToString());
            f.ShowDialog();

            this.personalTableAdapter.Fill(this.football_clubDataSet.Personal);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EditPersonal f = new EditPersonal("0");
            f.ShowDialog();

            this.personalTableAdapter.Fill(this.football_clubDataSet.Personal);
        }
    }
}
