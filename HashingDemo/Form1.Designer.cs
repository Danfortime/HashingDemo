using System.Windows.Forms;

namespace HashingDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxHashFunction;
        private System.Windows.Forms.TextBox textBoxValue;
        private System.Windows.Forms.TextBox textBoxTableSize;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonSetSize;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label labelMethod;
        private System.Windows.Forms.Label labelInput;
        private System.Windows.Forms.Label labelTableSize;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboBoxHashFunction = new System.Windows.Forms.ComboBox();
            this.textBoxValue = new System.Windows.Forms.TextBox();
            this.textBoxTableSize = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonSetSize = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.labelMethod = new System.Windows.Forms.Label();
            this.labelInput = new System.Windows.Forms.Label();
            this.labelTableSize = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxHashFunction
            // 
            this.comboBoxHashFunction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxHashFunction.Location = new System.Drawing.Point(150, 20);
            this.comboBoxHashFunction.Name = "comboBoxHashFunction";
            this.comboBoxHashFunction.Size = new System.Drawing.Size(300, 21);
            this.comboBoxHashFunction.TabIndex = 8;
            // 
            // textBoxValue
            // 
            this.textBoxValue.Location = new System.Drawing.Point(150, 60);
            this.textBoxValue.Name = "textBoxValue";
            this.textBoxValue.Size = new System.Drawing.Size(300, 20);
            this.textBoxValue.TabIndex = 7;
            // 
            // textBoxTableSize
            // 
            this.textBoxTableSize.Location = new System.Drawing.Point(150, 100);
            this.textBoxTableSize.Name = "textBoxTableSize";
            this.textBoxTableSize.Size = new System.Drawing.Size(100, 20);
            this.textBoxTableSize.TabIndex = 6;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(150, 144);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(140, 30);
            this.buttonAdd.TabIndex = 5;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonSetSize
            // 
            this.buttonSetSize.Location = new System.Drawing.Point(260, 100);
            this.buttonSetSize.Name = "buttonSetSize";
            this.buttonSetSize.Size = new System.Drawing.Size(140, 30);
            this.buttonSetSize.TabIndex = 4;
            this.buttonSetSize.Text = "Установить размер";
            this.buttonSetSize.Click += new System.EventHandler(this.buttonSetSize_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(20, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(460, 400);
            this.dataGridView1.TabIndex = 3;
            // 
            // labelMethod
            // 
            this.labelMethod.Location = new System.Drawing.Point(20, 20);
            this.labelMethod.Name = "labelMethod";
            this.labelMethod.Size = new System.Drawing.Size(120, 20);
            this.labelMethod.TabIndex = 2;
            this.labelMethod.Text = "Метод хеширования:";
            // 
            // labelInput
            // 
            this.labelInput.Location = new System.Drawing.Point(20, 60);
            this.labelInput.Name = "labelInput";
            this.labelInput.Size = new System.Drawing.Size(120, 20);
            this.labelInput.TabIndex = 1;
            this.labelInput.Text = "Входное значение:";
            // 
            // labelTableSize
            // 
            this.labelTableSize.Location = new System.Drawing.Point(20, 100);
            this.labelTableSize.Name = "labelTableSize";
            this.labelTableSize.Size = new System.Drawing.Size(120, 20);
            this.labelTableSize.TabIndex = 0;
            this.labelTableSize.Text = "Размер таблицы:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(500, 600);
            this.Controls.Add(this.labelTableSize);
            this.Controls.Add(this.labelInput);
            this.Controls.Add(this.labelMethod);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.buttonSetSize);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.textBoxTableSize);
            this.Controls.Add(this.textBoxValue);
            this.Controls.Add(this.comboBoxHashFunction);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Form1";
            this.Text = "Демонстрация хеширования";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}