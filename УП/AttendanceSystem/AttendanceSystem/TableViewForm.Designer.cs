namespace AttendanceSystem
{
    partial class TableViewForm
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
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.btnDepartments = new System.Windows.Forms.Button();
            this.btnSpecialties = new System.Windows.Forms.Button();
            this.dataGridViewTable = new System.Windows.Forms.DataGridView();
            this.SaveTable = new System.Windows.Forms.Button();
            this.CloseTable = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTable)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEmployees
            // 
            this.btnEmployees.Location = new System.Drawing.Point(12, 12);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(251, 55);
            this.btnEmployees.TabIndex = 0;
            this.btnEmployees.Text = "Сотрудники";
            this.btnEmployees.UseVisualStyleBackColor = true;
            this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
            // 
            // btnAttendance
            // 
            this.btnAttendance.Location = new System.Drawing.Point(12, 73);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(251, 55);
            this.btnAttendance.TabIndex = 1;
            this.btnAttendance.Text = "Посещаемость";
            this.btnAttendance.UseVisualStyleBackColor = true;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // btnDepartments
            // 
            this.btnDepartments.Location = new System.Drawing.Point(12, 134);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Size = new System.Drawing.Size(251, 55);
            this.btnDepartments.TabIndex = 2;
            this.btnDepartments.Text = "Отделы";
            this.btnDepartments.UseVisualStyleBackColor = true;
            this.btnDepartments.Click += new System.EventHandler(this.btnDepartments_Click);
            // 
            // btnSpecialties
            // 
            this.btnSpecialties.Location = new System.Drawing.Point(12, 195);
            this.btnSpecialties.Name = "btnSpecialties";
            this.btnSpecialties.Size = new System.Drawing.Size(251, 55);
            this.btnSpecialties.TabIndex = 3;
            this.btnSpecialties.Text = "Должности";
            this.btnSpecialties.UseVisualStyleBackColor = true;
            this.btnSpecialties.Click += new System.EventHandler(this.btnSpecialties_Click);
            // 
            // dataGridViewTable
            // 
            this.dataGridViewTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTable.Location = new System.Drawing.Point(269, 12);
            this.dataGridViewTable.Name = "dataGridViewTable";
            this.dataGridViewTable.Size = new System.Drawing.Size(673, 193);
            this.dataGridViewTable.TabIndex = 4;
            // 
            // SaveTable
            // 
            this.SaveTable.Location = new System.Drawing.Point(269, 211);
            this.SaveTable.Name = "SaveTable";
            this.SaveTable.Size = new System.Drawing.Size(328, 39);
            this.SaveTable.TabIndex = 5;
            this.SaveTable.Text = "Сохранить";
            this.SaveTable.UseVisualStyleBackColor = true;
            this.SaveTable.Click += new System.EventHandler(this.SaveTable_Click);
            // 
            // CloseTable
            // 
            this.CloseTable.Location = new System.Drawing.Point(603, 211);
            this.CloseTable.Name = "CloseTable";
            this.CloseTable.Size = new System.Drawing.Size(339, 39);
            this.CloseTable.TabIndex = 7;
            this.CloseTable.Text = "Закрыть ";
            this.CloseTable.UseVisualStyleBackColor = true;
            this.CloseTable.Click += new System.EventHandler(this.CloseTable_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Location = new System.Drawing.Point(12, 256);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(251, 55);
            this.btnUsers.TabIndex = 8;
            this.btnUsers.Text = "Пользователи";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // TableViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 320);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.CloseTable);
            this.Controls.Add(this.SaveTable);
            this.Controls.Add(this.dataGridViewTable);
            this.Controls.Add(this.btnSpecialties);
            this.Controls.Add(this.btnDepartments);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.btnEmployees);
            this.Name = "TableViewForm";
            this.Text = "TableViewForm";
            this.Load += new System.EventHandler(this.TableViewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnDepartments;
        private System.Windows.Forms.Button btnSpecialties;
        private System.Windows.Forms.DataGridView dataGridViewTable;
        private System.Windows.Forms.Button SaveTable;
        private System.Windows.Forms.Button CloseTable;
        private System.Windows.Forms.Button btnUsers;
    }
}