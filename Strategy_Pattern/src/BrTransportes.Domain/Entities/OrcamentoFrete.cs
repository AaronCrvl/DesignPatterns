using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BrTransportes.Domain.Entities
{
    public sealed class OrcamentoFrete
    {
        decimal pNR_PESO { get; set; }
        int pNR_DISTANCIA { get; set; }

        public OrcamentoFrete(decimal peso, int distancia)
        {
            pNR_PESO = peso;
            pNR_DISTANCIA = distancia;
        }

        public decimal NR_PESO { get { return pNR_PESO; } set { pNR_PESO = value; } }

        public int NR_DISTANCIA { get { return pNR_DISTANCIA; } set { pNR_DISTANCIA = value; } }
    }
}