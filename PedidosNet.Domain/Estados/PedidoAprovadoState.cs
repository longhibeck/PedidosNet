using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Estados;

public class PedidoAprovadoState : PedidoStateBase
{
    public override PedidoStatus Status => PedidoStatus.Aprovado;

    public override Result Processar(Pedido pedido)
    {
        pedido.AlterarEstado(new PedidoProcessandoState());
        return Result.Success();
    }
}