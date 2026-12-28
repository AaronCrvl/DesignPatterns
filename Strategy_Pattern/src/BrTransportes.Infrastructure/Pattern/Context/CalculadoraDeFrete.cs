using BrTransportes.Infrastructure.Pattern.Context.Interfaces;
using BrTransportes.Infrastructure.Pattern.Strategies.Interfaces;

namespace BrTransportes.Infrastructure.Pattern.Context
{
    public sealed class CalculadoraDeFrete : IFreteContext
    {
        private IFreteStrategy _estrategia;
        
        public CalculadoraDeFrete(IFreteStrategy estrategia)
        {
            _estrategia = estrategia;
        }

        public void Usar(IFreteStrategy novaEstrategia)
        {
            _estrategia = novaEstrategia;
        }

        public decimal CalcularFrete(decimal peso, int distancia)
        {
            return _estrategia.Calcular(peso, distancia);
        }
    }
}
