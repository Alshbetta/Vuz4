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
    public partial class League : Form
    {
        public League()
        {
            InitializeComponent();
        }

        private void leagueBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.leagueBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void League_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.League". При необходимости она может быть перемещена или удалена.
            this.leagueTableAdapter.Fill(this.football_clubDataSet.League);

        }
    }
}
