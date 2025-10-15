using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Conta
    {
        public int Numero
        {
            get; 
            private set;
        }
        public double Saldo 
        { 
            get;
            private set;
        }
        public Cliente Titular 
        {
            get; 
            private set;
        }
        public Agencia Agencia
        {
            get; 
            private set;
        }
        public bool Valida 
        {
            get; 
            private set; 
        }

        public Conta(int numero, Cliente titular, Agencia agencia, double saldoInicial)
        {
            if (titular == null || titular.Valido == false)
            {
                Console.WriteLine(" Conta precisa de um titular válido.");
                Valida = false;
                return;
            }

            if (agencia == null)
            {
                Console.WriteLine(" Conta precisa estar vinculada a uma agência.");
                Valida = false;
                return;
            }

            if (saldoInicial < 10)
            {
                Console.WriteLine(" Saldo inicial mínimo é R$10,00.");
                Valida = false;
                return;
            }

            Numero = numero;
            Titular = titular;
            Agencia = agencia;
            Saldo = saldoInicial;
            Valida = true;

            agencia.AdicionarConta(this);
        }

        public void Depositar(double valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine(" Valor de depósito deve ser positivo.");
                return;
            }

            Saldo += valor;
            Console.WriteLine($" Depósito de R${valor:F2} realizado. Saldo atual: R${Saldo:F2}");
        }

        public void Sacar(double valor)
        {
            double taxa = 0.10;

            if (valor <= 0)
            {
                Console.WriteLine(" Valor inválido para saque.");
                return;
            }

            if (Saldo < valor + taxa)
            {
                Console.WriteLine(" Saldo insuficiente.");
                return;
            }

            Saldo -= (valor + taxa);
            Console.WriteLine($" Saque de R${valor:F2} realizado. Saldo restante: R${Saldo:F2}");
        }

        public void Transferir(Conta destino, double valor)
        {
            if (destino == null || destino.Valida == false)
            {
                Console.WriteLine(" Conta destino inválida.");
                return;
            }

            if (valor <= 0)
            {
                Console.WriteLine(" Valor inválido para transferência.");
                return;
            }

            if (Saldo < valor)
            {
                Console.WriteLine(" Saldo insuficiente para transferência.");
                return;
            }

            Saldo -= valor;
            destino.Saldo += valor;

            Console.WriteLine($" Transferência de R${valor:F2} realizada com sucesso!");
            Console.WriteLine($"→ Conta origem: R${Saldo:F2} | Conta destino: R${destino.Saldo:F2}");
        }
    }
}
