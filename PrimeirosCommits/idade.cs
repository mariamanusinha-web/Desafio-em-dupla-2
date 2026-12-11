Console.WriteLine("Qual seu nome?");
string nome = Console.ReadLine();

Console.WriteLine("Qual sua idade?");
int idade = 
int.Parse (Console.ReadLine());

Console.WriteLine("Seu nome é: " + nome);
Console.WriteLine("Sua idade é: " + idade);

if (idade >= 18)
{
    Console.WriteLine("Você é maior de idade!");
}
else
{
    Console.WriteLine("Você é menor de idade!");
}