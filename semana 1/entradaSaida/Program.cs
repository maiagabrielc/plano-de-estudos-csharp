string nomeDoMolde;
int alturaEmContas;
int larguraEmContas;
double tamanhoDaConta;

Console.Write("Qual o nome do molde? ");
nomeDoMolde = Console.ReadLine();

Console.Write("Qual a largura em contas? ");
larguraEmContas = int.Parse(Console.ReadLine());

Console.Write("Qual a altura em contas? ");
alturaEmContas = int.Parse(Console.ReadLine());

Console.Write("Qual o tamanho da conta em mm? ");
tamanhoDaConta = double.Parse(Console.ReadLine());


Console.WriteLine($"Molde {nomeDoMolde}: {larguraEmContas} x {alturaEmContas} = {alturaEmContas * larguraEmContas} contas de {tamanhoDaConta}mm");
