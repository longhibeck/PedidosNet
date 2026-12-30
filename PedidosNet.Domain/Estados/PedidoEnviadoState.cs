using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Estados;

public class PedidoEnviadoState : PedidoStateBase
{
    public override PedidoStatus Status => PedidoStatus.Enviado;

    public override Result Entregar(Pedido pedido)
    {
        pedido.AlterarEstado(new PedidoEntregueState());
        return Result.Success();
    }
}
