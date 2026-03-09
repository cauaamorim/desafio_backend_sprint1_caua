namespace Sistema_Bancario.models
{
    abstract class ContaBanco : IBanco
    {
        public int numeroConta { get; set; }
        public string nomeTitular { get; set; }
        private double Saldo { get; set; }
        
        protected double saldo { 
            get
            {
                return Saldo; 
            } set {
                if (value >= 0)  
                    Saldo = value;
                else
                    Console.WriteLine("Operação inválida: saldo não pode ser negativo.");
            }

        }

        public double mostrarSaldo {
            get {
                return Saldo;
            }
        }

        public double novoSaldo { get; set; }


        public ContaBanco(int numeroConta, string nomeTitular, double saldoInicial)
        {
            this.numeroConta = numeroConta;
            this.nomeTitular = nomeTitular;
            this.Saldo = saldoInicial;
        }

        public virtual void Depositar(double valorDepostiar)
        {

            if (valorDepostiar <= 0)
            {
                Console.WriteLine("Valor de depósito inválido. O valor deve ser maior que zero.");
            }
            else
            {
               novoSaldo = saldo += valorDepostiar;
                Console.WriteLine($"Depósito realizado com sucesso. Novo saldo: {novoSaldo}");
            }

        }


        public virtual void Sacar(double valorSacar)
        {
            if (valorSacar > saldo)
            {
                Console.WriteLine("tente novamente pois o valor esta mais alto que seu saldo");
            }
            else
            {
              novoSaldo =  saldo -= valorSacar;
                Console.WriteLine($"Saque realizado com sucesso. Novo saldo: {novoSaldo}");
            }


        }
    }

}
