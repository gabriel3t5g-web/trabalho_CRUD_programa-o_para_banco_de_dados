using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;

public class LancamentoDAO
{
    private string connectionString = "Data Source=LAB554;Initial Catalog=MeuSistemaFinanceiro;Integrated Security=True;TrustServerCertificate=true";
    public DataTable ObterTodosLancamentos()
    {
        DataTable dt = new DataTable();
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "SELECT ID, Descricao, Valor, Data FROM Lancamentos ORDER BY Data DESC";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    dt.Load(reader);
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        return dt;
    }

    public void InserirLancamento(string descricao, decimal valor, DateTime data)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "INSERT INTO Lancamentos (Descricao, Valor, Data) VALUES (@descricao, @valor, @data)";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@descricao", descricao);
                command.Parameters.AddWithValue("@valor", valor);
                command.Parameters.AddWithValue("@data", data.Date);
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("Lançamento salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao salvar lançamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public void AtualizarLancamento(int id, string descricao, decimal valor, DateTime data)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "UPDATE Lancamentos SET Descricao = @descricao, Valor = @valor, Data = @data WHERE ID = @id";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@descricao", descricao);
                command.Parameters.AddWithValue("@valor", valor);
                command.Parameters.AddWithValue("@data", data.Date);
                command.Parameters.AddWithValue("@id", id);
                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Lançamento atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Lançamento não encontrado para atualização.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar lançamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public void ExcluirLancamento(int id)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "DELETE FROM Lancamentos WHERE ID = @id";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                try
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Lançamento excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Lançamento não encontrado para exclusão.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir lançamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public decimal ObterSaldoTotal()
    {
        decimal saldoTotal = 0;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "SELECT ISNULL(SUM(Valor), 0) FROM Lancamentos";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    object resultado = command.ExecuteScalar();

                    if (resultado != null && resultado != DBNull.Value)
                    {
                        saldoTotal = Convert.ToDecimal(resultado);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao calcular saldo: " + ex.Message);
                }
            }
        }
        return saldoTotal;
    }
}