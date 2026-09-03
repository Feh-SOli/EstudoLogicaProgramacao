using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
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

//Console.WriteLine("Qual a velocidade do carro?");
//int velocidade = int.Parse(Console.ReadLine());
//int valorMulta;
//int valorCobrado = 5;
//int kmAcima;
//int velocidadeMaxima = 80;

//if (velocidade > velocidadeMaxima)
//{
//    kmAcima = velocidade - velocidadeMaxima;
//    valorMulta = kmAcima * valorCobrado;

//    Console.WriteLine("Você foi multado no valor de R${0} por estar acima da velocidade máxima da via que é de {1}Km/h.", valorMulta, velocidadeMaxima);
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 18) Faça um programa que leia o ano de nascimento de uma pessoa, calcule a idade dela e depois mostre se ela pode ou não votar. */

//Console.WriteLine("Qual sua data de nascimento?");
//DateTime dataNascimento = DateTime.Parse(Console.ReadLine());
//DateTime dataAtual = DateTime.Today;

//int idade = dataAtual.Year - dataNascimento.Year;

//if (dataAtual < dataNascimento.AddYears(idade))
//{
//    Console.WriteLine("Adicionando a idade " + idade + " no ano de nascimento da pessoa: " + dataNascimento.AddYears(idade));
//    idade--; 
//} 
//if (idade >= 16)
//{
//    Console.WriteLine("Você já pode votar!");
//} else
//{
//    Console.WriteLine("Você ainda não pode votar por ter menos de 16 anos.");
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 19) Crie um algoritmo que leia o nome e as duas notas de um aluno, calcule a sua média e mostre na tela. No final, analise a média e mostre se o aluno teve ou
não um bom aproveitamento (se ficou acima da média 7.0). */

//Console.WriteLine("Digite o nome do aluno: ");
//string nome = Console.ReadLine();
//Console.Write("Digite as notas do aluno {0}: ", nome);
//string[] notas = Console.ReadLine().Split(' ');
//double nota1 = double.Parse(notas[0], CultureInfo.InvariantCulture);
//double nota2 = double.Parse(notas[1], CultureInfo.InvariantCulture);
//double media = (nota1 + nota2) / notas.Length;

//if (media >= 7)
//{
//    Console.WriteLine("O aluno {0} teve um bom aproveitamento, pois a média {1} foi igual ou maior que a média de corte que é 7.0.", nome, media.ToString("F1", CultureInfo.InvariantCulture));
//} 
//else
//{
//    Console.WriteLine("O aluno {0} não teve um bom aproveitamento, pois a média {1} foi menor que a média de corte que é 7.0.", nome, media.ToString("F1", CultureInfo.InvariantCulture));
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 20) Desenvolva um programa que leia um número inteiro e mostre se ele é PAR ou ÍMPAR. */
//Console.WriteLine("Digite um número inteiro qualquer: ");
//int numero = int.Parse(Console.ReadLine());

//if (numero % 2 == 0)
//{
//    Console.WriteLine("O número {0} digitado é par!", numero);
//}
//else
//{
//    Console.WriteLine("O número {0} digitado é ímpar!", numero);
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 21) Faça um algoritmo que leia um determinado ano e mostre se ele é ou não BISSEXTO. */

//Console.WriteLine("Digite um ano: ");
//int ano = int.Parse(Console.ReadLine());

//if ((ano % 400 == 0) || ((ano % 4 == 0) && (ano % 100 != 0)))
//{
//    Console.WriteLine("O ano {0} é ano bissexto.", ano);
//} else
//{
//    Console.WriteLine("O ano {0} não é um ano bissexto.", ano);
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 22) Escreva um programa que leia o ano de nascimento de um rapaz e mostre a sua situação em relação ao alistamento militar.
- Se estiver antes dos 18 anos, mostre em quantos anos faltam para o alistamento.
- Se já tiver depois dos 18 anos, mostre quantos anos já se passaram do alistamento. */

//Console.WriteLine("Qual sua data de nascimento?");
//DateTime dataNascimento = DateTime.Parse(Console.ReadLine());
//DateTime dataAtual = DateTime.Today;

//int idade = dataAtual.Year - dataNascimento.Year;
//DateTime aniversario18Anos = dataNascimento.AddYears(18);

//if (dataAtual < dataNascimento.AddYears(idade))
//{
//    Console.WriteLine("Adicionando a idade " + idade + " no ano de nascimento da pessoa: " + dataNascimento.AddYears(idade));
//    idade--;
//}
//if (idade > 18)
//{
//    TimeSpan diferenca = dataAtual - aniversario18Anos; // calcular quantos dias já se passaram desde os 18 anos
//    //int diferenca = dataAtual.Year - aniversario18Anos.Year; calcula o ano sem considerar o mês ou dia. Não é a formamais correta.
//    Console.WriteLine("Você já se alistou no exercíto e tem {0} dias que você se alistou!", diferenca);
//}
//else
//{ 
//    TimeSpan diferenca = aniversario18Anos - dataAtual; // calcular quantos dias já faltam para completar 18 anos para poder se alistar
//    //int diferenca = aniversario18Anos.Year - dataAtual.Year; calcula o ano sem considerar o mês ou dia. Não é a formamais correta.
//    Console.WriteLine("Você ainda não se alistou no exercíto e faltam {0} para você se alistar.", diferenca);
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 23) Numa promoção exclusiva para o Dia da Mulher, uma loja quer dar descontos para todos, mas especialmente para mulheres. Faça um programa que leia nome,
sexo e o valor das compras do cliente e calcule o preço com desconto. Sabendo que:
- Homens ganham 5% de desconto
- Mulheres ganham 13% de desconto */

//Console.WriteLine("Digite o nome, sexo e o valor da compra do cliente: ");
//string[] info = Console.ReadLine().Split(' ');
//string nome = info[0];
//string sexo = info[1];
//double valorCompra = double.Parse(info[2], CultureInfo.InvariantCulture);

//if (sexo.Equals("masculino", StringComparison.OrdinalIgnoreCase))
//{
//    double percentualDesconto = 0.05
//;    double desconto = valorCompra * percentualDesconto; // 5% => 5 / 100
//    double valorDesconto = valorCompra - desconto;
//    Console.WriteLine("O valor total da compra com desenconto de 5% para os homens é de R$ {0}, sendo o desconto igual a {1}", valorDesconto.ToString("F2", CultureInfo.InvariantCulture), desconto.ToString("F2", CultureInfo.InvariantCulture));
//}
//else if (sexo.Equals("feminino", StringComparison.OrdinalIgnoreCase))
//{
//    double percentualDesconto = 0.13; 
//    double desconto = valorCompra * percentualDesconto; // 5% => 5 / 100
//    double valorDesconto = valorCompra - desconto;
//    Console.WriteLine("O valor total da compra com desenconto de 13% para as mulheres é de R$ {0}, sendo o desconto igual a {1}", valorDesconto.ToString("F2", CultureInfo.InvariantCulture), desconto.ToString("F2", CultureInfo.InvariantCulture));
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 24) Faça um algoritmo que pergunte a distância que um passageiro deseja percorrer em Km. Calcule o preço da passagem, cobrando R$0.50 por Km para
viagens até 200Km e R$0.45 para viagens mais longas.*/

//Console.WriteLine("Qual a distância você pretende percorrer em km? ");
//double distancia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

//if (distancia <= 200)
//{
//    double valorCobrado = 0.50;
//    double valorPassagem = distancia * valorCobrado;

//    Console.WriteLine("O valor da passagem para percorrer a distância de {0}km é de R$ {1}.", distancia, valorPassagem.ToString("F2", CultureInfo.InvariantCulture));
//} 
//else
//{
//    double valorCobrado = 0.45;
//    double valorPassagem = distancia * valorCobrado;

//    Console.WriteLine("O valor da passagem para percorrer a distância de {0}km é de R$ {1}.", distancia, valorPassagem.ToString("F2", CultureInfo.InvariantCulture));
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 25) [DESAFIO] Crie um programa que leia o tamanho de três segmentos de reta. Analise seus comprimentos e diga se é possível formar um triângulo com essas
retas. Matematicamente, para três segmentos formarem um triângulo, o comprimento de cada lado deve ser menor que a soma dos outros dois. */

//Console.WriteLine("Digite 3 tamanhos de segmento de reta: ");
//string[] dados = Console.ReadLine().Split(' ');
//double l1 = double.Parse(dados[0]);
//double l2 = double.Parse(dados[1]);
//double l3 = double.Parse(dados[2]);

//if ((l1 < l2 + l3) && (l2 < l1 + l3) && (l3 < l1 + l2))
//{
//    Console.WriteLine("Com as medidas informadas, é possível formar um triângulo.");
//}
//else
//{
//    Console.WriteLine("Com as medidas informadas, não é possível formar um triângulo.");
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 26) Escreva um algoritmo que leia dois números inteiros e compare-os, mostrando na tela uma das mensagens abaixo:
- O primeiro valor é o maior
- O segundo valor é o maior
- Não existe valor maior, os dois são iguais */

//Console.WriteLine("Escreva dois números: ");
//string[] numeros = Console.ReadLine().Split(' ');
//double numero1 = double.Parse(numeros[0]);
//double numero2 = double.Parse(numeros[1]);

//if (numero1 > numero2)
//{
//    Console.WriteLine("O primeiro número é o maior");
//}
//else if (numero1 < numero2)
//{
//    Console.WriteLine("O segundo número é o maior");
//}
//else
//{
//    Console.WriteLine("Não existe valor maior, os dois são iguais");
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 27) Crie um programa que leia duas notas de um aluno e calcule a sua média, mostrando uma mensagem no final, de acordo com a média atingida:
- Média até 4.9: REPROVADO
- Média entre 5.0 e 6.9: RECUPERAÇÃO
- Média 7.0 ou superior: APROVADO */

//Console.WriteLine("Digite as duas notas do aluno: ");
//string[] notas = Console.ReadLine().Split(' ');
//double nota1 = double.Parse(notas[0], CultureInfo.InvariantCulture);
//double nota2 = double.Parse(notas[1], CultureInfo.InvariantCulture);

//double media = (nota1 + nota2) / notas.Length;

//if (media <= 4.9)
//{
//    Console.WriteLine("A sua média foi de {0} e você está REPROVADO!", media.ToString("F2", CultureInfo.InvariantCulture));
//}
//else if ((media > 4.9) && (media <= 6.9))
//{
//    Console.WriteLine("A sua média foi de {0} e você está de RECUPERAÇÃO!", media.ToString("F2", CultureInfo.InvariantCulture));
//}
//else
//{
//    Console.WriteLine("A sua média foi de {0} e você está APROVADO! PARABÉNS!", media.ToString("F2", CultureInfo.InvariantCulture));
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */
/* 28) Faça um programa que leia a largura e o comprimento de um terreno retangular, calculando e mostrando a sua área em m². O programa também
devemostrar a classificação desse terreno, de acordo com a lista abaixo:
- Abaixo de 100m² = TERRENO POPULAR
- Entre 100m² e 500m² = TERRENO MASTER
- Acima de 500m² = TERRENO VIP */

//Console.WriteLine("Digite a largura e comprimento do retângulo: ");
//string[] tamanho = Console.ReadLine().Split(' ');
//double largura = double.Parse(tamanho[0], CultureInfo.InvariantCulture);
//double comprimento = double.Parse(tamanho[1], CultureInfo.InvariantCulture);

//double area = largura * comprimento;

//if (area <= 100)
//{
//    Console.WriteLine("A área do retângulo é de {0}m² e o terreno é classificado como Terreno Popular.", area.ToString("F2", CultureInfo.InvariantCulture));
//}
//else if ((area > 100) && (area <= 500))
//{
//    Console.WriteLine("A área do retângulo é de {0}m² e o terreno é classificado como Terreno Master.", area.ToString("F2", CultureInfo.InvariantCulture));
//}
//else
//{
//    Console.WriteLine("A área do retângulo é de {0}m² e o terreno é classificado como Terreno Vip.", area.ToString("F2", CultureInfo.InvariantCulture));
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 29) Desenvolva um programa que leia o nome de um funcionário, seu salário, quantos anos ele trabalha na empresa e mostre seu novo salário, reajustado de
acordo com a tabela a seguir:
- Até 3 anos de empresa: aumento de 3%
- entre 3 e 10 anos: aumento de 12.5%
- 10 anos ou mais: aumento de 20% */

//Console.WriteLine("Digite o nome do funcionário, seu salário e quantos anos ele está na empresa: ");
//string[] dados = Console.ReadLine().Split(' ');
//string nome = dados[0];
//double salario = double.Parse(dados[1], CultureInfo.InvariantCulture);
//int ano = int.Parse(dados[2]);

//if (ano <= 3)
//{
//    double percentReajuste = 0.03;
//    double aumento = salario * percentReajuste;
//    salario = salario + aumento;

//    Console.WriteLine("O funcionario {0} teve um reajuste de R${1} e seu novo salário é de R${2}.", nome, aumento.ToString("F2", CultureInfo.InvariantCulture), salario.ToString("F2", CultureInfo.InvariantCulture));
//}
//else if ((ano > 3) && (ano <= 9))
//{
//    double percentReajuste = 0.125;
//    double aumento = salario * percentReajuste;
//    salario = salario + aumento;

//    Console.WriteLine("O funcionario {0} teve um reajuste de R${1} e seu novo salário é de R${2}.", nome, aumento.ToString("F2", CultureInfo.InvariantCulture), salario.ToString("F2", CultureInfo.InvariantCulture));
//}
//else
//{
//    double percentReajuste = 0.2;
//    double aumento = salario * percentReajuste;
//    salario = salario + aumento;

//    Console.WriteLine("O funcionario {0} teve um reajuste de R${1} e seu novo salário é de R${2}.", nome, aumento.ToString("F2", CultureInfo.InvariantCulture), salario.ToString("F2", CultureInfo.InvariantCulture));
//}

/* ------------------------------------------------------------------------------------------------------------------------------------------------------------------------- */

/* 30) [DESAFIO] Refaça o algoritmo 25, acrescentando o recurso de mostrar que tipo de triângulo será formado:
- EQUILÁTERO: todos os lados iguais
- ISÓSCELES: dois lados iguais
- ESCALENO: todos os lados diferentes */

//Console.WriteLine("Digite 3 tamanhos de segmento de reta: ");
//string[] dados = Console.ReadLine().Split(' ');
//double l1 = double.Parse(dados[0]);
//double l2 = double.Parse(dados[1]);
//double l3 = double.Parse(dados[2]);

//if ((l1 < l2 + l3) && (l2 < l1 + l3) && (l3 < l1 + l2))
//{
//    Console.WriteLine("Com as medidas informadas, é possível formar um triângulo ");

//    if ((l1 == l2) && (l2 == l3))
//    {
//        Console.WriteLine("e o triângulo formado será um triângulo EQUILÁTERO!");
//    }
//    else if ((l1 == l2) || (l1 == l3) || (l2 == l3) )
//    {
//        Console.WriteLine("e o triângulo formado será um triângulo ISÓSCELES!");
//    }
//    else
//    {
//        Console.WriteLine("e o triângulo formado será um triângulo ESCALENO!");
//    }
//}
//else
//{
//    Console.WriteLine("Com as medidas informadas, não é possível formar um triângulo.");
//}