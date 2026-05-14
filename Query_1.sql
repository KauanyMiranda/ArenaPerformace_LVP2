EXPLAIN SELECT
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