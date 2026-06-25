using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Football_club
{
    public partial class Clubs : Form
    {
        public Clubs()
        {
            InitializeComponent();
        }

        private void clubsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.clubsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void Clubs_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.League". При необходимости она может быть перемещена или удалена.
            this.leagueTableAdapter.Fill(this.football_clubDataSet.League);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Clubs". При необходимости она может быть перемещена или удалена.
            this.clubsTableAdapter.Fill(this.football_clubDataSet.Clubs);

        }
    }
}
