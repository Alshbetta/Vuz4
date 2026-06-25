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
    public partial class PhysProcedures : Form
    {
        public PhysProcedures()
        {
            InitializeComponent();
        }

        private void phys_proceduresBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.phys_proceduresBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

        }

        private void PhysProcedures_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Players". При необходимости она может быть перемещена или удалена.
            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Personal". При необходимости она может быть перемещена или удалена.
            this.personalTableAdapter.Fill(this.football_clubDataSet.Personal);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Phys_procedures". При необходимости она может быть перемещена или удалена.
            this.phys_proceduresTableAdapter.Fill(this.football_clubDataSet.Phys_procedures);

        }

        private void phys_proceduresDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
