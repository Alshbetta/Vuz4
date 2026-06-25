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
    public partial class Tournament : Form
    {
        public Tournament()
        {
            InitializeComponent();
        }

        private void tournamentBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tournamentBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void Tournament_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Tournament". При необходимости она может быть перемещена или удалена.
            this.tournamentTableAdapter.Fill(this.football_clubDataSet.Tournament);

        }
    }
}
