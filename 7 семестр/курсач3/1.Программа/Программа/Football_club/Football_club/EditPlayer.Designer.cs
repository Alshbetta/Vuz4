namespace Football_club
{
    partial class EditPlayer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label p_fnameLabel;
            System.Windows.Forms.Label p_snameLabel;
            System.Windows.Forms.Label p_patronymLabel;
            System.Windows.Forms.Label p_birthLabel;
            System.Windows.Forms.Label p_date_end_contractLabel;
            System.Windows.Forms.Label p_costLabel;
            this.football_clubDataSet = new Football_club.Football_clubDataSet();
            this.playersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.playersTableAdapter = new Football_club.Football_clubDataSetTableAdapters.PlayersTableAdapter();
            this.tableAdapterManager = new Football_club.Football_clubDataSetTableAdapters.TableAdapterManager();
            this.p_fnameTextBox = new System.Windows.Forms.TextBox();
            this.p_snameTextBox = new System.Windows.Forms.TextBox();
            this.p_patronymTextBox = new System.Windows.Forms.TextBox();
            this.p_birthDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.p_date_end_contractDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.p_costTextBox = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            p_fnameLabel = new System.Windows.Forms.Label();
            p_snameLabel = new System.Windows.Forms.Label();
            p_patronymLabel = new System.Windows.Forms.Label();
            p_birthLabel = new System.Windows.Forms.Label();
            p_date_end_contractLabel = new System.Windows.Forms.Label();
            p_costLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.football_clubDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playersBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // football_clubDataSet
            // 
            this.football_clubDataSet.DataSetName = "Football_clubDataSet";
            this.football_clubDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // playersBindingSource
            // 
            this.playersBindingSource.DataMember = "Players";
            this.playersBindingSource.DataSource = this.football_clubDataSet;
            // 
            // playersTableAdapter
            // 
            this.playersTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClubsTableAdapter = null;
            this.tableAdapterManager.GamesTableAdapter = null;
            this.tableAdapterManager.InjuriesTableAdapter = null;
            this.tableAdapterManager.LeagueTableAdapter = null;
            this.tableAdapterManager.PersonalTableAdapter = null;
            this.tableAdapterManager.Phys_proceduresTableAdapter = null;
            this.tableAdapterManager.PlayersTableAdapter = this.playersTableAdapter;
            this.tableAdapterManager.PositionsTableAdapter = null;
            this.tableAdapterManager.PostsTableAdapter = null;
            this.tableAdapterManager.SquadTableAdapter = null;
            this.tableAdapterManager.TournamentTableAdapter = null;
            this.tableAdapterManager.training_presenceTableAdapter = null;
            this.tableAdapterManager.TrainingsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Football_club.Football_clubDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // p_fnameLabel
            // 
            p_fnameLabel.AutoSize = true;
            p_fnameLabel.Location = new System.Drawing.Point(136, 41);
            p_fnameLabel.Name = "p_fnameLabel";
            p_fnameLabel.Size = new System.Drawing.Size(32, 13);
            p_fnameLabel.TabIndex = 1;
            p_fnameLabel.Text = "Имя:";
            // 
            // p_fnameTextBox
            // 
            this.p_fnameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.playersBindingSource, "p_fname", true));
            this.p_fnameTextBox.Location = new System.Drawing.Point(174, 38);
            this.p_fnameTextBox.Name = "p_fnameTextBox";
            this.p_fnameTextBox.Size = new System.Drawing.Size(200, 20);
            this.p_fnameTextBox.TabIndex = 2;
            // 
            // p_snameLabel
            // 
            p_snameLabel.AutoSize = true;
            p_snameLabel.Location = new System.Drawing.Point(109, 15);
            p_snameLabel.Name = "p_snameLabel";
            p_snameLabel.Size = new System.Drawing.Size(59, 13);
            p_snameLabel.TabIndex = 2;
            p_snameLabel.Text = "Фамилия:";
            // 
            // p_snameTextBox
            // 
            this.p_snameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.playersBindingSource, "p_sname", true));
            this.p_snameTextBox.Location = new System.Drawing.Point(174, 12);
            this.p_snameTextBox.Name = "p_snameTextBox";
            this.p_snameTextBox.Size = new System.Drawing.Size(200, 20);
            this.p_snameTextBox.TabIndex = 3;
            // 
            // p_patronymLabel
            // 
            p_patronymLabel.AutoSize = true;
            p_patronymLabel.Location = new System.Drawing.Point(111, 67);
            p_patronymLabel.Name = "p_patronymLabel";
            p_patronymLabel.Size = new System.Drawing.Size(57, 13);
            p_patronymLabel.TabIndex = 4;
            p_patronymLabel.Text = "Отчество:";
            // 
            // p_patronymTextBox
            // 
            this.p_patronymTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.playersBindingSource, "p_patronym", true));
            this.p_patronymTextBox.Location = new System.Drawing.Point(174, 64);
            this.p_patronymTextBox.Name = "p_patronymTextBox";
            this.p_patronymTextBox.Size = new System.Drawing.Size(200, 20);
            this.p_patronymTextBox.TabIndex = 5;
            // 
            // p_birthLabel
            // 
            p_birthLabel.AutoSize = true;
            p_birthLabel.Location = new System.Drawing.Point(79, 94);
            p_birthLabel.Name = "p_birthLabel";
            p_birthLabel.Size = new System.Drawing.Size(89, 13);
            p_birthLabel.TabIndex = 6;
            p_birthLabel.Text = "Дата рождения:";
            // 
            // p_birthDateTimePicker
            // 
            this.p_birthDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.playersBindingSource, "p_birth", true));
            this.p_birthDateTimePicker.Location = new System.Drawing.Point(174, 90);
            this.p_birthDateTimePicker.Name = "p_birthDateTimePicker";
            this.p_birthDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.p_birthDateTimePicker.TabIndex = 7;
            // 
            // p_date_end_contractLabel
            // 
            p_date_end_contractLabel.AutoSize = true;
            p_date_end_contractLabel.Location = new System.Drawing.Point(12, 120);
            p_date_end_contractLabel.Name = "p_date_end_contractLabel";
            p_date_end_contractLabel.Size = new System.Drawing.Size(156, 13);
            p_date_end_contractLabel.TabIndex = 8;
            p_date_end_contractLabel.Text = "Дата завершения контракта:";
            // 
            // p_date_end_contractDateTimePicker
            // 
            this.p_date_end_contractDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.playersBindingSource, "p_date_end_contract", true));
            this.p_date_end_contractDateTimePicker.Location = new System.Drawing.Point(174, 116);
            this.p_date_end_contractDateTimePicker.Name = "p_date_end_contractDateTimePicker";
            this.p_date_end_contractDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.p_date_end_contractDateTimePicker.TabIndex = 9;
            // 
            // p_costLabel
            // 
            p_costLabel.AutoSize = true;
            p_costLabel.Location = new System.Drawing.Point(59, 145);
            p_costLabel.Name = "p_costLabel";
            p_costLabel.Size = new System.Drawing.Size(109, 13);
            p_costLabel.TabIndex = 10;
            p_costLabel.Text = "Стоимость покупки:";
            // 
            // p_costTextBox
            // 
            this.p_costTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.playersBindingSource, "p_cost", true));
            this.p_costTextBox.Location = new System.Drawing.Point(174, 142);
            this.p_costTextBox.Name = "p_costTextBox";
            this.p_costTextBox.Size = new System.Drawing.Size(200, 20);
            this.p_costTextBox.TabIndex = 11;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 180);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(393, 51);
            this.panel1.TabIndex = 13;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGreen;
            this.button2.Dock = System.Windows.Forms.DockStyle.Right;
            this.button2.Location = new System.Drawing.Point(155, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(119, 51);
            this.button2.TabIndex = 1;
            this.button2.Text = "Сохранить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightPink;
            this.button1.Dock = System.Windows.Forms.DockStyle.Right;
            this.button1.Location = new System.Drawing.Point(274, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(119, 51);
            this.button1.TabIndex = 0;
            this.button1.Text = "Отмена";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EditPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 231);
            this.Controls.Add(this.panel1);
            this.Controls.Add(p_costLabel);
            this.Controls.Add(this.p_costTextBox);
            this.Controls.Add(p_date_end_contractLabel);
            this.Controls.Add(this.p_date_end_contractDateTimePicker);
            this.Controls.Add(p_birthLabel);
            this.Controls.Add(this.p_birthDateTimePicker);
            this.Controls.Add(p_patronymLabel);
            this.Controls.Add(this.p_patronymTextBox);
            this.Controls.Add(p_snameLabel);
            this.Controls.Add(this.p_snameTextBox);
            this.Controls.Add(p_fnameLabel);
            this.Controls.Add(this.p_fnameTextBox);
            this.Name = "EditPlayer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Редактирование игрока";
            this.Load += new System.EventHandler(this.EditPlayer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.football_clubDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playersBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Football_clubDataSet football_clubDataSet;
        private System.Windows.Forms.BindingSource playersBindingSource;
        private Football_clubDataSetTableAdapters.PlayersTableAdapter playersTableAdapter;
        private Football_clubDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox p_fnameTextBox;
        private System.Windows.Forms.TextBox p_snameTextBox;
        private System.Windows.Forms.TextBox p_patronymTextBox;
        private System.Windows.Forms.DateTimePicker p_birthDateTimePicker;
        private System.Windows.Forms.DateTimePicker p_date_end_contractDateTimePicker;
        private System.Windows.Forms.TextBox p_costTextBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
    }
}