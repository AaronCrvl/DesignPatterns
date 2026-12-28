namespace BrTransportes.Infrastructure.Pattern.Strategies.Interfaces
{
    public interface IFreteStrategy
    {
        decimal Calcular(decimal peso, int distancia);
    }
}
