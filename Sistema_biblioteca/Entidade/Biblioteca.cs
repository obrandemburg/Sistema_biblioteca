using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Sistema_biblioteca.Entidade
{
    public class Biblioteca
    {
        private string _Nome;
        private List<Livro> livros = new List<Livro>();
        private static readonly Biblioteca _Instancia = new Biblioteca();

        private Biblioteca(){}

        public static Biblioteca Instancia
        {
            get { return _Instancia; }
        }

        //CRUD para livros

        //Retorna os livros
        public List<Livro> Get_Livros()
        {
            return this.livros;
        }

        //Adiciona Livro
        public void Post_Livro(Livro livro)
        {
            this.livros.Add(livro);
        }
    }
}
