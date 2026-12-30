using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Estados;

public class PedidoEmAnaliseState : PedidoStateBase
{
    public override PedidoStatus Status => PedidoStatus.EmAnalise;

    public override Result Aprovar(Pedido pedido)
    {
        pedido.AlterarEstado(new PedidoAprovadoState());
        return Result.Success();
    }
}
