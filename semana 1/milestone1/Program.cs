int larguraContas;
int alturaContas;
int totalContas;
int qtdPlacasAltura;
int qtdPlacasLargura;
const int larguraPlaca = 29;
const int alturaPlaca = 29;
int totalPlacas;

Console.Write("qual a largura em contas? ");
larguraContas = int.Parse(Console.ReadLine());

Console.Write("qual a altura em contas? ");
alturaContas = int.Parse(Console.ReadLine());

totalContas = larguraContas * alturaContas;

qtdPlacasAltura = alturaContas / alturaPlaca;

qtdPlacasLargura = larguraContas / larguraPlaca;

if (larguraContas % larguraPlaca > 0)
{
    qtdPlacasLargura += 1;
}

if (alturaContas % alturaPlaca > 0)
{
    qtdPlacasAltura += 1;
}

totalPlacas = qtdPlacasLargura * qtdPlacasAltura;

Console.WriteLine($"O molde com medidas de {larguraContas} contas x {alturaContas} contas tem um total de contas de {totalContas}");
Console.WriteLine($"Precisa de um total de {totalPlacas} placa(s) sendo {qtdPlacasLargura} placa(s) na largura e {qtdPlacasAltura} placa(s) na altura, considerando uma placa no tamanho de {larguraPlaca} x {alturaPlaca}");