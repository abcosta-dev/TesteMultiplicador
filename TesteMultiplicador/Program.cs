using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        new AulaIntro().Rodar();
    }
}
class AulaIntro
{
    public void Rodar()
    {
        int tamanhoBaralho = 100;

        List<(int valor, int multiplicador)> criarBaralho(int tamanho)
        {
            var baralho = new List<(int, int)>();
            var rand = new Random();

            for (int i = 1; i <= tamanho; i++)
            {
                baralho.Add((i, rand.Next(1, 5)));
            }
            return baralho;
        }

        List<(int valor, int multiplicador)> embaralhar(List<(int valor, int multiplicador)> baralho)
        {
            var rand = new Random();
            return baralho.OrderBy(x => rand.Next()).ToList();
        }

        (int valor, int multiplicador) darCarta(List<(int valor, int multiplicador)> baralho)
        {
            int posicaoPrimeiraCarta = 0;
            var carta = baralho[posicaoPrimeiraCarta];
            baralho.RemoveAt(posicaoPrimeiraCarta);
            return carta;
        }

        var baralho = criarBaralho(tamanhoBaralho);
        List<(int valor, int multiplicador)> baralhoEmbaralhado = embaralhar(baralho);

        var carta1 = darCarta(baralhoEmbaralhado);
        var carta2 = darCarta(baralhoEmbaralhado);

        var pontuacaoJogador1 = carta1.valor * carta1.multiplicador;
        var pontuacaoJogador2 = carta2.valor * carta2.multiplicador;

        if (pontuacaoJogador1 > pontuacaoJogador2)
        {
            Console.WriteLine($"Jogador 1 ganhou! Carta: {carta1.valor}x{carta1.multiplicador}={pontuacaoJogador1} vs Carta: {carta2.valor}x{carta2.multiplicador}={pontuacaoJogador2}");
        }
        else if (pontuacaoJogador2 > pontuacaoJogador1)
        {
            Console.WriteLine($"Jogador 2 ganhou! Carta: {carta1.valor}x{carta1.multiplicador}={pontuacaoJogador1} vs Carta: {carta2.valor}x{carta2.multiplicador}={pontuacaoJogador2}");
        }
        else
        {
            Console.WriteLine($"Empate! Carta: {carta1.valor}x{carta1.multiplicador}={pontuacaoJogador1} vs Carta: {carta2.valor}x{carta2.multiplicador}={pontuacaoJogador2}");
        }
    }
}