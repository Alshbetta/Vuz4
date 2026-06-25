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
    public partial class EditPersonal : Form
    {
        string ID;
        public EditPersonal(string id)
        {
            InitializeComponent();
            ID = id;            
        }

        private void EditPersonal_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Personal". При необходимости она может быть перемещена или удалена.
            this.personalTableAdapter.Fill(this.football_clubDataSet.Personal);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "football_clubDataSet.Posts". При необходимости она может быть перемещена или удалена.
            this.postsTableAdapter.Fill(this.football_clubDataSet.Posts);

            if (ID == "0")
            { personalBindingSource.AddNew(); }
            else
            { personalBindingSource.Filter = "id_personal = " + ID; }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.personalBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.football_clubDataSet);
            Close();
        }
    }
}
