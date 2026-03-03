using System;

namespace GestaoEstacionamento.Models
{
    public class PagamentoDinheiro : IPagamento
    {
        public void Finalizar(decimal valor)
        {
            Console.WriteLine("Pagamento em dinheiro:");
            Console.WriteLine($"  Total a pagar: R$ {valor:0.00}");
            Console.Write("  Valor entregue pelo cliente: R$ ");
            var entrada = Console.ReadLine();
            if (!decimal.TryParse(entrada, out var entregue))
            {
                Console.WriteLine("Entrada inválida. Pagamento cancelado.");
                return;
            }

            var troco = entregue - valor;
            if (troco < 0)
            {
                Console.WriteLine($"Valor insuficiente. Faltam R$ {-troco:0.00}. Pagamento cancelado.");
                return;
            }

            Console.WriteLine($"Troco devido: R$ {troco:0.00}");
            Console.WriteLine("Operação concluída. Obrigado!");
        }
    }
}