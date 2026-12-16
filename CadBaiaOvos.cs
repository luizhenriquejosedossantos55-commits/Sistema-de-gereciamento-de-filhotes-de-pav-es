using System;

namespace BaiaOvos.Models
{
    public class CadBaiaOvos 
    {
        public int Id { get; set; }
        public int Qtd_Ovos { get; set; }
        public int NumeroBaia { get; set; }
        public DateTime DataCadastro { get; set; }


        public void BaiaOvos(int id, int qtd_Ovos, int numeroBaia, DateTime dataCadastro)
        {
            Id = id;
            Qtd_Ovos = qtd_Ovos;
            NumeroBaia = numeroBaia;
            DataCadastro = dataCadastro;
        }


    }


}