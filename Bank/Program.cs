using Bank;
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Sistema Bancário FOA ===\n");

        Banco banco = new Banco("Banco FOA", 123);
        Agencia agencia = new Agencia(1, "27310000", "24 99999-8888", banco);

        Cliente cliente1 = new Cliente("Igor", "12345678901", 22);
        Cliente cliente2 = new Cliente("Guilherme", "10987654321", 25);

        Conta conta1 = new Conta(123456, cliente1, agencia, 1000.00);
        Conta conta2 = new Conta(654321, cliente2, agencia, 2341.42);

        if (!conta1.Valida || !conta2.Valida)
        {
            Console.WriteLine("Uma das contas não foi criada corretamente.");
            return;
        }

        Console.WriteLine("\n--- Operações ---");
        conta1.Depositar(500);
        conta2.Sacar(200);
        conta1.Transferir(conta2, 300);

        Console.WriteLine("\n--- Saldos Finais ---");
        Console.WriteLine($"Conta 1 ({conta1.Titular.Nome}): R${conta1.Saldo:F2}");
        Console.WriteLine($"Conta 2 ({conta2.Titular.Nome}): R${conta2.Saldo:F2}");

        Console.WriteLine($"\nBanco: {banco.Nome} | Agência: {agencia.Numero}");
        Console.WriteLine("=====================================");
    }
}
