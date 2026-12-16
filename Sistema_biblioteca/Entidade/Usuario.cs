using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_biblioteca.Entidade
{
    public class Usuario
    {
        private int _ID;
        private string _Nome;
        private string _Email;
        private string _Senha;
        private bool _Status;
        private Role _Cargo;

        public Usuario(int id, string nome, string email, string senha, bool status, Role cargo)
        {
            this._ID = id;
            this._Nome = nome;
            this._Email = email;
            this._Senha = senha;
            this._Status = status;
            this._Cargo = cargo;
        }

        public override string ToString()
        {
            return "Dados do usuário:\n" +
                "\nID: " + this._ID +
                "\nNome: " + this._Nome +
                "\nEmail: " + this._Email +
                "\nStatus: " + this._Status +
                "\nCargo: " + this._Cargo;
        }

    }
}
