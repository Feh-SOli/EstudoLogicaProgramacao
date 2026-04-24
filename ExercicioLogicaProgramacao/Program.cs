using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.AccessControl;

/* EXERCÍCIO DA APOSTILA EXERCÍCIOS DE ALGORITMOS DO GUSTAVO GUANABARA*/

/* 1- Escreva um programa que mostre na tela a mensagem "Olá, Mundo!" */
//Console.WriteLine("Olá, Mundo!");

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 2- Faça um programa que leia o nome de uma pessoa e mostre uma mensagem de boasvindas para ela:
Ex:
Qual é o seu nome? João da Silva
Olá João da Silva, é um prazer te conhecer! */
//string nome;
//console.write("qual é o seu nome? ");
//nome = console.readline();
//console.writeline("olá {0}, é um prazer te conhecer!", nome);

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 3- Crie um programa que leia o nome e o salário de um funcionário, mostrando no
final uma mensagem.
Ex:
Nome do Funcionário: Maria do Carmo
Salário: 1850,45
O funcionário Maria do Carmo tem um salário de R$1850,45 em Junho. */
//string nome;
//double salario;
//Console.Write("Nome do (a) funcionário (a): ");
//nome = Console.ReadLine();
//Console.Write("Salário: ");
//salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
//Console.WriteLine("O funcionário {0} tem um salário de R$ {1} em Junho.", nome, salario);

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 4- Desenvolva um algoritmo que leia dois números inteiros e mostre o somatório
entre eles.
Ex:
Digite um valor: 8
Digite outro valor: 5
A soma entre 8 e 5 é igual a 13. */
//Console.Write("Digite um valor: ");
//double numero1 = double.Parse(Console.ReadLine());
//Console.Write("Digite outro valor: ");
//double numero2 = double.Parse(Console.ReadLine());
//double resultado = numero1 + numero2;
//Console.WriteLine("A soma entre {0} e {1} é igual a {2}.", numero1, numero2, resultado);

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 5- Faça um programa que leia as duas notas de um aluno em uma matéria e mostre
na tela a sua média na disciplina.
Ex:
Nota 1: 4.5
Nota 2: 8.5
A média entre 4.5 e 8.5 é igual a 6.5*/
//Console.Write("Digite as notas do aluno: ");
//string[] notas = Console.ReadLine().Split(' ');
//double nota1 = double.Parse(notas[0], CultureInfo.InvariantCulture);
//double nota2 = double.Parse(notas[1], CultureInfo.InvariantCulture);

//Console.WriteLine("A quantidade de notas digitadas foi: {0}", notas.Length);

//double media = (nota1 + nota2) / notas.Length;

//Console.WriteLine("A média entre {0} e {1} é igual a {2}", nota1, nota2, media);

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 6- Faça um programa que leia um número inteiro e mostre o seu antecessor e seu
sucessor.
Ex:
Digite um número: 9
O antecessor de 9 é 8
O sucessor de 9 é 10 */
//Console.Write("Digite um número: ");
//int numero = int.Parse(Console.ReadLine());
//int antecessor = numero - 1;
//int sucessor = numero + 1;
//Console.WriteLine("O antecessor de {0} é {1}", numero, antecessor);
//Console.WriteLine("O sucessor de {0} é {1}", numero, sucessor);

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 7- Crie um algoritmo que leia um número real e mostre na tela o seu dobro e a
sua terça parte.
Ex:
Digite um número: 3.5
O dobro de 3.5 é 7.0
A terça parte de 3.5 é 1.16666 */
//Console.Write("Digite um número: ");
//double numero = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
//double dobro = numero * 2;
//double terca = numero / 3;
//Console.WriteLine("O dobro de {0} é {1}", numero.ToString(CultureInfo.InvariantCulture), dobro.ToString("F1", CultureInfo.InvariantCulture));
//Console.WriteLine("A terça parte de {0} é {1}", numero.ToString(CultureInfo.InvariantCulture), terca.ToString("F5", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 8- Desenvolva um programa que leia uma distância em metros e mostre os valores
relativos em outras medidas.
Ex:
Digite uma distância em metros: 185.72
A distância de 85.7m corresponde a:
0.18572Km    1857.2dm
1.8572Hm     18572.0cm
18.572Dam    185720.0mm */

//Console.Write("Digite uma distância em metros: ");
//double metros = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
//double quilometro = metros / 1000;
//double hectometro = metros / 100;
//double decametro = metros / 10;
//double decimetro = metros * 10;
//double centimetros = metros * 100;
//double milimetro = metros * 1000;
//Console.WriteLine("A distância de {0}m corresponde a: ", metros.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine("{0}Km", quilometro.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine("{0}Hm", hectometro.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine("{0}Dam", decametro.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine("{0}dm", decimetro.ToString(CultureInfo.InvariantCulture));
//Console.WriteLine("{0}cm", centimetros.ToString("F1", CultureInfo.InvariantCulture));
//Console.WriteLine("{0}mm", milimetro.ToString("F1", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 9- Faça um algoritmo que leia quanto dinheiro uma pessoa tem na carteira (em R$)
e mostre quantos dólares ela pode comprar. Considere US$1,00 = R$3,45. */

//Console.Write("Informa a quantidade de dinheiro que você tem na carteira em R$: ");
//double carteira = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
//double dolar = 3.45;
//double dinheiro = carteira / dolar;
//Console.WriteLine("Com o valor de R${0} você pode comprar US${1}", carteira.ToString(CultureInfo.InvariantCulture), dinheiro.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 10- Faça um algoritmo que leia a largura e altura de uma parede, calcule e mostre a área a ser pintada e a quantidade de tinta necessária para o serviço,
sabendo que cada litro de tinta pinta uma área de 2metros quadrados. */

//Console.Write("Digite o valor da largura e da altura respectivamente em metros: ");
//string[] medidas = Console.ReadLine().Split(" ");
//double largura = double.Parse(medidas[0], CultureInfo.InvariantCulture);
//double altura = double.Parse(medidas[1], CultureInfo.InvariantCulture);

//double area = largura * altura;
//double litro = 2;

//double qtdLitro = area / litro;

//Console.WriteLine("A area a ser pintada é de {0}m e a quantidade de tinta necessária para pintar a area é de {1}L", 
//       area.ToString("F2", CultureInfo.InvariantCulture), qtdLitro.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 11- Desenvolva uma lógica que leia os valores de A, B e C de uma equação do segundo grau e mostre o valor de Delta. */

//Console.Write("Digite valores para A, B e C: ");
//string[] valores = Console.ReadLine().Split(",");
//double a = int.Parse(valores[0]);
//double b = int.Parse(valores[1]);
//double c = int.Parse(valores[2]);

//double delta = Math.Pow(b, 2) - 4 * a * c;

//if (delta > 0)
//{
//    Console.WriteLine("O valor de delta para os valores de A = {0}, B = {1} e C = {2} é igual a {3}", a, b, c, delta);
//} else
//{
//    Console.WriteLine("Não existem raízes reais para delta negativo: {0}", delta);
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 12- Crie um programa que leia o preço de um produto, calcule e mostre o seu PREÇO PROMOCIONAL, com 5% de desconto. */

//Console.Write("Digite o preço do produto: ");
//double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
//double percentual = 5;
//double desconto = preco * (percentual / 100);
//double precoFinal = preco - desconto;
//Console.WriteLine("O preço do produto promocional com 5% de desconto é de R${0}", precoFinal.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 13- Faça um algoritmo que leia o salário de um funcionário, calcule e mostre o seu novo salário, com 15% de aumento. */

//Console.Write("Digite o seu salário: ");
//double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
//double percentual = 15;
//double aumento = salario * (percentual / 100);
//double salarioFinal = salario + aumento;
//Console.WriteLine("O seu salário final com aumento de 15% de desconto é de R${0}", salarioFinal.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 14- A locadora de carros precisa da sua ajuda para cobrar seus serviços. Escreva um programa que pergunte a quantidade de Km percorridos por um carro alugado e a
quantidade de dias pelos quais ele foi alugado. Calcule o preço total a pagar, sabendo que o carro custa R$90 por dia e R$0,20 por Km rodado. */

//Console.Write("Informe a quantidade de km's rodado e por quantos dias o mesmo estava alugado: ");
//string[] resposta = Console.ReadLine().Split(" ");
//double kmRodado = double.Parse(resposta[0], CultureInfo.InvariantCulture);
//int qtdDias = int.Parse(resposta[1]);
//double diaria = 90;
//double precoKm = 0.20;

//double precoPagar = (diaria * qtdDias) + (precoKm * kmRodado);

//Console.WriteLine("O valor a pagar por ter ficado com o carro {0} dias e ter rodado {1}km é de R${2}", 
//    qtdDias, kmRodado.ToString("F2", CultureInfo.InvariantCulture), precoPagar.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 15- Crie um programa que leia o número de dias trabalhados em um mês e mostre o salário de um funcionário, sabendo que ele trabalha 8 horas por dia e ganha R$25
por hora trabalhada. */

//Console.Write("Informe a quantidade de dias trabalhados: ");
//int diasTrab = int.Parse(Console.ReadLine());
//double valorHora = 25;
//double horaDia = 8;

//double qtdHoras = diasTrab * horaDia;
//double salario = valorHora * qtdHoras;

//Console.WriteLine("O salário a ser pago ao funcionário que trabalhou {0} dias é de R${1}", diasTrab, salario.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 16- [DESAFIO] Escreva um programa para calcular a redução do tempo de vida de um fumante. Pergunte a quantidade de cigarros fumados por dias e quantos anos ele
já fumou. Considere que um fumante perde 10 min de vida a cada cigarro. Calcule quantos dias de vida um fumante perderá e exiba o total em dias. */

//Console.Write("Informe a quantidade de cigarros que você fuma por dia e a quantos anos você fuma: ");
//string[] resposta = Console.ReadLine().Split(" ");
//int qtdCigDia = int.Parse(resposta[0]);
//int anos = int.Parse(resposta[1]);
//int dias = 365;
//int minDia = 1440;
//int perdaVida = 10; // (minutos)

//int anoParaDia = anos * dias;

//int calculoPerdaMin = qtdCigDia * anoParaDia * perdaVida;

//double diasPerdidos = (double)calculoPerdaMin / minDia;

//Console.WriteLine("O total de vida que você perderá por dia, fumando {0} cigarros por dia em {1} anos é de {2} dias.", qtdCigDia, anos, diasPerdidos.ToString("F2", CultureInfo.InvariantCulture));

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 17- Escreva um programa que pergunte a velocidade de um carro. Caso ultrapasse 80Km/h, exiba uma mensagem dizendo que o usuário foi multado. Nesse caso, exiba
o valor da multa, cobrando R$5 por cada Km acima da velocidade permitida. */
