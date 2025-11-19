using System;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp16
{
    public partial class Form1 : Form
    {
        private LancamentoDAO dao = new LancamentoDAO();
        private int lancamentoSelecionadoID = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarLancamentos();
        }

        private void CarregarLancamentos()
        {
            
            dataGridView1.DataSource = dao.ObterTodosLancamentos();

            if (dataGridView1.Columns["ID"] != null)
            {
                dataGridView1.Columns["ID"].Visible = false;
            }

            AtualizarLabelSaldo();
        }

        private void AtualizarLabelSaldo()
        {
            decimal total = dao.ObterSaldoTotal();

            saldo.Text = $"Saldo Total: {total:C2}";

            if (total < 0)
                saldo.ForeColor = System.Drawing.Color.Red;
            else
                saldo.ForeColor = System.Drawing.Color.Green;
        }

        private void salvar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                if (decimal.TryParse(textBox3.Text, out decimal valor))
                {
                    dao.InserirLancamento(textBox2.Text, valor, date2.Value);
                    CarregarLancamentos(); 
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Valor inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["ID"].Value != DBNull.Value)
                {
                    lancamentoSelecionadoID = Convert.ToInt32(row.Cells["ID"].Value);
                }

                textBox2.Text = row.Cells["Descricao"].Value.ToString();
                textBox3.Text = row.Cells["Valor"].Value.ToString();

                if (DateTime.TryParse(row.Cells["Data"].Value.ToString(), out DateTime dataBanco))
                {
                    date2.Value = dataBanco;
                }
            }
        }

        private void editar_Click(object sender, EventArgs e)
        {
            if (lancamentoSelecionadoID == 0)
            {
                MessageBox.Show("Selecione um item na tabela antes de editar!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Preencha todos os campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (decimal.TryParse(textBox3.Text, out decimal valor))
            {
                try
                {
                    dao.AtualizarLancamento(lancamentoSelecionadoID, textBox2.Text, valor, date2.Value);
                    CarregarLancamentos(); 
                    LimparCampos();
                    MessageBox.Show("Editado com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao editar: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Valor numérico inválido.");
            }
        }

        private void excluir_Click(object sender, EventArgs e)
        {
            if (lancamentoSelecionadoID == 0)
            {
                MessageBox.Show("Selecione um lançamento para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Tem certeza que deseja excluir este lançamento?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                dao.ExcluirLancamento(lancamentoSelecionadoID);
                CarregarLancamentos(); 
                LimparCampos();
            }
        }

        private void atualizar_Click(object sender, EventArgs e)
        {
            CarregarLancamentos();
            LimparCampos();
        }

        private void LimparCampos()
        {
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            date2.Value = DateTime.Now;
            lancamentoSelecionadoID = 0;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Por favor, preencha a Descrição e o Valor.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void saldo_Click(object sender, EventArgs e)
        {
            AtualizarLabelSaldo();
        }

        private void selecionar_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}