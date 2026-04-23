using System.Security.Cryptography;

const int limiteLinhaChegada = 30;
const int bonusAvançoExtra = 3;
const int penalidadeRecuo = 2;

int posicaoJogador = 0;

while (true)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("##############################");
        Console.WriteLine("##      Jogo dos Dados      ##");
        Console.WriteLine("##############################");
        Console.WriteLine("##     Rodada do Jogador    ##");
        Console.WriteLine("##############################");



        Console.Write("Pressione ENTER para lançar o dado...");
        Console.ReadLine();

        int resultadoJogador = RandomNumberGenerator.GetInt32(1, 7);

        posicaoJogador += resultadoJogador;

        Console.WriteLine("----------------------------------");
        Console.WriteLine($"O valor sorteado foi: {resultadoJogador}!");
        Console.WriteLine("----------------------------------");

        Console.WriteLine($"\nVocê esta na posição: {posicaoJogador} de {limiteLinhaChegada}");

        if  (posicaoJogador == 5 || posicaoJogador == 10 || posicaoJogador == 15 || posicaoJogador == 25)
        {
            Console.WriteLine($"\nEvento: Avanço de {bonusAvançoExtra} casas!");
            posicaoJogador += bonusAvançoExtra;

            Console.WriteLine($"\nVocê esta na posição {posicaoJogador} de {limiteLinhaChegada}");


        } else if  (posicaoJogador == 7 || posicaoJogador == 13 || posicaoJogador == 20)
        {
            Console.WriteLine($"\nEvento: Recuo de {penalidadeRecuo} casas!");
            posicaoJogador -= penalidadeRecuo;
            
            Console.WriteLine($"\nVocê esta na posição {posicaoJogador} de {limiteLinhaChegada}");
        }


        if (posicaoJogador >= limiteLinhaChegada)
        {
            Console.WriteLine("Parabéns você alcançou a linha de chegada!");
            Console.Write("----------------------------------------");
            Console.Write("Pressione ENTER para lançar o dado...");

            Console.ReadLine();
            break;


        }
        Console.Write("----------------------------------------");
        Console.Write("Pressione ENTER para lançar o dado...");

        Console.ReadLine();
    }

    Console.Write("Deseja continuar? (s/N): ");
    string? opcaoContinuar = Console.ReadLine()?.ToUpper();

    if (opcaoContinuar != "S")
    {
        break;
    }
}