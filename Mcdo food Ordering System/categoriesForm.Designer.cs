namespace Mcdo_food_Ordering_System
{
    partial class categoriesForm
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.categories_deleteBtn = new System.Windows.Forms.Button();
            this.categories_clearBtn = new System.Windows.Forms.Button();
            this.categories_updateBtn = new System.Windows.Forms.Button();
            this.categories_addBtn = new System.Windows.Forms.Button();
            this.categories_status = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.categories_category = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Red;
            this.panel1.Controls.Add(this.categories_deleteBtn);
            this.panel1.Controls.Add(this.categories_clearBtn);
            this.panel1.Controls.Add(this.categories_updateBtn);
            this.panel1.Controls.Add(this.categories_addBtn);
            this.panel1.Controls.Add(this.categories_status);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.categories_category);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(17, 15);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(296, 588);
            this.panel1.TabIndex = 0;
            // 
            // categories_deleteBtn
            // 
            this.categories_deleteBtn.BackColor = System.Drawing.Color.Gold;
            this.categories_deleteBtn.FlatAppearance.BorderSize = 0;
            this.categories_deleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categories_deleteBtn.Location = new System.Drawing.Point(148, 185);
            this.categories_deleteBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.categories_deleteBtn.Name = "categories_deleteBtn";
            this.categories_deleteBtn.Size = new System.Drawing.Size(86, 33);
            this.categories_deleteBtn.TabIndex = 7;
            this.categories_deleteBtn.Text = "DELETE";
            this.categories_deleteBtn.UseVisualStyleBackColor = false;
            this.categories_deleteBtn.Click += new System.EventHandler(this.categories_deleteBtn_Click);
            // 
            // categories_clearBtn
            // 
            this.categories_clearBtn.BackColor = System.Drawing.Color.Gold;
            this.categories_clearBtn.FlatAppearance.BorderSize = 0;
            this.categories_clearBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categories_clearBtn.Location = new System.Drawing.Point(28, 185);
            this.categories_clearBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.categories_clearBtn.Name = "categories_clearBtn";
            this.categories_clearBtn.Size = new System.Drawing.Size(86, 33);
            this.categories_clearBtn.TabIndex = 6;
            this.categories_clearBtn.Text = "CLEAR";
            this.categories_clearBtn.UseVisualStyleBackColor = false;
            this.categories_clearBtn.Click += new System.EventHandler(this.categories_clearBtn_Click);
            // 
            // categories_updateBtn
            // 
            this.categories_updateBtn.BackColor = System.Drawing.Color.Gold;
            this.categories_updateBtn.FlatAppearance.BorderSize = 0;
            this.categories_updateBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categories_updateBtn.Location = new System.Drawing.Point(148, 132);
            this.categories_updateBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.categories_updateBtn.Name = "categories_updateBtn";
            this.categories_updateBtn.Size = new System.Drawing.Size(86, 32);
            this.categories_updateBtn.TabIndex = 5;
            this.categories_updateBtn.Text = "UPDATE";
            this.categories_updateBtn.UseVisualStyleBackColor = false;
            this.categories_updateBtn.Click += new System.EventHandler(this.categories_updateBtn_Click);
            // 
            // categories_addBtn
            // 
            this.categories_addBtn.BackColor = System.Drawing.Color.Gold;
            this.categories_addBtn.FlatAppearance.BorderSize = 0;
            this.categories_addBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categories_addBtn.Location = new System.Drawing.Point(28, 132);
            this.categories_addBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.categories_addBtn.Name = "categories_addBtn";
            this.categories_addBtn.Size = new System.Drawing.Size(86, 32);
            this.categories_addBtn.TabIndex = 4;
            this.categories_addBtn.Text = "ADD";
            this.categories_addBtn.UseVisualStyleBackColor = false;
            this.categories_addBtn.Click += new System.EventHandler(this.categories_addBtn_Click);
            // 
            // categories_status
            // 
            this.categories_status.FormattingEnabled = true;
            this.categories_status.Items.AddRange(new object[] {
            "Active",
            "Inactive"});
            this.categories_status.Location = new System.Drawing.Point(28, 89);
            this.categories_status.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.categories_status.Name = "categories_status";
            this.categories_status.Size = new System.Drawing.Size(206, 21);
            this.categories_status.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 73);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Status";
            // 
            // categories_category
            // 
            this.categories_category.Location = new System.Drawing.Point(28, 41);
            this.categories_category.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.categories_category.Name = "categories_category";
            this.categories_category.Size = new System.Drawing.Size(206, 20);
            this.categories_category.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 26);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Category";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Red;
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(344, 15);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(501, 588);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(13, 41);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(471, 528);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "All Categories";
            // 
            // categoriesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gold;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "categoriesForm";
            this.Size = new System.Drawing.Size(869, 626);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox categories_category;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox categories_status;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button categories_deleteBtn;
        private System.Windows.Forms.Button categories_clearBtn;
        private System.Windows.Forms.Button categories_updateBtn;
        private System.Windows.Forms.Button categories_addBtn;
    }
}
