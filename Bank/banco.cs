using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    using System;
    using System.Collections.Generic;

    public class Banco
    {
        public string Nome
        {
            get;
            set;
        }
        public int Numero
        {
            get;
            set;
        }
        public List<Agencia> Agencias
        {
            get;
            private set;
        }

        public Banco(string nome, int numero)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine(" Nome do banco inválido.");
                return;
            }

            Nome = nome;
            Numero = numero;
            Agencias = new List<Agencia>();
        }

        public void AdicionarAgencia(Agencia agencia)
        {
            if (agencia == null)
            {
                Console.WriteLine(" Agência inválida. Não foi adicionada.");
                return;
            }

            Agencias.Add(agencia);
        }

    }
}