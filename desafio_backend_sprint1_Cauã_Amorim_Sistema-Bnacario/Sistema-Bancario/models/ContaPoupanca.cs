namespace Sistema_Bancario.models;

internal class ContaPoupanca : ContaBanco , IBanco
{
    
    
        public double rendimento = 0.05;
        public ContaPoupanca(int numeroConta, string nomeTitular, double saldo)
             : base(numeroConta, nomeTitular, saldo)
        {
        }


        public override void Depositar(double ValorDepositar)
        {
            base.Depositar(ValorDepositar);

            if (ValorDepositar > 0)
            {
                double bonus = ValorDepositar * rendimento;
                Console.WriteLine($"Rendimento obtido: {rendimento}");
            }
        }


        public override void Sacar(double valorSacar)
        {
            base.Sacar(valorSacar);
        }

    }

