namespace Aula10
{
        public class Program
    {
        public static void Main()
        {
            bool varContinue = true;

            while (varContinue)
            {

                Console.WriteLine("=====Calculadora Simples======");
                Console.WriteLine("Digite um numero: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Digite o segundo Numero:  ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                //Selecionar o tipo de operação

                Console.WriteLine("\n Escolha uma operação: ");
                Console.WriteLine("1. Adição (+)");
                Console.WriteLine("2. Subtração (-)");
                Console.WriteLine("3. Multiplicação (*)");
                Console.WriteLine("4. Divisão (/)");
                Console.WriteLine("Digite o numero da operação: ");
                int operation = Convert.ToInt32(Console.ReadLine());

                 double result = 0;
                 bool operacaoValida = true;

                //Condições
                if (operation == 1)
                {
                    result = num1 + num2;
                }
                else if (operation == 2)
                {
                    result = num1 - num2;
                }

                else if (operation == 3)
                {
                    result = num1 * num2;
                }
                else if (operation == 4)
                {
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                            Console.WriteLine("Erro: não pode dividir numero por zero ");
                            operacaoValida = false;
                    }
                }

                else
                {
                       Console.WriteLine("Operação inválida");
                       operacaoValida = false;
                }

               if (operacaoValida)
                {
                    Console.WriteLine("\nO resultado é: " + result + "\n");
                }

                Console.WriteLine("\nDESEJA REALIZAR outra operação (s/n) ? ");
                string response = Console.ReadLine();

                if (response != "s")
                {
                    varContinue = false;
                }

            }
            Console.WriteLine("Obrigado por usar a calculadora");
        }
    }


}
