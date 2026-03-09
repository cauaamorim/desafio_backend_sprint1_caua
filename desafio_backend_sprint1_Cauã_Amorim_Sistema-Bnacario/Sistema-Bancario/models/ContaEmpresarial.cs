namespace Sistema_Bancario.models;

internal class ContaEmpresarial : ContaBanco , IBanco

{


    double LimiteEmprestimo = 10000;
        public ContaEmpresarial(int numeroConta, string nomeTitular, double saldo)
            : base(numeroConta, nomeTitular, saldo)
        {
        }

        public override void Depositar(double valorDepostiar)
        {
            base.Depositar(valorDepostiar);
        }

        public override void Sacar(double valorSacar)
        {
            base.Sacar(valorSacar);

        }

        public void SoliciaEmprestimo(double valorEmprestimo)
        {


            if (valorEmprestimo > LimiteEmprestimo)
            {
                Console.WriteLine("nao é possivel pedir emprestimo");
            }
            else if (valorEmprestimo <= LimiteEmprestimo)
            {
                saldo += valorEmprestimo;
                Console.WriteLine($"Emprestimo aprovado. Novo saldo: {saldo}");
            }
        }

    }

