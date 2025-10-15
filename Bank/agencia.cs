using Bank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Bank
{
    public class Agencia
    {
        public int Numero 
        {
            get; 
            set; 
        }
        public string CEP 
        { 
            get;
            set; 
        }
        public string Telefone 
        { 
            get; 
            set;
        }
        public Banco Banco 
        { 
            get; 
            set; 
        }
        public List<Conta> Contas 
        { 
            get;
            private set; 
        }

        public Agencia(int numero, string cep, string telefone, Banco banco)
        {
            if (banco == null)
            {
                throw new ArgumentNullException(nameof(banco), "Banco inválido. Agência não vinculada.");
            }

            Numero = numero;
            CEP = cep ?? throw new ArgumentNullException(nameof(cep));
            Telefone = telefone ?? throw new ArgumentNullException(nameof(telefone));
            Banco = banco;
            Contas = new List<Conta>();

            banco.AdicionarAgencia(this);
        }

        public void AdicionarConta(Conta conta)
        {
            if (conta == null)
            {
                Console.WriteLine("Erro. Conta não foi adicionada.");
                return;
            }

            Contas.Add(conta);
        }
    }
} 