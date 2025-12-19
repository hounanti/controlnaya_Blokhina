namespace контрольная
{
    partial class FormArendators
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tenantsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.Button_Back2 = new System.Windows.Forms.Button();
            this.Button_Add2 = new System.Windows.Forms.Button();
            this.Button_Change2 = new System.Windows.Forms.Button();
            this.Button_Delete2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tenantsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.phoneDataGridViewTextBoxColumn,
            this.adressDataGridViewTextBoxColumn,
            this.rentDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tenantsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(116, 103);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(542, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // tenantsBindingSource
            // 
            this.tenantsBindingSource.DataSource = typeof(контрольная.ModelEF.Tenants);
            // 
            // iDDataGridViewTextBoxColumn
            // 
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // phoneDataGridViewTextBoxColumn
            // 
            this.phoneDataGridViewTextBoxColumn.DataPropertyName = "Phone";
            this.phoneDataGridViewTextBoxColumn.HeaderText = "Phone";
            this.phoneDataGridViewTextBoxColumn.Name = "phoneDataGridViewTextBoxColumn";
            // 
            // adressDataGridViewTextBoxColumn
            // 
            this.adressDataGridViewTextBoxColumn.DataPropertyName = "Adress";
            this.adressDataGridViewTextBoxColumn.HeaderText = "Adress";
            this.adressDataGridViewTextBoxColumn.Name = "adressDataGridViewTextBoxColumn";
            // 
            // rentDataGridViewTextBoxColumn
            // 
            this.rentDataGridViewTextBoxColumn.DataPropertyName = "Rent";
            this.rentDataGridViewTextBoxColumn.HeaderText = "Rent";
            this.rentDataGridViewTextBoxColumn.Name = "rentDataGridViewTextBoxColumn";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe Script", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(191, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(363, 76);
            this.label1.TabIndex = 1;
            this.label1.Text = "Арендаторы";
            // 
            // Button_Back2
            // 
            this.Button_Back2.Location = new System.Drawing.Point(33, 48);
            this.Button_Back2.Name = "Button_Back2";
            this.Button_Back2.Size = new System.Drawing.Size(75, 23);
            this.Button_Back2.TabIndex = 2;
            this.Button_Back2.Text = "Назад";
            this.Button_Back2.UseVisualStyleBackColor = true;
            // 
            // Button_Add2
            // 
            this.Button_Add2.Location = new System.Drawing.Point(32, 376);
            this.Button_Add2.Name = "Button_Add2";
            this.Button_Add2.Size = new System.Drawing.Size(75, 23);
            this.Button_Add2.TabIndex = 3;
            this.Button_Add2.Text = "Добавить";
            this.Button_Add2.UseVisualStyleBackColor = true;
            // 
            // Button_Change2
            // 
            this.Button_Change2.Location = new System.Drawing.Point(364, 376);
            this.Button_Change2.Name = "Button_Change2";
            this.Button_Change2.Size = new System.Drawing.Size(75, 23);
            this.Button_Change2.TabIndex = 4;
            this.Button_Change2.Text = "Изменить";
            this.Button_Change2.UseVisualStyleBackColor = true;
            // 
            // Button_Delete2
            // 
            this.Button_Delete2.Location = new System.Drawing.Point(680, 376);
            this.Button_Delete2.Name = "Button_Delete2";
            this.Button_Delete2.Size = new System.Drawing.Size(75, 23);
            this.Button_Delete2.TabIndex = 5;
            this.Button_Delete2.Text = "Удалить";
            this.Button_Delete2.UseVisualStyleBackColor = true;
            // 
            // FormArendators
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_Delete2);
            this.Controls.Add(this.Button_Change2);
            this.Controls.Add(this.Button_Add2);
            this.Controls.Add(this.Button_Back2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FormArendators";
            this.Text = "FormArendators";
            this.Load += new System.EventHandler(this.FormArendators_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tenantsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn adressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rentDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource tenantsBindingSource;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Button_Back2;
        private System.Windows.Forms.Button Button_Add2;
        private System.Windows.Forms.Button Button_Change2;
        private System.Windows.Forms.Button Button_Delete2;
    }
}