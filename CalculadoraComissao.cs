using System;
using System.Collections.Generic;

class CalculadoraComissao {
    static void Main(string[] args) {
        // Lista com as vendas (como se tivesse vindo de um arquivo)
        List<Venda> vendas = new List<Venda>(){
            // João
            new Venda("João Silva", 1200.50),
            new Venda("João Silva", 950.75),
            new Venda("João Silva", 1800.00),
            new Venda("João Silva", 1400.30),
            new Venda("João Silva", 1100.90),
            new Venda("João Silva", 1550.00),
            new Venda("João Silva", 1700.80),
            new Venda("João Silva", 250.30),
            new Venda("João Silva", 480.75),
            new Venda("João Silva", 320.40),

            // Maria
            new Venda("Maria Souza", 2100.40),
            new Venda("Maria Souza", 1350.60),
            new Venda("Maria Souza", 950.20),
            new Venda("Maria Souza", 1600.75),
            new Venda("Maria Souza", 1750.00),
            new Venda("Maria Souza", 1450.90),
            new Venda("Maria Souza", 400.50),
            new Venda("Maria Souza", 180.20),
            new Venda("Maria Souza", 90.75),

            // Carlos
            new Venda("Carlos Oliveira", 800.50),
            new Venda("Carlos Oliveira", 1200.00),
            new Venda("Carlos Oliveira", 1950.30),
            new Venda("Carlos Oliveira", 1750.80),
            new Venda("Carlos Oliveira", 1300.60),
            new Venda("Carlos Oliveira", 300.40),
            new Venda("Carlos Oliveira", 500.00),
            new Venda("Carlos Oliveira", 125.75),

            // Ana
            new Venda("Ana Lima", 1000.00),
            new Venda("Ana Lima", 1100.50),
            new Venda("Ana Lima", 1250.75),
            new Venda("Ana Lima", 1400.20),
            new Venda("Ana Lima", 1550.90),
            new Venda("Ana Lima", 1650.00),
            new Venda("Ana Lima", 75.30),
            new Venda("Ana Lima", 420.90),
            new Venda("Ana Lima", 315.40)
        };

        // Dicionário para somar as comissões por vendedor
        Dictionary<string, double> totalComissao = new Dictionary<string, double>();

        // Processar cada venda
        foreach (var v in vendas) {
            double comissao = CalcularComissao(v.Valor);

            if (!totalComissao.ContainsKey(v.Vendedor)) {
                totalComissao[v.Vendedor] = 0;
            }

            totalComissao[v.Vendedor] += comissao;
        }

        // Exibir o resultado final
        Console.WriteLine("=== Total de Comissão por Vendedor ===");
        foreach (var item in totalComissao) {
            Console.WriteLine(item.Key + ": R$ " + item.Value.ToString("F2"));
        }

        Console.ReadLine();
    }

    // Função que aplica as regras da comissão
    static double CalcularComissao(double valor) {
        if (valor < 100) {
            return 0;
        } else if (valor < 500) {
            return valor * 0.01; // 1%
        } else {
            return valor * 0.05; // 5%
        }
    }
}

// Classe simples para armazenar vendedor e valor da venda
class Venda {
    public string Vendedor { get; set; }
    public double Valor { get; set; }

    public Venda(string vendedor, double valor) {
        Vendedor = vendedor;
        Valor = valor;
    }
}