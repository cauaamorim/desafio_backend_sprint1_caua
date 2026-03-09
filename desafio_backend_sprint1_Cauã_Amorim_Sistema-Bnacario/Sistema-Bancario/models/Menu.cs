using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_Bancario.models;

internal class Menu
{

    public static void MenuContaCorrente(ContaCorrente conta)
    {
        int opcao = 0;

        while (opcao != 3)
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("    CONTA CORRENTE");
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("Titular: " + conta.nomeTitular);
            Console.WriteLine("Saldo: R$ " + conta.mostrarSaldo);
            Console.WriteLine();
            Console.WriteLine("1 - Sacar");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Voltar");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Valor para saque: ");
                    double valorSaque = double.Parse(Console.ReadLine());
                    conta.Sacar(valorSaque);
                    break;

                case 2:
                    Console.Write("Valor para depósito: ");
                    double valorDeposito = double.Parse(Console.ReadLine());
                    conta.Depositar(valorDeposito);
                    break;

                case 3:
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
    




   public static void menuContaPoupanca(ContaPoupanca contaP)
    {
        int opcao = 0;

        while (opcao != 3)
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("    CONTA POUPANÇA");
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("Titular: " + contaP.nomeTitular);
            Console.WriteLine("Saldo: R$ " + contaP.mostrarSaldo);
            Console.WriteLine();
            Console.WriteLine("1 - Sacar");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Voltar");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Valor para saque: ");
                    double valorSaque = double.Parse(Console.ReadLine());
                    contaP.Sacar(valorSaque);
                    break;

                case 2:
                    Console.Write("Valor para depósito: ");
                    double valorDeposito = double.Parse(Console.ReadLine());
                    contaP.Depositar(valorDeposito);
                    break;

                case 3:
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }


  public  static void menuContaEmpresarial(ContaEmpresarial contaEMP)
    {
        int opcao = 0;

        while (opcao != 4)
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("    CONTA EMPRESARIAL");
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("Titular: " + contaEMP.nomeTitular);
            Console.WriteLine("Saldo: R$ " + contaEMP.mostrarSaldo);
            Console.WriteLine();
            Console.WriteLine("1 - Sacar");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Emprestimo");
            Console.WriteLine("4 - Voltar");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Valor para saque: ");
                    double valorSaque = double.Parse(Console.ReadLine());
                    contaEMP.Sacar(valorSaque);
                    break;

                case 2:
                    Console.Write("Valor para depósito: ");
                    double valorDeposito = double.Parse(Console.ReadLine());
                    contaEMP.Depositar(valorDeposito);
                    break;


                case 3:
                    Console.WriteLine("digite o quanto de emprestimo voce precisa : ");
                    double valorEmprestimo = double.Parse(Console.ReadLine());
                    contaEMP.SoliciaEmprestimo(valorEmprestimo);
                    break;

                case 4:
                    return;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
