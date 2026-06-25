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
    public partial class Injuries : Form
    {
        public Injuries()
        {
            InitializeComponent();
        }

        private void injuriesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.injuriesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void Injuries_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Players". При необходимости она может быть перемещена или удалена.
            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Injuries". При необходимости она может быть перемещена или удалена.
            this.injuriesTableAdapter.Fill(this.football_clubDataSet.Injuries);

        }
    }
}
