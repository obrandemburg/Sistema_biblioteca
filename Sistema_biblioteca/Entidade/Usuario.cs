using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_biblioteca.Entidade
{
    public class Usuario
    {
        private int ID;
        private string Nome;
        private string Email;
        private string Senha;
        private bool Status;
        private Role Cargo;

        public Usuario(int id, string nome, string email, string senha, bool status, Role cargo)
        {
            this.ID = id;
            this.Nome = nome;
            this.Email = email;
            this.Senha = senha;
            this.Status = status;
            this.Cargo = cargo;
        }

        public override string ToString()
        {
            return "Dados do usuário:\n" +
                "\nID: " + this.ID +
                "\nNome: " + this.Nome +
                "\nEmail: " + this.Email +
                "\nStatus: " + this.Status +
                "\nCargo: " + this.Cargo;
        }

    }
}
