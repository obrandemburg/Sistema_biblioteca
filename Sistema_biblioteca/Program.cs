using Sistema_biblioteca.Entidade;

namespace Sistema_Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Usuario user1 = new Usuario(1, "Matheus", "gdmatheus12@gmail.com", "1234", true, Role.Administrador);
            Console.WriteLine(user1);

            Livro livro1 = new Livro(1, "Capitães da areia", "Jorge Amado", "Sem descrição");
            //Console.WriteLine(livro1);

            Biblioteca biblioteca = Biblioteca.Instancia;

            biblioteca.Post_Livro(livro1);

            foreach (var livro in biblioteca.Get_Livros())
            {
                Console.WriteLine(livro);
            }
            
        }
    }
}