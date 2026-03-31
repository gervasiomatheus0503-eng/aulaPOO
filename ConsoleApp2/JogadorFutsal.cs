using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class JogadorFutsal
    {
        public string nome;
        public int idade;
        public int gols;
        public double peso;
        public double altura;
        public String time;
        public String posicao;
        protected override void CadastrarJogador()
        {
            Console.WriteLine("INSIRA O NOME DO JOGADOR: ");
            nome = Console.ReadLine();
            Console.WriteLine("INSIRA A IDADE DO JOGADOR: ");
            idade = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("INSIRA A QUANTIDADE DE GOLS DO JOGADOR: ");
            gols = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("INSIRA O PESO DO JOGADOR EM KG: ");
            peso = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("INSIRA A ALTURA DO JOGADOR: ");
            altura = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("INSIRA O TIME DO JOGADOR: ");
            time = Console.ReadLine();
            Console.WriteLine("INSIRA A POSIÇÃO DO JOGADOR: ");
            posicao = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("O jogador" + nome + "possui" + idade + "anos e marcou" + gols + "jogador na posição" + "de" + posicao + "pelo time" + time + ".");
            Console.WriteLine("DADOS TECNICOS");
            Console.WriteLine("NOME " + nome);
            Console.WriteLine("IDADE: " + idade);
            Console.WriteLine("POSICAO " + posicao);
            Console.WriteLine("ALTURA" + altura); }
    }