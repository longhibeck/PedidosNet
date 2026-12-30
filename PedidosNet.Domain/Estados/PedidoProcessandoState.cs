using PedidosNet.Domain.Entities;

namespace PedidosNet.Domain.Estados;

public class PedidoProcessandoState : PedidoStateBase
{
    public override PedidoStatus Status => PedidoStatus.Processando;

    public override Result Enviar(Pedido pedido)
    {
        pedido.AlterarEstado(new PedidoEnviadoState());
        return Result.Success();
    }
}
