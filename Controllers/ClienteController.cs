using Microsoft.AspNetCore.Mvc;
using ArenaPerformance.Models;
using MySqlConnector;

namespace ArenaPerformance.Controllers;

public class ClienteController : Controller
{
    private readonly string _connectionString =
        "Server=10.49.6.160;Port=3306;Database=ecommerce_db;Uid=svc_ecommerce_ro;Pwd=senha_segura_123;";

    public IActionResult Cliente(string nomeCliente = "")
    {
        List<Cliente> lista = new();

        using MySqlConnection conn = new MySqlConnection(_connectionString);

        conn.Open();
        
        string sql = @"
            SELECT
                c.nome AS NomeCliente,
                c.cidade AS Cidade,
                SUM(p.valor_total) AS TotalGasto,
                COUNT(p.id) AS QuantidadePedidos
            FROM clientes c
                     INNER JOIN pedidos p
                                ON p.cliente_id = c.id
            WHERE
                c.cidade = 'Ji-Paraná'
              AND p.data_pedido >= CURDATE() - INTERVAL 90 DAY
              AND c.nome LIKE CONCAT(@nomeCliente, '%')
            GROUP BY
                c.id,
                c.nome,
                c.cidade
            HAVING
                COUNT(p.id) > 5
            ORDER BY
                TotalGasto DESC;
          ";

        MySqlCommand cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@nomeCliente", nomeCliente);

        MySqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Cliente
            {
                Nome = reader["NomeCliente"].ToString(),
                Cidade = reader["Cidade"].ToString(),
                Valor = Convert.ToDecimal(reader["TotalGasto"]),
                Quantidade = Convert.ToInt32(reader["QuantidadePedidos"])
            });
        }

        ViewBag.NomeCliente = nomeCliente;

        return View(lista);
    }
}