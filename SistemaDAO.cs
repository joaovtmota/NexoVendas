using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO; 
using MySql.Data.MySqlClient;
using System.Globalization; 

namespace NexoVendas
{
    public class SistemaDAO
    {
        private readonly ConexaoBanco _conexaoBanco;

        public SistemaDAO()
        {
            _conexaoBanco = new ConexaoBanco();
        }

        public void CadastrarCliente(Cliente cliente)
        {
            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string query = "INSERT INTO tb_cliente (nm_cliente, ds_email) VALUES (@nome, @email)";
                using (var comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", cliente.Nome);
                    comando.Parameters.AddWithValue("@email", cliente.Email);
                    conexao.Open(); 
                    comando.ExecuteNonQuery(); 
                }
            }
            Console.WriteLine("Cliente cadastrado com sucesso!");
        }

        public void ConsultarClientes()
        {
            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string query = "SELECT cd_cliente, nm_cliente, ds_email FROM tb_cliente";
                using (var comando = new MySqlCommand(query, conexao))
                {
                    conexao.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        Console.WriteLine("\n--- LISTA DE CLIENTES ---");
                        while (reader.Read())
                        {
                            Console.WriteLine($"ID: {reader["cd_cliente"]} | Nome: {reader["nm_cliente"]} | Email: {reader["ds_email"]}");
                        }
                    }
                }
            }
        }

    public void AlterarCliente(int id, string novoNome, string novoEmail)
    {
        using (var conexao = _conexaoBanco.ObterConexao())
        {
            string query = @"UPDATE tb_cliente 
                             SET nm_cliente = IF(@nome = '', nm_cliente, @nome), 
                                 ds_email = IF(@email = '', ds_email, @email) 
                             WHERE id_cliente = @id";
            
            using (var comando = new MySqlCommand(query, conexao))
            {
                comando.Parameters.AddWithValue("@nome", novoNome);
                comando.Parameters.AddWithValue("@email", novoEmail);
                comando.Parameters.AddWithValue("@id", id);
                
                conexao.Open();
                comando.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Dados do cliente atualizados com sucesso!");
    }

    public void CadastrarProduto(Produto produto)
    {
        using (var conexao = _conexaoBanco.ObterConexao())
        {
            string query = "INSERT INTO tb_produto (nm_produto, vl_preco) VALUES (@nome, @preco)";
            
            using (var comando = new MySqlCommand(query, conexao))
            {
                comando.Parameters.AddWithValue("@nome", produto.Nome);
                comando.Parameters.AddWithValue("@preco", produto.Preco);
                
                conexao.Open();
                comando.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Produto cadastrado com sucesso!");
    }

    public void ConsultarProdutos()
    {
        using (var conexao = _conexaoBanco.ObterConexao())
        {
            string query = "SELECT id_produto, nm_produto, vl_preco FROM tb_produto";
            
            using (var comando = new MySqlCommand(query, conexao))
            {
                conexao.Open();
                
                using (var reader = comando.ExecuteReader())
                {
                    Console.WriteLine("\n--- LISTA DE PRODUTOS ---");
                    
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["id_produto"]} | Produto: {reader["nm_produto"]} | Preço: R${reader["vl_preco"]}");
                    }
                }
            }
        }
    }

        public void AlterarProduto(int id, string novoNome, string novoPrecoTexto)
        {
            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string query = @"UPDATE tb_produto 
                                SET nm_produto = IF(@nome = '', nm_produto, @nome), 
                                    vl_preco = IF(@preco = '', vl_preco, CAST(REPLACE(@preco, ',', '.') AS DECIMAL(10,2))) 
                                WHERE id_produto = @id";
                
                using (var comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@nome", novoNome);
                    comando.Parameters.AddWithValue("@preco", novoPrecoTexto);
                    comando.Parameters.AddWithValue("@id", id);
                    
                    conexao.Open();
                    comando.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Dados do produto atualizados com sucesso!");
        }

        public int IniciarVenda(int idCliente)
        {
            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string query = "INSERT INTO tb_venda (fk_cliente) VALUES (@idC); SELECT LAST_INSERT_ID();";
                
                using (var comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@idC", idCliente);
                    conexao.Open();
                    
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        public double AdicionarItemVenda(int idVenda, int idProduto, int quantidade)
        {
            string nomeProduto = "";
            double precoProduto = 0;

            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string queryPreco = "SELECT nm_produto, vl_preco FROM tb_produto WHERE id_produto = @idP";
                
                using (var cmdPreco = new MySqlCommand(queryPreco, conexao))
                {
                    cmdPreco.Parameters.AddWithValue("@idP", idProduto);
                    conexao.Open();
                    
                    using (var reader = cmdPreco.ExecuteReader())
                    {
                        if (!reader.Read()) return 0; 
                        
                        nomeProduto = reader["nm_produto"].ToString();
                        precoProduto = Convert.ToDouble(reader["vl_preco"]);
                    }
                }

                double subtotal = precoProduto * quantidade;

                string queryItem = "INSERT INTO tb_itens_venda (fk_venda, fk_produto, qt_produto, vl_subtotal) VALUES (@idV, @idP, @qtd, @sub)";
                
                using (var cmdItem = new MySqlCommand(queryItem, conexao))
                {
                    cmdItem.Parameters.AddWithValue("@idV", idVenda);
                    cmdItem.Parameters.AddWithValue("@idP", idProduto);
                    cmdItem.Parameters.AddWithValue("@qtd", quantidade);
                    cmdItem.Parameters.AddWithValue("@sub", subtotal);
                    
                    cmdItem.ExecuteNonQuery();
                }
                
                Console.WriteLine($"\n[+] {quantidade}x {nomeProduto} lançado(s)! Subtotal do item: R$ {subtotal.ToString("N2", new CultureInfo("pt-BR"))}");
                
                return subtotal; 
            }
        }

        public double RemoverItemVenda(int idVenda, int idProduto)
        {
            double subtotalAbatido = 0;
            int idItem = 0;

            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string queryBusca = "SELECT id_item, vl_subtotal FROM tb_itens_venda WHERE fk_venda = @idV AND fk_produto = @idP ORDER BY id_item DESC LIMIT 1";
                
                using (var cmdBusca = new MySqlCommand(queryBusca, conexao))
                {
                    cmdBusca.Parameters.AddWithValue("@idV", idVenda);
                    cmdBusca.Parameters.AddWithValue("@idP", idProduto);
                    
                    conexao.Open();
                    
                    using (var reader = cmdBusca.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            idItem = Convert.ToInt32(reader["id_item"]);
                            subtotalAbatido = Convert.ToDouble(reader["vl_subtotal"]);
                        }
                    }
                }

                if (idItem > 0)
                {
                    string queryDelete = "DELETE FROM tb_itens_venda WHERE id_item = @idItem";
                    
                    using (var cmdDelete = new MySqlCommand(queryDelete, conexao))
                    {
                        cmdDelete.Parameters.AddWithValue("@idItem", idItem);
                        cmdDelete.ExecuteNonQuery();
                    }
                    Console.WriteLine($"\n[-] Item removido da nota! Valor estornado: R$ {subtotalAbatido.ToString("N2", new CultureInfo("pt-BR"))}");
                }
                else
                {
                    Console.WriteLine("\n[!] Produto não encontrado nesta nota para remover.");
                }
            }
            
            return subtotalAbatido;
        }

        public void FinalizarVenda(int idVenda, double valorTotal)
        {
            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string query = "UPDATE tb_venda SET vl_total_venda = @total WHERE id_venda = @idV";
                
                using (var comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@total", valorTotal);
                    comando.Parameters.AddWithValue("@idV", idVenda);
                    
                    conexao.Open();
                    comando.ExecuteNonQuery();
                }
            }

            double valorComissao = valorTotal * 0.10;
            
            CultureInfo culturaBR = new CultureInfo("pt-BR");

            Console.WriteLine($"\n--- Venda #{idVenda} Finalizada com Sucesso! ---");
            Console.WriteLine($"Valor Total da Nota: R$ {valorTotal.ToString("N2", culturaBR)}");
            Console.WriteLine($"Total de comissões a serem pagas: R$ {valorComissao.ToString("N2", culturaBR)}");
        }

        public void GerarRelatorioCSV()
        {
            string caminhoArquivo = "RelatorioGeral.csv";
            
            string conteudoCSV = "ID Venda;Data;Cliente;Produto;Qtd;Subtotal;Total da Venda\n";

            using (var conexao = _conexaoBanco.ObterConexao())
            {
                string query = @"
                    SELECT 
                        v.id_venda, v.dt_venda, c.nm_cliente, p.nm_produto, 
                        i.qt_produto, i.vl_subtotal, v.vl_total_venda
                    FROM tb_venda v
                    INNER JOIN tb_cliente c ON v.fk_cliente = c.id_cliente
                    INNER JOIN tb_itens_venda i ON v.id_venda = i.fk_venda
                    INNER JOIN tb_produto p ON i.fk_produto = p.id_produto
                    ORDER BY v.id_venda ASC";
                
                using (var comando = new MySqlCommand(query, conexao))
                {
                    conexao.Open();
                    
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            conteudoCSV += $"{reader["id_venda"]};{reader["dt_venda"]};{reader["nm_cliente"]};{reader["nm_produto"]};{reader["qt_produto"]};{reader["vl_subtotal"]};{reader["vl_total_venda"]}\n";
                        }
                    }
                }
            }
            
            File.WriteAllText(caminhoArquivo, conteudoCSV);
            Console.WriteLine($"\nRelatório gerado com sucesso em: {Path.GetFullPath(caminhoArquivo)}");
        }
    }
}