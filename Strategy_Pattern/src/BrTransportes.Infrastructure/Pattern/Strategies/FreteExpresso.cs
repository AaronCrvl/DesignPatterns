using BrTransportes.Infrastructure.Pattern.Strategies.Interfaces;

namespace BrTransportes.Infrastructure.Pattern.Strategies
{
    public sealed class FreteExpresso : IFreteStrategy
    {
        public static decimal Calcular(decimal peso, int distancia) => 3 * (peso * 0.5m) + (distancia * 0.2m);
    }
}
