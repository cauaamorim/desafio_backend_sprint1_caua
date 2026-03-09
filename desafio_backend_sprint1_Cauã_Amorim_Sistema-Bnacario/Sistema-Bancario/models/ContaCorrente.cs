namespace Sistema_Bancario.models;

internal class ContaCorrente : ContaBanco , IBanco
{
  
    
        public double TaxaCorrente = 0.9;
        public ContaCorrente(int numeroConta, string nomeTitular, double saldo)
            : base(numeroConta, nomeTitular, saldo)
        {
        }

        public override void Depositar(double valorDepostiar)
        {
            base.Depositar(valorDepostiar);
        }


        public override void Sacar(double valorSacar)
        {


            if (valorSacar > saldo)
            {
                Console.WriteLine("tente novamente pois o valor esta mais alto que seu saldo");
            }
            else if (valorSacar <= saldo)
            {
                saldo -= (valorSacar * TaxaCorrente);
                Console.WriteLine($"Saque realizado com sucesso. Novo saldo: {saldo}");
            }
        }



    }

