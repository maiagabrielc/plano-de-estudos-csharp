int opcaoMenu;
int larguraEmContas;
int alturaEmContas;
string conta = "o";
do
{
    Console.WriteLine("1 - Calcular contas de uma placa\r\n2 - Ver a regra de medida\r\n0 - Sair");
    while (!int.TryParse(Console.ReadLine(), out opcaoMenu))
    {
        Console.Write("Digite uma opção válida - 0, 1 ou 2: ");
    }
    switch (opcaoMenu)
    {
        case 1:
            do {
                Console.Write("Largura: ");
            } while (!int.TryParse(Console.ReadLine(), out larguraEmContas) || larguraEmContas <= 0);

            do
            {
                Console.Write("Altura: ");
            }
            while (!int.TryParse(Console.ReadLine(), out alturaEmContas) || alturaEmContas <= 0);
            Console.WriteLine($"\nO total em contas é {larguraEmContas * alturaEmContas}\n");
            for (int coluna = 0; coluna < alturaEmContas; coluna++)
            {
                for (int fileira = 0; fileira < larguraEmContas; fileira++)
                {
                    Console.Write(conta);
                }
                Console.WriteLine();
            }
            Console.WriteLine("");
            break;
        case 2:
            Console.WriteLine("Largura e altura precisam ser maiores que zero.");
            break;
        case 0:
            Console.WriteLine("Até logo.");
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
while (opcaoMenu != 0);
