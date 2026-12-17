using System;

namespace Cad_Baia.Models
{
    public class BaiaOvos
    {
        public int Id { get; set; }
        public int NumeroFilhote { get; set; }
        public int NumeroBaia { get; set; }
        public DateTime DataCadastro { get; set; }



        public void BaiaOvos(int id, int numeroFilhote, int numeroBaia, DateTime dataCadastro)
        {
            Id = id;
            NumeroFilhote = numeroFilhote;
            NumeroBaia = numeroBaia;
            DataCadastro = dataCadastro;
        }

    }

}