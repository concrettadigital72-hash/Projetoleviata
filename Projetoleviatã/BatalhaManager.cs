// Arquivo: BatalhaManager.cs (Com UI Polida e IA Inimiga)
namespace Projetoleviata
{
    public class BatalhaManager
    {
        private List<Jogador> _equipe;
        private List<Inimigo> _inimigos;
        private List<string> _logDeBatalha;

        public BatalhaManager(List<Jogador> equipe, List<Inimigo> inimigos)
        {
            _equipe = equipe;
            _inimigos = inimigos;
            _logDeBatalha = new List<string>();
        }

        public void IniciarBatalha()
        {
            Console.Clear();
            DesenharLayoutBatalha();
            AdicionarLog("Batalha iniciada!");
            Console.ReadKey();

            while (_equipe.Any(j => j.EstaVivo()) && _inimigos.Any(i => i.EstaVivo()))
            {
                foreach (var jogador in _equipe)
                {
                    if (jogador.EstaVivo() && _inimigos.Any(i => i.EstaVivo()))
                    {
                        TurnoDoJogador(jogador);
                    }
                }

                foreach (var inimigo in _inimigos)
                {
                    if (inimigo.EstaVivo() && _equipe.Any(j => j.EstaVivo()))
                    {
                        TurnoDoInimigo(inimigo);
                    }
                }
            }
            ExibirFimDeBatalha();
        }

        #region // --- Lógica da Interface (UI) ---
        private void DesenharLayoutBatalha()
        {
            Console.Clear();
            UIHelper.DesenharCaixa(0, 0, 40, 12); // Caixa da Equipe
            UIHelper.EscreverNaCaixa(0, 0, "EQUIPE");

            UIHelper.DesenharCaixa(42, 0, 40, 12); // Caixa dos Inimigos
            UIHelper.EscreverNaCaixa(42, 0, "INIMIGOS");

            UIHelper.DesenharCaixa(0, 13, 82, 10); // Caixa do Log de Batalha
            UIHelper.EscreverNaCaixa(0, 13, "LOG DE BATALHA");
        }

        private void AdicionarLog(string mensagem)
        {
            _logDeBatalha.Add(mensagem);
            if (_logDeBatalha.Count > 7)
            {
                _logDeBatalha.RemoveAt(0);
            }
            AtualizarLog();
        }

        private void AtualizarLog()
        {
            UIHelper.LimparArea(1, 15, 80, 7);
            for (int i = 0; i < _logDeBatalha.Count; i++)
            {
                Console.SetCursorPosition(2, 15 + i);
                Console.Write(_logDeBatalha[i]);
            }
        }

        private void AtualizarStatusUI()
        {
            UIHelper.LimparArea(1, 2, 38, 9);
            for (int i = 0; i < _equipe.Count; i++)
            {
                Console.SetCursorPosition(2, 2 + (i * 2));
                var j = _equipe[i];
                Console.Write($"{j.Nome} | HP: {j.Vida}/{j.VidaMaxima} | SH: {j.Escudo}/{j.EscudoMaximo}");
            }

            UIHelper.LimparArea(43, 2, 38, 9);
            for (int i = 0; i < _inimigos.Count; i++)
            {
                Console.SetCursorPosition(44, 2 + (i * 2));
                var e = _inimigos[i];
                if (e.EstaVivo())
                    Console.Write($"{e.Nome} | HP: {e.Vida}/{e.VidaMaxima} | SH: {e.Escudo}/{e.EscudoMaximo}");
                else
                    Console.Write($"{e.Nome} | --- DERROTADO ---");
            }
        }
        #endregion

        #region // --- Lógica dos Turnos ---
        private void TurnoDoJogador(Jogador jogador)
        {
            AtualizarStatusUI();
            AdicionarLog($"Turno de {jogador.Nome}. Escolha uma ação.");

            UIHelper.LimparArea(1, 24, 80, 1);
            Console.SetCursorPosition(2, 24);
            Console.Write("[1] Atacar [2] Habilidade [3] Item");

            ConsoleKeyInfo escolha = Console.ReadKey(true);

            switch (escolha.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    TurnoAtaque(jogador);
                    break;
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    TurnoHabilidade(jogador);
                    break;
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    TurnoItem(jogador);
                    break;
                default:
                    AdicionarLog("Opção inválida! Turno perdido.");
                    Console.ReadKey();
                    break;
            }
        }

        // MUDANÇA PRINCIPAL: Este método agora usa a IA do inimigo para escolher um alvo.
        private void TurnoDoInimigo(Inimigo inimigo)
        {
            AdicionarLog($"Turno de {inimigo.Nome}.");

            List<Jogador> alvosVivos = _equipe.Where(j => j.EstaVivo()).ToList();
            if (!alvosVivos.Any()) return;

            Jogador? alvo = null;

            // Lógica de decisão da IA
            switch (inimigo.ComportamentoAI)
            {
                case AIType.Agressivo:
                    alvo = alvosVivos.OrderBy(j => (double)j.Vida / j.VidaMaxima).First();
                    AdicionarLog($"{inimigo.Nome} foca no alvo mais fraco: {alvo.Nome}!");
                    break;

                case AIType.Tatico:
                    alvo = alvosVivos.FirstOrDefault(j => j == _equipe.First());
                    if (alvo == null) alvo = alvosVivos[new Random().Next(alvosVivos.Count)];
                    AdicionarLog($"{inimigo.Nome} executa um ataque tático em {alvo.Nome}!");
                    break;

                case AIType.Aleatorio:
                default:
                    alvo = alvosVivos[new Random().Next(alvosVivos.Count)];
                    break;
            }

            int danoDoInimigo = (int)(inimigo.DanoBase * DificuldadeManager.ModificadorDano);
            AdicionarLog($"{inimigo.Nome} ataca {alvo.Nome}!");
            alvo.ReceberDano(danoDoInimigo);
            Console.ReadKey();
        }
        #endregion

        #region // --- Lógica das Ações ---
        private void TurnoAtaque(Jogador jogador)
        {
            Inimigo? alvo = EscolherAlvoInimigo();
            if (alvo != null)
            {
                int dano = jogador.DanoDeAtaque;
                AdicionarLog($"{jogador.Nome} ataca {alvo.Nome} com {jogador.ArmaEquipada?.Nome ?? "os punhos"}!");
                alvo.ReceberDano(dano);
                Console.ReadKey();
            }
        }

        private void TurnoHabilidade(Jogador jogador)
        {
            // Lógica de Habilidade
            AdicionarLog("Sistema de Habilidades em equipe em desenvolvimento!");
            Console.ReadKey();
        }

        private void TurnoItem(Jogador jogador)
        {
            // Lógica de Item
            AdicionarLog("Sistema de Itens em desenvolvimento!");
            Console.ReadKey();
        }

        private Inimigo? EscolherAlvoInimigo()
        {
            List<Inimigo> alvosVivos = _inimigos.Where(i => i.EstaVivo()).ToList();
            if (!alvosVivos.Any()) return null;

            UIHelper.LimparArea(1, 24, 80, 1);
            Console.SetCursorPosition(2, 24);
            string prompt = "Escolha um alvo: ";
            for (int i = 0; i < alvosVivos.Count; i++)
            {
                prompt += $"[{i + 1}] {alvosVivos[i].Nome} ";
            }
            Console.Write(prompt);

            while (true)
            {
                ConsoleKeyInfo escolha = Console.ReadKey(true);
                if (int.TryParse(escolha.KeyChar.ToString(), out int indice) && indice > 0 && indice <= alvosVivos.Count)
                {
                    return alvosVivos[indice - 1];
                }
            }
        }
        #endregion

        private void ExibirFimDeBatalha()
        {
            Console.Clear();
            Console.WriteLine("--- FIM DA BATALHA ---");
            if (_equipe.Any(j => j.EstaVivo()))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("VITÓRIA!");
                Console.ResetColor();
                int xpTotal = _inimigos.Sum(i => i.XpConcedido);
                Console.WriteLine($"A equipe ganhou {xpTotal} de XP.");
                foreach (var jogador in _equipe)
                {
                    if (jogador.EstaVivo())
                    {
                        int pontosAntes = jogador.PontosDeAtributo;
                        jogador.GanharExperiencia(xpTotal);
                        if (jogador.PontosDeAtributo > pontosAntes)
                        {
                            Console.WriteLine($"\n{jogador.Nome} subiu de nível!");
                            Console.WriteLine("Pressione qualquer tecla para abrir o menu de atributos...");
                            Console.ReadKey();
                            MenuUpgrade menu = new MenuUpgrade(jogador);
                            menu.AbrirMenuDeAtributos();
                        }
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("DERROTA! Sua equipe foi eliminada.");
                Console.ResetColor();
            }
            Console.WriteLine("\nPressione qualquer tecla para voltar ao mapa...");
            Console.ReadKey();
        }
    }
}
