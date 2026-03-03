using System;

namespace GestaoEstacionamento.Models
{
    /// <summary>
    /// Interface base para qualquer forma de pagamento utilizada no sistema.
    /// Implementações devem executar o processo de finalização de uma cobrança
    /// e podem interagir com o usuário (Console) para obter dados adicionais.
    /// </summary>
    public interface IPagamento
    {
        /// <summary>
        /// Efetua a finalização do pagamento de um determinado valor.
        /// Dependendo da modalidade, poderá calcular taxas, solicitar
        /// entrada de valores ou gerar chaves de recebimento.
        /// </summary>
        /// <param name="valor">Valor bruto a ser pago (antes de taxas ou descontos).</param>
        void Finalizar(decimal valor);
    }
}