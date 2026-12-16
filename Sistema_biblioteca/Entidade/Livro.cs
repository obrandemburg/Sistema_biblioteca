using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_biblioteca.Entidade
{
    public class Livro
    {
        private int _ID;
        private string _Titulo;
        private string _Autor;
        //private DateOnly _PublicadoEm;
        private string _Descricao;

        public Livro(int id, string titulo, string autor, string descricao)
        {
            this._ID = id;
            this._Titulo = titulo;
            this._Autor = autor;
            this._Descricao = descricao;
        }

        public override string ToString()
        {
            return "\nID: " + this._ID +
                "\nTítulo: " + this._Titulo +
                "\nAutor: " + this._Autor +
                "\nDescrição: " + this._Descricao;
        }
    }
}
