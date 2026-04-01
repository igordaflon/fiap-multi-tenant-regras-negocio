namespace FIAP.MultiTenantRegrasNegocio.Clientes.Microsoft;

public class Desconto : IDesconto
{
    public decimal CalculaDesconto(decimal valor)
    {
        return valor * 0.85m; // 15% de desconto
    }
}
