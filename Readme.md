# Validador Cartão Crédito

## Introdução

O projeto "Validador Cartão Crédito" é uma aplicação desenvolvida para validar números de cartões de crédito, faz parte de um desafio da trilha de inteligência artificial da DIO. Ele implementa a lógica necessária para verificar se um número de cartão é válido, utilizando o algoritmo de Luhn, e determina a bandeira do cartão com base em seu número.

## Classe CartaoCredito

A classe `CartaoCredito` representa um cartão de crédito e contém métodos para manipulação e validação dos dados do cartão. Ela é responsável por armazenar informações relevantes sobre o cartão e fornecer funcionalidades que permitem verificar a validade do número do cartão.

## Método CartaoCredito.Validar

O método `Validar` da classe `CartaoCredito` é responsável por validar o número do cartão de crédito. Ele verifica se o número pertence a uma das bandeiras suportadas e se o número é válido de acordo com o algoritmo de Luhn. Se o cartão for válido, o método retorna verdadeiro; caso contrário, retorna falso.

## Bandeiras de Cartões Suportadas

| Bandeira         | Prefixo(s)      | Total de Dígitos |
| ---------------- | --------------- | ---------------- |
| MasterCard       | 51-55           | 16               |
| Visa             | 4               | 13 ou 16 ou 19   |
| American Express | 34, 37          | 15               |
| Diners Club      | 300-305, 36, 38 | 14               |
| Discover         | 6011, 644-649   | 16 ou 19         |
| EnRoute          | 2014, 2149      | 15               |
| JCB              | 3528-3589       | 16 ou 19         |
| Voyager          | 8699            | 15               |
| Hipercard        | 6062            | 16 ou 19         |
| Aura             | 5024            | 16               |

Este projeto é uma solução prática para quem precisa validar cartões de crédito de forma rápida e eficiente, garantindo a segurança nas transações financeiras.

## Executar o Projeto

Para executar o projeto, siga os passos abaixo:

1. Certifique-se de ter o .NET SDK instalado em sua máquina.
2. Clone este repositório para o seu ambiente local.
3. Navegue até o diretório do projeto.
4. Execute o comando `dotnet run` para iniciar a aplicação.
5. No arquivo `Program.cs`, tem uma lita de números de cartões de crédito para teste. Você pode adicionar ou modificar esses números conforme necessário.
6. A aplicação irá validar cada número de cartão e exibir o resultado no console.
