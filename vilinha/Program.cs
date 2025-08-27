using System.ComponentModel.Design;

Console.WriteLine("=== Calculadora de IMC ===");
bool calcularNovamente = false;
do
{

    Console.Write("digite seu peso (kg): ");
    double peso = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Digite sua altura (m): ");
    double altura = Convert.ToDouble(Console.ReadLine());

    double imc = peso / (altura * altura);


    if (imc < 18.5)
    {
        Console.WriteLine($"IMC de {imc} classificacao Baixo Peso");
    }
    else if (imc >= 18.6 && imc <= 24.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao Peso normal");
    }
    else if (imc >= 25 && imc <= 29.9)
    {
        Console.WriteLine($"IMC de {imc} classificao Sobrepeso");
    }
    else if (imc >= 30 && imc <= 34.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao Obesidade Grau I");
    }
    else if (imc >= 35 && imc < 39.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao Obesidade Grau II");
    }
    else
    {
        Console.WriteLine($"IMC de {imc} classificacao Obesidade Grau III");
    }

    Console.WriteLine("Deseja calcular o IMC novamente? (1 = Sim, 2 = Nao)");
    int decisao = Convert.ToInt32(Console.ReadLine());
    

    switch (decisao)
    {
        case 1:
            calcularNovamente = true;
            break;
        case 2:
            Console.WriteLine("\nObrigado por usar nosso luci");
            calcularNovamente = false;
            break;
    }

} while (calcularNovamente == true);
    