using System.Runtime.Serialization;

namespace ValidadorDeCpf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número de CPF: ");

            string? cpf = Console.ReadLine();
            double cpfDouble;

            cpf = cpf.Replace(".", string.Empty).Replace("-", string.Empty);

            while (cpf.Length != 11 || !double.TryParse(cpf, out cpfDouble) || IsSameNumber(cpf) || !IsValid(cpf) || cpf == "12345678909")
            {
                Console.WriteLine("CPF inválido. Tente novamente: ");
                cpf = Console.ReadLine();
                cpf = cpf.Replace(".", string.Empty).Replace("-", string.Empty);
                string cpfParteUm = cpf.Substring(0, 9);
                string cpfDigitos = cpf.Substring(10);
            }

            Console.WriteLine("CPF válido.");
            Console.ReadLine();


        }
        static bool IsSameNumber (string cpf)
        {
            char[] listCpf = cpf.ToCharArray();

            for (int i = 1; i < cpf.Length; i++)
            {
                if (listCpf[i] != listCpf[i-1])
                {
                    return false;
                }
            }

            return true;
        }

        static bool IsValid (string cpf)
        {
            string cpfParteUm = cpf.Substring(0, 9);
            string cpfDigitos = cpf.Substring(0, 10);
            string cpfDigitoUm = cpf.Substring(9, 1);
            string cpfDigitoDois = cpf.Substring(10);
            int multiplicacaoUm = 0;
            int multiplicacaoDois = 0;
            int restoUm = 0;
            int restoDois = 0;
            int digitoUm = 0;
            int digitoDois = 0;


            for (int i = 0; i < cpfParteUm.Length; i++)
            {
                multiplicacaoUm = multiplicacaoUm + Convert.ToInt32(cpfParteUm[i].ToString()) * (10 - i);
                restoUm = multiplicacaoUm % 11;

                

            }
            
            if (restoUm < 2)
            {
                digitoUm = 0;
            }
            else
            {
                digitoUm = 11 - restoUm;
            }
        
            for (int i = 0; i < cpfDigitos.Length; i++)
            {
                multiplicacaoDois = multiplicacaoDois + Convert.ToInt32(cpfDigitos[i].ToString()) * (11 - i);
                restoDois = multiplicacaoDois % 11;

                
            }
            
            if(restoDois < 2)
            {
                digitoDois = 0;
            }
            else
            {
                digitoDois = 11 - restoDois;
            }

            if(digitoUm.ToString() != cpfDigitoUm || digitoDois.ToString() != cpfDigitoDois)
            {
                return false;
            }

            return true;
        }
    }
}
