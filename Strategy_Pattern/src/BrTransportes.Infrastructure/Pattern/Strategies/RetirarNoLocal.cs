using BrTransportes.Infrastructure.Pattern.Strategies.Interfaces;

namespace BrTransportes.Infrastructure.Pattern.Strategies
{
    public sealed class RetirarNoLocal : IFreteStrategy
    {
        public decimal Calcular(decimal peso, int distancia) => 0;
    }
}
