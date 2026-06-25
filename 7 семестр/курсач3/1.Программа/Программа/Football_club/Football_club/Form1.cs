using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;

namespace Football_club
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void клуюыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clubs f = new Clubs();
            f.ShowDialog();
        }

        private void позицииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Positions f = new Positions();
            f.ShowDialog();
        }

        private void должностиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dolzhnosti f = new Dolzhnosti();
            f.ShowDialog();
        }

        private void выхдToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void персоналToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Personal f = new Personal();
            f.ShowDialog();
        }

        private void лигиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            League f = new League();
            f.ShowDialog();
        }

        private void турнирыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Tournament f = new Tournament();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Players f = new Players();
            f.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Injuries f = new Injuries();
            f.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PhysProcedures f = new PhysProcedures();
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Games f = new Games();
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Trainings f = new Trainings();
            f.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ZapolnennostKluba f = new ZapolnennostKluba();
            f.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter();
            SqlCommand command = new SqlCommand("SELECT p_sname+' '+ p_fname+' '+p_patronym as ФИО"
                + " FROM dbo.Players"
                + " WHERE YEAR(p_date_end_contract) = YEAR(getdate())", conn);
            adapter.SelectCommand = command;
            adapter.Fill(dt);

            if (dt.Rows.Count == 0) { MessageBox.Show("Заканчивающихся контрактов нет"); return; }

            // создаем пустую книгу и объявляем переменные
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            foreach (DataColumn col in dt.Columns)
            {
                xlWorkSheet.Cells[1, dt.Columns.IndexOf(col) + 1] = col.ColumnName.ToString();
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    xlWorkSheet.Cells[dt.Rows.IndexOf(row) + 2, dt.Columns.IndexOf(col) + 1] = row[dt.Columns.IndexOf(col)];
                }
            }

            xlWorkSheet.Columns["A:A"].Hidden = true;

            //автовыравнивание колонок
            xlWorkSheet.Columns["A:A"].AutoFit();

            //границы таблицы
            Excel.Range xlWorkSheet_rng = xlWorkSheet.get_Range("A1", "A" + (dt.Rows.Count + 1).ToString());
            xlWorkSheet_rng.Borders.ColorIndex = 0;
            xlWorkSheet_rng.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            xlWorkSheet_rng.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

            //сделать первую строку жирной
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter();
            SqlCommand command = new SqlCommand("SELECT p.p_fname +' '+ p_sname+' '+p_patronym as ФИО, COUNT(id_phys_procedures) as 'Количество выполненных процедур'"
                +" FROM dbo.Personal p INNER JOIN dbo.Phys_procedures pp ON p.id_personal = pp.id_personal"
                +" WHERE month(pp_begin) = month(getdate()) and year(pp_begin) = year(getdate())"
                +" GROUP BY p.p_fname + ' ' + p_sname + ' ' + p_patronym", conn);
            adapter.SelectCommand = command;
            adapter.Fill(dt);

            if (dt.Rows.Count == 0) { MessageBox.Show("Физические процедуры в текущем месяце не производились!"); return; }

            // создаем пустую книгу и объявляем переменные
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            foreach (DataColumn col in dt.Columns)
            {
                xlWorkSheet.Cells[1, dt.Columns.IndexOf(col) + 1] = col.ColumnName.ToString();
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    xlWorkSheet.Cells[dt.Rows.IndexOf(row) + 2, dt.Columns.IndexOf(col) + 1] = row[dt.Columns.IndexOf(col)];
                }
            }

            xlWorkSheet.Columns["A:B"].Hidden = true;

            //автовыравнивание колонок
            xlWorkSheet.Columns["A:B"].AutoFit();

            //границы таблицы
            Excel.Range xlWorkSheet_rng = xlWorkSheet.get_Range("A1", "B" + (dt.Rows.Count + 1).ToString());
            xlWorkSheet_rng.Borders.ColorIndex = 0;
            xlWorkSheet_rng.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            xlWorkSheet_rng.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

            //сделать первую строку жирной
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter();
            SqlCommand command = new SqlCommand("SELECT t_name as Турнир, coalesce(SUM(Победы),0) as 'Всего побед', coalesce(SUM(Поражения),0) as 'Всего поражений', coalesce(SUM(Ничьи),0) as 'Всего ничьих',"
                +" coalesce(SUM(Победы), 0) + coalesce(SUM(Поражения), 0) + coalesce(SUM(Ничьи), 0) as 'Всего игр'"
                +" FROM("
                +" SELECT t.t_name, c.c_name,"
                +" case "
                +"     when g_visitor = 1 and g_goal_visitors > g_goal_home then 1"
                +"     when g_visitor = 0 and g_goal_visitors < g_goal_home then 1"
                +" end as Победы,"
                +" case "
                +"     when g_visitor = 1 and g_goal_visitors < g_goal_home then 1"
                +"     when g_visitor = 0 and g_goal_visitors > g_goal_home then 1"
                +" end as Поражения,"
                +" case "
                +"     when g_goal_visitors = g_goal_home then 1 end as Ничьи"
                +" FROM dbo.Games g INNER JOIN dbo.Tournament t ON t.id_tournament = g.id_tournament"
                +" INNER JOIN dbo.Clubs c ON c.id_club = g.id_club) MT"
                +" GROUP BY t_name", conn);
            adapter.SelectCommand = command;
            adapter.Fill(dt);
            
            // создаем пустую книгу и объявляем переменные
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            foreach (DataColumn col in dt.Columns)
            {
                xlWorkSheet.Cells[1, dt.Columns.IndexOf(col) + 1] = col.ColumnName.ToString();
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    xlWorkSheet.Cells[dt.Rows.IndexOf(row) + 2, dt.Columns.IndexOf(col) + 1] = row[dt.Columns.IndexOf(col)];
                }
            }

            xlWorkSheet.Columns["A:E"].Hidden = true;

            //автовыравнивание колонок
            xlWorkSheet.Columns["A:E"].AutoFit();

            //границы таблицы
            Excel.Range xlWorkSheet_rng = xlWorkSheet.get_Range("A1", "E" + (dt.Rows.Count + 1).ToString());
            xlWorkSheet_rng.Borders.ColorIndex = 0;
            xlWorkSheet_rng.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            xlWorkSheet_rng.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

            //сделать первую строку жирной
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter();
            SqlCommand command = new SqlCommand("select ФИО, [Количество игр], [Количество тренировок], [Количество процедур] , COALESCE(sum([Дней травмирован]),0) AS 'Дней травмирован'"
                +" from("
                +" SELECT p_sname + ' ' + p_fname + ' ' + p_patronym as ФИО,"
                +" COUNT(id_squad) as 'Количество игр',"
                +" COUNT(id_training_presence) as 'Количество тренировок',"
                +" COUNT(id_phys_procedures) as 'Количество процедур',"
                +" case"
                +"     when i_date_ok IS null then SUM(DATEDIFF(day, i_date_begin, getdate()))"
                +"     when i_date_ok IS NOT NULL then SUM(DATEDIFF(day, i_date_begin, i_date_ok))"
                +" end as 'Дней травмирован'"
                +" FROM dbo.Players p"
                +" LEFT JOIN dbo.Squad s ON s.id_player = p.id_player"
                +" LEFT JOIN dbo.training_presence tp ON tp.id_player = p.id_player"
                +" LEFT JOIN dbo.Phys_procedures pp ON pp.id_player = p.id_player"
                +" LEFT JOIN dbo.Injuries i ON i.id_player = p.id_player"
                +" GROUP BY p_sname + ' ' + p_fname + ' ' + p_patronym, i_date_ok) T"
                +" group by ФИО, [Количество игр], [Количество тренировок], [Количество процедур]", conn);
            adapter.SelectCommand = command;
            adapter.Fill(dt);

            // создаем пустую книгу и объявляем переменные
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            foreach (DataColumn col in dt.Columns)
            {
                xlWorkSheet.Cells[1, dt.Columns.IndexOf(col) + 1] = col.ColumnName.ToString();
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    xlWorkSheet.Cells[dt.Rows.IndexOf(row) + 2, dt.Columns.IndexOf(col) + 1] = row[dt.Columns.IndexOf(col)];
                }
            }

            xlWorkSheet.Columns["A:E"].Hidden = true;

            //автовыравнивание колонок
            xlWorkSheet.Columns["A:E"].AutoFit();

            //границы таблицы
            Excel.Range xlWorkSheet_rng = xlWorkSheet.get_Range("A1", "E" + (dt.Rows.Count + 1).ToString());
            xlWorkSheet_rng.Borders.ColorIndex = 0;
            xlWorkSheet_rng.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            xlWorkSheet_rng.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

            //сделать первую строку жирной
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter();
            SqlCommand command = new SqlCommand("SELECT t.t_name as Тренировка, "
                +" CONVERT(CHAR(10), t.t_begin, 104) as День,"
                +" CONVERT(CHAR(5), t.t_begin, 8) as Начало,"
                +" CONVERT(CHAR(5), t.t_end, 8) as Конец,"
                +" COUNT(id_training_presence) as 'Количество тренировок',"
                +" (SELECT COUNT(id_training_presence) FROM training_presence tp1 WHERE tp_was = 1) as Присутсвовало,"
                +" (SELECT COUNT(id_training_presence) FROM training_presence tp1 WHERE tp_was = 0) as Отсутсвовало"
                +" FROM dbo.Trainings t INNER JOIN dbo.training_presence tp ON t.id_training = tp.id_training"
                +" GROUP BY t.t_name,t.t_begin, t_end", conn);
            adapter.SelectCommand = command;
            adapter.Fill(dt);

            // создаем пустую книгу и объявляем переменные
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            foreach (DataColumn col in dt.Columns)
            {
                xlWorkSheet.Cells[1, dt.Columns.IndexOf(col) + 1] = col.ColumnName.ToString();
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    xlWorkSheet.Cells[dt.Rows.IndexOf(row) + 2, dt.Columns.IndexOf(col) + 1] = row[dt.Columns.IndexOf(col)];
                }
            }

            xlWorkSheet.Columns["A:G"].Hidden = true;

            //автовыравнивание колонок
            xlWorkSheet.Columns["A:G"].AutoFit();

            //границы таблицы
            Excel.Range xlWorkSheet_rng = xlWorkSheet.get_Range("A1", "G" + (dt.Rows.Count + 1).ToString());
            xlWorkSheet_rng.Borders.ColorIndex = 0;
            xlWorkSheet_rng.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            xlWorkSheet_rng.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

            //сделать первую строку жирной
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Football_club.Properties.Settings.Football_clubConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(connectionString);

            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter();
            SqlCommand command = new SqlCommand("SELECT [Мероприятие/Соперник],Начало,Конец,Тип"
                +" FROM("
                +" SELECT t_name as 'Мероприятие/Соперник', t_begin as 'Начало', t_end as 'Конец', 'Тренировка' as Тип"
                +" FROM dbo.Trainings"
                +" UNION ALL"
                +" SELECT c.c_name, g_begin, DATEADD(HOUR, 2, g_begin), 'Матч'"
                +" FROM dbo.Games g INNER JOIN dbo.Clubs c ON c.id_club = g.id_club) MT"
                +" WHERE month(Начало) BETWEEN month(Начало) - 1 AND month(Начало) + 1"
                +" ORDER BY Начало", conn);
            adapter.SelectCommand = command;
            adapter.Fill(dt);

            // создаем пустую книгу и объявляем переменные
            Microsoft.Office.Interop.Excel.Application xlexcel;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            object misValue = System.Reflection.Missing.Value;
            xlexcel = new Excel.Application();
            xlexcel.Visible = true;
            xlWorkBook = xlexcel.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            foreach (DataColumn col in dt.Columns)
            {
                xlWorkSheet.Cells[1, dt.Columns.IndexOf(col) + 1] = col.ColumnName.ToString();
            }

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    xlWorkSheet.Cells[dt.Rows.IndexOf(row) + 2, dt.Columns.IndexOf(col) + 1] = row[dt.Columns.IndexOf(col)];
                }
            }

            xlWorkSheet.Columns["A:G"].Hidden = true;

            //автовыравнивание колонок
            xlWorkSheet.Columns["A:G"].AutoFit();

            //границы таблицы
            Excel.Range xlWorkSheet_rng = xlWorkSheet.get_Range("A1", "G" + (dt.Rows.Count + 1).ToString());
            xlWorkSheet_rng.Borders.ColorIndex = 0;
            xlWorkSheet_rng.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
            xlWorkSheet_rng.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

            //сделать первую строку жирной
            xlWorkSheet.Cells[1, 1].EntireRow.Font.Bold = true;
        }
    }
}
