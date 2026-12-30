using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Validacoes;

public class LimiteCreditoHandler : PedidoValidationHandlerBase
{
    protected override Task<Result> ValidarAsync(Cliente cliente, IReadOnlyCollection<ItemPedido> itens)
    {
        var total = itens.Sum(i => i.Preco * i.Quantidade);
        if (total > cliente.LimiteCredito)
        {
            return Task.FromResult(Result.Failure("limite_credito_insuficiente", "Limite de credito insuficiente"));
        }
        return Task.FromResult(Result.Success());
    }
}
