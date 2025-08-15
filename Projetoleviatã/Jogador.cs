namespace Projetoleviata
{
    public class Jogador : Personagem
    {
        public ClassePersonagem Classe { get; set; }

        // CORREÇÃO: Mudamos 'private set' para 'set' para permitir que o SaveManager
        // altere a experiência ao carregar um jogo.
        public int Experiencia { get; set; }

        // ... (resto das propriedades e métodos sem alterações)
        public int PontosDeAtributo { get; set; }
        public int XpParaProximoNivel { get; private set; }
        public Arma? ArmaEquipada { get; private set; }
        public List<Habilidade> Habilidades { get; private set; }
        public List<Item> Inventario { get; private set; }
        public int DanoDeAtaque
        {
            get
            {
                int danoDaArma = ArmaEquipada != null ? ArmaEquipada.Dano : 5;
                return danoDaArma + this.Forca;
            }
        }
        public Jogador(string nome, int vida, int escudo, int mana, int forca, int poderBiotico)
            : base(nome, vida, escudo, mana, forca, poderBiotico)
        {
            Experiencia = 0;
            XpParaProximoNivel = 100;
            ArmaEquipada = null;
            Habilidades = new List<Habilidade>();
            PontosDeAtributo = 0;
            Inventario = new List<Item>();
        }
        public void AdicionarItemAoInventario(Item item)
        {
            Inventario.Add(item);
            Console.WriteLine($"{item.Nome} foi adicionado ao inventário.");
        }
        public void UsarPocao(Pocao pocao)
        {
            if (Inventario.Contains(pocao))
            {
                Vida += pocao.QuantidadeDeCura;
                if (Vida > VidaMaxima)
                {
                    Vida = VidaMaxima;
                }
                Inventario.Remove(pocao);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{Nome} usou {pocao.Nome} e recuperou {pocao.QuantidadeDeCura} de vida!");
                Console.ResetColor();
            }
        }
        public void EquiparArma(Arma novaArma)
        {
            ArmaEquipada = novaArma;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{Nome} equipou {novaArma.Nome} (Dano Base: {novaArma.Dano}).");
            Console.ResetColor();
        }
        public override void ExibirStatus()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"--- {Nome} (Nível {Nivel}) ---");
            Console.ResetColor();
            Console.WriteLine($"Vida: {Vida} / {VidaMaxima}");
            Console.WriteLine($"Escudo: {Escudo} / {EscudoMaximo}");
            Console.WriteLine($"Mana: {Mana} / {ManaMaxima}");
            Console.WriteLine($"XP: {Experiencia} / {XpParaProximoNivel}");
            Console.WriteLine($"Força: {Forca} | Poder Biótico: {PoderBiotico}");
            string nomeDaArma = ArmaEquipada?.Nome ?? "Desarmado";
            Console.WriteLine($"Arma: {nomeDaArma} (Dano Total: {DanoDeAtaque})");
            Console.WriteLine("--------------------");
        }
        public void AprenderHabilidade(Habilidade novaHabilidade)
        {
            Habilidades.Add(novaHabilidade);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{Nome} aprendeu a habilidade: {novaHabilidade.Nome}!");
            Console.ResetColor();
        }
        public void GanharExperiencia(int xpGanha)
        {
            Experiencia += xpGanha;
            Console.WriteLine($"{Nome} ganhou {xpGanha} de XP!");
            if (Experiencia >= XpParaProximoNivel)
            {
                SubirDeNivel();
            }
        }
        private void SubirDeNivel()
        {
            Nivel++;
            Experiencia -= XpParaProximoNivel;
            XpParaProximoNivel = (int)(XpParaProximoNivel * 1.5);
            VidaMaxima += 10;
            Vida = VidaMaxima;
            EscudoMaximo += 5;
            Escudo = EscudoMaximo;
            ManaMaxima += 10;
            Mana = ManaMaxima;
            PontosDeAtributo += 3;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"*** {Nome} subiu para o nível {Nivel}! ***");
            Console.WriteLine($"Você ganhou 3 Pontos de Atributo!");
            Console.ResetColor();
        }
    }
}