using System;

namespace AppConsumo
{
    public class Program
    {
        public static void Main()
        {
            string marcaVeiculo = "Chevrolet"; 
            string modeloVeiculo = "Onix"; 

            double distancia = 150.0; 
            double consumoMedio = 12.0;
            double litrosNecessarios = distancia / consumoMedio;

            string mensagemFinal = $"O cálculo de {litrosNecessarios:F2} litros está pronto para o seu {marcaVeiculo} {modeloVeiculo}.";

            Console.WriteLine(mensagemFinal);
        }
    }
}
