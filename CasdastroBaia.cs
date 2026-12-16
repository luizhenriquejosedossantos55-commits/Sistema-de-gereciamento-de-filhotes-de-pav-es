using System;

namespace Cad_Baia.Models
{
    public class CadastroBaia
    {
        public int Id { get; set; }
        public string Macho { get; set; }
        public string Femea { get; set; }  
        public int NumeroBaia { get; set; }
        public DateTime DataCadastro { get; set; }


        public void CadastroBaia(int id, string macho, string femea, int numeroBaia, DateTime dataCadastro)
        {
            Id = id;
            Macho = macho;
            Femea = femea;
            NumeroBaia = numeroBaia;
            DataCadastro = dataCadastro;
        }

        public void Cadastro(CadastroBaia cadastroBaia)
        {
        }
    }
}