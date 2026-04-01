namespace FIAP.MultiTenantRegrasNegocio.Clientes.XPTO;

public class Desconto : IDesconto
{
    public decimal CalculaDesconto(decimal valor)
    {
        return valor * 0.80m; // 20% de desconto
    }
}
