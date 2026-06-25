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
    public partial class EditPlayer : Form
    {
        string ID;

        public EditPlayer(string id)
        {
            InitializeComponent();
            ID = id;
        }

        private void EditPlayer_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Players". При необходимости она может быть перемещена или удалена.
            this.playersTableAdapter.Fill(this.football_clubDataSet.Players);

            if (ID == "0")
            { playersBindingSource.AddNew(); }
            else
            { playersBindingSource.Filter = "id_player = " + ID; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.playersBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);
            Close();
        }
    }
}
