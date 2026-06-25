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
    public partial class Trainings : Form
    {
        public Trainings()
        {
            InitializeComponent();
        }

        private void trainingsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.trainingsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);

            this.training_presenceTableAdapter.Fill(this.football_clubDataSet.training_presence);
        }

        private void Trainings_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Players". При необходимости она может быть перемещена или удалена.
            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.training_presence". При необходимости она может быть перемещена или удалена.
            this.training_presenceTableAdapter.Fill(this.football_clubDataSet.training_presence);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Trainings". При необходимости она может быть перемещена или удалена.
            this.trainingsTableAdapter.Fill(this.football_clubDataSet.Trainings);

        }

        private void Trainings_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Validate();
            this.training_presenceBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);
        }
    }
}
