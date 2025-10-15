using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Cliente
    {
        public string Nome
        {
            get; 
            private set;
        }
        public string Cpf
        {
            get; 
            private set;
        }
        public int Idade 
        {
            get; 
            private set;
        }
        public bool Valido 
        { 
            get; 
            private set; 
        }

        public Cliente(string nome, string cpf, int idade)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine(" Nome do cliente não pode ser vazio.");
                Valido = false;
                return;
            }

            if (cpf.Length != 11)
            {
                Console.WriteLine(" CPF deve conter 11 dígitos.");
                Valido = false;
                return;
            }

            if (idade < 18)
            {
                Console.WriteLine(" Cliente deve ter mais de 18 anos.");
                Valido = false;
                return;
            }

            Nome = nome;
            Cpf = cpf;
            Idade = idade;
            Valido = true;
        }
    }
}