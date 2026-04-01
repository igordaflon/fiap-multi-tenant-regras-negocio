namespace FIAP.MultiTenantRegrasNegocio.Clientes.Contoso;

public class Desconto : IDesconto
{
    public decimal CalculaDesconto(decimal valor)
    {
        return valor * 0.90m; // 10% de desconto
    }
}
