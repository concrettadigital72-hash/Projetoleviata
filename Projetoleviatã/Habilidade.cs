// Arquivo: Habilidade.cs
namespace Projetoleviata
{
    public class Habilidade
    {
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public int Dano { get; private set; }
        public int CustoDeMana { get; private set; }

        public Habilidade(string nome, string descricao, int dano, int custoDeMana)
        {
            Nome = nome;
            Descricao = descricao;
            Dano = dano;
            CustoDeMana = custoDeMana;
        }
    }
}