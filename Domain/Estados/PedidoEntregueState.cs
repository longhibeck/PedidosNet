namespace PedidosNet.Domain.Estados;

public class PedidoEntregueState : PedidoStateBase
{
    public override PedidoStatus Status => PedidoStatus.Entregue;
}
