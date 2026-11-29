int larguraEmContas;
int alturaEmContas;
double tamanhoDaConta;

Console.Write("qual a largura em contas? ");
larguraEmContas = int.Parse(Console.ReadLine());

Console.Write("qual a altura em contas? ");
alturaEmContas = int.Parse(Console.ReadLine());

Console.Write("qual o tamanho da conta? ");
tamanhoDaConta = double.Parse(Console.ReadLine());

/* int metade = larguraEmContas / 2.0; */
Console.WriteLine();
Console.WriteLine($"Com a largura de {larguraEmContas} contas e altura de {alturaEmContas}, o total de contas é de {larguraEmContas * alturaEmContas}");
Console.WriteLine($"Se considerarmos uma placa de 29x29 pinos, cabem {larguraEmContas / 29} inteiras na largura");
Console.WriteLine($"e sobram {larguraEmContas % 29}");

Console.WriteLine($"A largura do molde em centímetros é de {(larguraEmContas * tamanhoDaConta) / 10}");

Console.WriteLine($"Experimento: {(larguraEmContas / 2):F1} // {(larguraEmContas / 2.0).GetType()}");