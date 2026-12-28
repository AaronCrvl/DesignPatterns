using BrTransportes.Infrastructure.Pattern.Strategies.Interfaces;

namespace BrTransportes.Infrastructure.Pattern.Context.Interfaces
{
    public interface IFreteContext
    {
        void Usar(IFreteStrategy novaEstrategia);
        decimal CalcularFrete(decimal peso, int distancia);
    }
}
