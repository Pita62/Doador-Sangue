Console.WriteLine("Solicite a idade do usuário. Avalie se ele pode ser doador de sangue (ou seja, possui idade entre 18 e 67 anos). Informe o resultado da avaliação.");
Console.WriteLine("Digite a idade do usuário:");
int idade = Convert.ToInt32(Console.ReadLine());
if (idade >= 18 && idade <= 67)
{
    Console.WriteLine("O usuário pode ser doador de sangue.");
}
else
{
    Console.WriteLine("O usuário não pode ser doador de sangue.");
}
