using Sistema_Bancario;
using Sistema_Bancario.models;
using static System.Net.Mime.MediaTypeNames;

namespace ProgramaBancario;

public static class Program
{

    public static void Main(string[] args)
    {
        

        //declaração das variaveis
        int idade;
        int numeroConta;
        string nomeDigitado;
        int escolhaConta = 0;

       
        //leitura das variaveis
        Console.WriteLine("antes de entrar no sistema nos de suas informações");
        Console.Write("Digite o nome: ");
        nomeDigitado = Console.ReadLine();
        Console.WriteLine("digite o numero da conta");
        numeroConta = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("digite sua idade");
        idade = Convert.ToInt32(Console.ReadLine());

        // instanciação de objetos
        ContaCorrente cCorrente = new ContaCorrente(numeroConta, nomeDigitado, 0);
        ContaPoupanca contaPoupanca = new ContaPoupanca(numeroConta, nomeDigitado, 0);
        ContaEmpresarial contaEmpresarial = new ContaEmpresarial(numeroConta, nomeDigitado, 0);
        List<object> contasCadastradas = new List<object> { cCorrente, contaPoupanca, contaEmpresarial };


      

        //verificação de idade
        if (idade < 18)
        {
            Console.WriteLine("nao pode fazer conta");
            return;
        }




        while (escolhaConta != 4)
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine("       SISTEMA BANCÁRIO     ");
            Console.WriteLine("══════════════════════════════");
            Console.WriteLine($"numero da conta {numeroConta}");
            Console.WriteLine($"Bem vindo {nomeDigitado}");
            Console.WriteLine("1 - Conta Corrente");
            Console.WriteLine("2 - Conta Poupança");
            Console.WriteLine("3 - Conta Empresarial");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            try
            {
                escolhaConta = int.Parse(Console.ReadLine());

                switch (escolhaConta)
                {
                    case 1:
                        Menu.MenuContaCorrente(cCorrente);
                        break;

                    case 2:
                        Menu.menuContaPoupanca(contaPoupanca);
                        break;

                    case 3:
                        Menu.menuContaEmpresarial(contaEmpresarial);
                        break;

                    case 4:
                        Console.WriteLine("Saindo do sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida! Escolha um número entre 1 e 4.");
                        Console.ReadKey();
                        break;
                }
            }
            catch (FormatException)
            {
               
                Console.WriteLine("\nErro: Formato inválido! Por favor, digite apenas números.");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"\nOcorreu um erro inesperado: {ex.Message}");
                Console.ReadKey();
            }
        }



        Console.WriteLine("-----------NOSSAS CONTAS------------");
        foreach (var conta in contasCadastradas)
        {
          
            string tipoConta = conta.GetType().Name;
            Console.WriteLine($"- Contas disponiveis atuais {tipoConta}");
        }
    }


}
