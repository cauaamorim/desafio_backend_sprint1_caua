namespace Sistema_Bancario.models
{
    internal interface IBanco
    {
        void Depositar(double valorDepositar);
        void Sacar(double valorSacar);

    }
}