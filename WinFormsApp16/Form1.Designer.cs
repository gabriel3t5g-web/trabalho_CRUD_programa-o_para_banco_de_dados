namespace WinFormsApp16
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            date2 = new DateTimePicker();
            dataGridView1 = new DataGridView();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            descrição = new Label();
            valor = new Label();
            data = new Label();
            groupBox1 = new GroupBox();
            excluir = new Button();
            salvar = new Button();
            editar = new Button();
            label1 = new Label();
            saldo = new Label();
            groupBox2 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // date2
            // 
            date2.Location = new Point(6, 167);
            date2.Name = "date2";
            date2.Size = new Size(666, 23);
            date2.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.SeaGreen;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(19, 57);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(644, 383);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(6, 48);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(666, 23);
            textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(6, 107);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(666, 23);
            textBox3.TabIndex = 7;
            // 
            // descrição
            // 
            descrição.AutoSize = true;
            descrição.Location = new Point(6, 30);
            descrição.Name = "descrição";
            descrição.Size = new Size(57, 15);
            descrição.TabIndex = 8;
            descrição.Text = "descrição";
            // 
            // valor
            // 
            valor.AutoSize = true;
            valor.Location = new Point(6, 89);
            valor.Name = "valor";
            valor.Size = new Size(33, 15);
            valor.TabIndex = 9;
            valor.Text = "valor";
            // 
            // data
            // 
            data.AutoSize = true;
            data.Location = new Point(6, 149);
            data.Name = "data";
            data.Size = new Size(30, 15);
            data.TabIndex = 10;
            data.Text = "data";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DarkSeaGreen;
            groupBox1.Controls.Add(excluir);
            groupBox1.Controls.Add(salvar);
            groupBox1.Controls.Add(date2);
            groupBox1.Controls.Add(editar);
            groupBox1.Controls.Add(data);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(valor);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(descrição);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(688, 266);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "lançamento";
            // 
            // excluir
            // 
            excluir.Location = new Point(579, 214);
            excluir.Name = "excluir";
            excluir.Size = new Size(93, 46);
            excluir.TabIndex = 12;
            excluir.Text = "excluir";
            excluir.UseVisualStyleBackColor = true;
            excluir.Click += excluir_Click;
            // 
            // salvar
            // 
            salvar.Location = new Point(6, 210);
            salvar.Name = "salvar";
            salvar.Size = new Size(101, 46);
            salvar.TabIndex = 11;
            salvar.Text = "entrada";
            salvar.UseVisualStyleBackColor = true;
            salvar.Click += salvar_Click;
            // 
            // editar
            // 
            editar.Location = new Point(277, 214);
            editar.Name = "editar";
            editar.Size = new Size(149, 42);
            editar.TabIndex = 12;
            editar.Text = "atualizar";
            editar.UseVisualStyleBackColor = true;
            editar.Click += editar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 24);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 13;
            label1.Text = "saldo atual:";
            // 
            // saldo
            // 
            saldo.AutoSize = true;
            saldo.Location = new Point(83, 24);
            saldo.Name = "saldo";
            saldo.Size = new Size(35, 15);
            saldo.TabIndex = 14;
            saldo.Text = "saldo";
            saldo.Click += saldo_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.DarkSeaGreen;
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Controls.Add(saldo);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 284);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(688, 467);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "informações de lançamento";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGreen;
            ClientSize = new Size(714, 736);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DateTimePicker date2;
        private DataGridView dataGridView1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label descrição;
        private Label valor;
        private Label data;
        private GroupBox groupBox1;
        private Button excluir;
        private Button salvar;
        private Button editar;
        private Label label1;
        private Label saldo;
        private GroupBox groupBox2;
    }
}
