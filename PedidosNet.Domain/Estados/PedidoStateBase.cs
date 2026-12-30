using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Estados;

public abstract class PedidoStateBase : IPedidoState
{
    public abstract PedidoStatus Status { get; }

    public virtual Result Aprovar(Pedido pedido) => TransacaoInvalida("aprovar");

    public virtual Result Processar(Pedido pedido) => TransacaoInvalida("processar");

    public virtual Result Enviar(Pedido pedido) => TransacaoInvalida("eviar");

    public virtual Result Entregar(Pedido pedido) => TransacaoInvalida("entregar");

    protected Result TransacaoInvalida(string operacao)
    {
        return Result.Failure("PEDIDO_TRANSCAO_INVALIDA", $"Um pedido no estado {Status} nao pode realizar a operacao '{operacao}'.");
    }
}
