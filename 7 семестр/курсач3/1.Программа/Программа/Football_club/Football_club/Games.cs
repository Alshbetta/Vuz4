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
    public partial class Games : Form
    {
        public Games()
        {
            InitializeComponent();
        }

        private void gamesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.gamesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void Games_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Clubs". При необходимости она может быть перемещена или удалена.
            this.clubsTableAdapter.Fill(this.football_clubDataSet.Clubs);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Tournament". При необходимости она может быть перемещена или удалена.
            this.tournamentTableAdapter.Fill(this.football_clubDataSet.Tournament);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Positions". При необходимости она может быть перемещена или удалена.
            this.positionsTableAdapter.Fill(this.football_clubDataSet.Positions);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Players". При необходимости она может быть перемещена или удалена.
            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Squad". При необходимости она может быть перемещена или удалена.
            this.squadTableAdapter.Fill(this.football_clubDataSet.Squad);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Games". При необходимости она может быть перемещена или удалена.
            this.gamesTableAdapter.Fill(this.football_clubDataSet.Games);

        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.squadBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);
        }
    }
}
