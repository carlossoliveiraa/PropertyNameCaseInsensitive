============================================================
PropertyNameCaseInsensitive – Exemplo Simples em .NET
============================================================

Este projeto demonstra de forma simples e prática o uso da
opção:

PropertyNameCaseInsensitive = true

do System.Text.Json.

O objetivo é mostrar claramente a diferença entre usar
ou não essa configuração ao desserializar JSON.

------------------------------------------------------------
PROBLEMA
------------------------------------------------------------

Em C#, as propriedades normalmente usam PascalCase:

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

Já em JSON, o padrão mais comum é camelCase:

{
  "name": "Carlos",
  "age": 38
}

Por padrão, o System.Text.Json é sensível a maiúsculas
e minúsculas.

Isso significa:

"name" != Name
"age"  != Age

------------------------------------------------------------
COMPORTAMENTO PADRÃO (SEM PropertyNameCaseInsensitive)
------------------------------------------------------------

Código:

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = false // padrão
};

Resultado:

Name: null
Age : 0

Ou seja, o JSON foi lido, mas nenhuma propriedade
foi mapeada corretamente.

------------------------------------------------------------
USANDO PropertyNameCaseInsensitive = true
------------------------------------------------------------

Código:

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

Resultado:

Name: Carlos
Age : 38

Agora o serializer ignora diferenças de maiúsculas
e minúsculas e o mapeamento funciona corretamente.

------------------------------------------------------------
O QUE FUNCIONA E O QUE NÃO FUNCIONA
------------------------------------------------------------

JSON        -> Classe C#   Resultado
-----------------------------------
name        -> Name        OK
NAME        -> Name        OK
aGe         -> Age         OK
fullName   -> Name        NAO
nome        -> Name        NAO

IMPORTANTE:
Esse recurso resolve apenas DIFERENÇA DE CASE.
Ele NÃO resolve nomes diferentes.

------------------------------------------------------------
QUANDO USAR
------------------------------------------------------------

- APIs internas
- Integrações com terceiros
- JSON fora do seu controle
- Prototipação rápida

------------------------------------------------------------
QUANDO EVITAR
------------------------------------------------------------

- APIs públicas de grande escala
- Cenários críticos de performance
- Quando você quer contrato JSON explícito

Nesses casos, prefira usar JsonPropertyName.

------------------------------------------------------------
ESTRUTURA DO PROJETO
------------------------------------------------------------

/
|-- Program.cs   (exemplo completo em um único arquivo)
|-- README.txt   (este arquivo)

------------------------------------------------------------
CONCLUSÃO
------------------------------------------------------------

PropertyNameCaseInsensitive é um recurso simples,
mas muito útil para evitar erros silenciosos ao
desserializar JSON.

Use com consciência:
Facilita integrações, mas não substitui
contratos JSON bem definidos.

------------------------------------------------------------
REFERÊNCIA OFICIAL
------------------------------------------------------------

https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions.propertynamecaseinsensitive
