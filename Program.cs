Console.WriteLine("+----- Análise de Crédito -----+\n");

Console.Write("Digite o valor do empréstimo desejado:... ");
decimal vlemprestimo = Convert.ToDecimal(Console.ReadLine());

Console.Write("Digite a quantidade de parcelas que deseja pagar:... ");
int qtparcela = Convert.ToInt32(Console.ReadLine());

Console.Write("Digite o valor da sua renda:... ");
decimal vlrenda = Convert.ToDecimal(Console.ReadLine());

decimal vlparcela = vlemprestimo / qtparcela;
decimal mpp = vlrenda / 100 * 30;

Console.WriteLine($"Parcelas: {qtparcela}");
Console.WriteLine($"Maior valor de parcela permitido: {vlparcela:N2}");

if (vlparcela > mpp)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Parcela não autorizada!");
    Console.ResetColor();
}
else
{
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Parcela autorizada!");
        Console.ResetColor();
}