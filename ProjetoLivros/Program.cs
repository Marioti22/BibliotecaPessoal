//VARIÁVEIS
int resposta;
bool sucesso;


//MÉTODOS
void Menu()
{
    Console.WriteLine("-- Biblioteca Pessoal --");
    Console.WriteLine("1 - Cadastrar um Livro");
    Console.WriteLine("2 - Listar Livros Cadastrados");
    Console.WriteLine("3 - Sair");
}


//CODE PRINCIPAL
do
{
    Menu();
    Console.WriteLine("Digite sua escolha:");
    sucesso = int.TryParse(Console.ReadLine(), out resposta);
    if(sucesso)
    {

    }
    else
    {
        Console.WriteLine("Por favor, digite um número");
    }
} while (resposta != 3);