namespace Football_club
{
    partial class EditPersonal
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
            System.Windows.Forms.Label p_telephoneLabel;
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.personalBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.football_clubDataSet = new Football_club.Football_clubDataSet();
            this.postsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.postsTableAdapter = new Football_club.Football_clubDataSetTableAdapters.PostsTableAdapter();
            this.personalTableAdapter = new Football_club.Football_clubDataSetTableAdapters.PersonalTableAdapter();
            this.tableAdapterManager = new Football_club.Football_clubDataSetTableAdapters.TableAdapterManager();
            this.p_fnameTextBox = new System.Windows.Forms.TextBox();
            this.p_snameTextBox = new System.Windows.Forms.TextBox();
            this.p_patronymTextBox = new System.Windows.Forms.TextBox();
            this.p_birthDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            p_fnameLabel = new System.Windows.Forms.Label();
            p_snameLabel = new System.Windows.Forms.Label();
            p_patronymLabel = new System.Windows.Forms.Label();
            p_birthLabel = new System.Windows.Forms.Label();
            p_telephoneLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.personalBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.football_clubDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.postsBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // p_fnameLabel
            // 
            p_fnameLabel.AutoSize = true;
            p_fnameLabel.Location = new System.Drawing.Point(69, 68);
            p_fnameLabel.Name = "p_fnameLabel";
            p_fnameLabel.Size = new System.Drawing.Size(32, 13);
            p_fnameLabel.TabIndex = 2;
            p_fnameLabel.Text = "Имя:";
            // 
            // p_snameLabel
            // 
            p_snameLabel.AutoSize = true;
            p_snameLabel.Location = new System.Drawing.Point(42, 42);
            p_snameLabel.Name = "p_snameLabel";
            p_snameLabel.Size = new System.Drawing.Size(59, 13);
            p_snameLabel.TabIndex = 4;
            p_snameLabel.Text = "Фамилия:";
            // 
            // p_patronymLabel
            // 
            p_patronymLabel.AutoSize = true;
            p_patronymLabel.Location = new System.Drawing.Point(44, 94);
            p_patronymLabel.Name = "p_patronymLabel";
            p_patronymLabel.Size = new System.Drawing.Size(57, 13);
            p_patronymLabel.TabIndex = 6;
            p_patronymLabel.Text = "Отчество:";
            // 
            // p_birthLabel
            // 
            p_birthLabel.AutoSize = true;
            p_birthLabel.Location = new System.Drawing.Point(14, 121);
            p_birthLabel.Name = "p_birthLabel";
            p_birthLabel.Size = new System.Drawing.Size(89, 13);
            p_birthLabel.TabIndex = 8;
            p_birthLabel.Text = "Дата рождения:";
            // 
            // p_telephoneLabel
            // 
            p_telephoneLabel.AutoSize = true;
            p_telephoneLabel.Location = new System.Drawing.Point(48, 146);
            p_telephoneLabel.Name = "p_telephoneLabel";
            p_telephoneLabel.Size = new System.Drawing.Size(55, 13);
            p_telephoneLabel.TabIndex = 10;
            p_telephoneLabel.Text = "Телефон:";
            // 
            // comboBox1
            // 
            this.comboBox1.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.personalBindingSource, "id_post", true));
            this.comboBox1.DataSource = this.postsBindingSource;
            this.comboBox1.DisplayMember = "p_name";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(107, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(228, 21);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.ValueMember = "id_post";
            // 
            // personalBindingSource
            // 
            this.personalBindingSource.DataMember = "Personal";
            this.personalBindingSource.DataSource = this.football_clubDataSet;
            // 
            // football_clubDataSet
            // 
            this.football_clubDataSet.DataSetName = "Football_clubDataSet";
            this.football_clubDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // postsBindingSource
            // 
            this.postsBindingSource.DataMember = "Posts";
            this.postsBindingSource.DataSource = this.football_clubDataSet;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Должность";
            // 
            // postsTableAdapter
            // 
            this.postsTableAdapter.ClearBeforeFill = true;
            // 
            // personalTableAdapter
            // 
            this.personalTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ClubsTableAdapter = null;
            this.tableAdapterManager.GamesTableAdapter = null;
            this.tableAdapterManager.InjuriesTableAdapter = null;
            this.tableAdapterManager.LeagueTableAdapter = null;
            this.tableAdapterManager.PersonalTableAdapter = this.personalTableAdapter;
            this.tableAdapterManager.Phys_proceduresTableAdapter = null;
            this.tableAdapterManager.PlayersTableAdapter = null;
            this.tableAdapterManager.PositionsTableAdapter = null;
            this.tableAdapterManager.PostsTableAdapter = this.postsTableAdapter;
            this.tableAdapterManager.SquadTableAdapter = null;
            this.tableAdapterManager.TournamentTableAdapter = null;
            this.tableAdapterManager.training_presenceTableAdapter = null;
            this.tableAdapterManager.TrainingsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Football_club.Football_clubDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // p_fnameTextBox
            // 
            this.p_fnameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personalBindingSource, "p_fname", true));
            this.p_fnameTextBox.Location = new System.Drawing.Point(107, 65);
            this.p_fnameTextBox.Name = "p_fnameTextBox";
            this.p_fnameTextBox.Size = new System.Drawing.Size(228, 20);
            this.p_fnameTextBox.TabIndex = 3;
            // 
            // p_snameTextBox
            // 
            this.p_snameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personalBindingSource, "p_sname", true));
            this.p_snameTextBox.Location = new System.Drawing.Point(107, 39);
            this.p_snameTextBox.Name = "p_snameTextBox";
            this.p_snameTextBox.Size = new System.Drawing.Size(228, 20);
            this.p_snameTextBox.TabIndex = 5;
            // 
            // p_patronymTextBox
            // 
            this.p_patronymTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personalBindingSource, "p_patronym", true));
            this.p_patronymTextBox.Location = new System.Drawing.Point(107, 91);
            this.p_patronymTextBox.Name = "p_patronymTextBox";
            this.p_patronymTextBox.Size = new System.Drawing.Size(228, 20);
            this.p_patronymTextBox.TabIndex = 7;
            // 
            // p_birthDateTimePicker
            // 
            this.p_birthDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.personalBindingSource, "p_birth", true));
            this.p_birthDateTimePicker.Location = new System.Drawing.Point(109, 117);
            this.p_birthDateTimePicker.Name = "p_birthDateTimePicker";
            this.p_birthDateTimePicker.Size = new System.Drawing.Size(226, 20);
            this.p_birthDateTimePicker.TabIndex = 9;
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personalBindingSource, "p_telephone", true));
            this.maskedTextBox1.Location = new System.Drawing.Point(109, 143);
            this.maskedTextBox1.Mask = "(999) 000-0000";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(226, 20);
            this.maskedTextBox1.TabIndex = 11;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 183);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(360, 51);
            this.panel1.TabIndex = 12;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGreen;
            this.button2.Dock = System.Windows.Forms.DockStyle.Right;
            this.button2.Location = new System.Drawing.Point(122, 0);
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
            this.button1.Location = new System.Drawing.Point(241, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(119, 51);
            this.button1.TabIndex = 0;
            this.button1.Text = "Отмена";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EditPersonal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 234);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(p_telephoneLabel);
            this.Controls.Add(p_birthLabel);
            this.Controls.Add(this.p_birthDateTimePicker);
            this.Controls.Add(p_patronymLabel);
            this.Controls.Add(this.p_patronymTextBox);
            this.Controls.Add(p_snameLabel);
            this.Controls.Add(this.p_snameTextBox);
            this.Controls.Add(p_fnameLabel);
            this.Controls.Add(this.p_fnameTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox1);
            this.Name = "EditPersonal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Редактирование персонала";
            this.Load += new System.EventHandler(this.EditPersonal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.personalBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.football_clubDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.postsBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private Football_clubDataSet football_clubDataSet;
        private System.Windows.Forms.BindingSource postsBindingSource;
        private Football_clubDataSetTableAdapters.PostsTableAdapter postsTableAdapter;
        private System.Windows.Forms.BindingSource personalBindingSource;
        private Football_clubDataSetTableAdapters.PersonalTableAdapter personalTableAdapter;
        private Football_clubDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox p_fnameTextBox;
        private System.Windows.Forms.TextBox p_snameTextBox;
        private System.Windows.Forms.TextBox p_patronymTextBox;
        private System.Windows.Forms.DateTimePicker p_birthDateTimePicker;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
    }
}