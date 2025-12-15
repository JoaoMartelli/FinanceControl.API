# FinanceControl.API

API RESTful para controle financeiro pessoal desenvolvida em .NET 9.

## Descrição

Sistema de gerenciamento de finanças que permite o controle de receitas e despesas, com categorização de transações e acompanhamento por pessoa.

## Tecnologias

- .NET 9
- C# 13.0
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI

## Funcionalidades

- **Pessoas**: CRUD completo para gerenciamento de pessoas
- **Categorias**: Gerenciamento de categorias com finalidades (Receita/Despesa/Ambas)
- **Transações**: Registro e controle de receitas e despesas
- **Relatórios**: Totais por pessoa, categoria e totais gerais

## Estrutura do Projeto

- **FinanceControl.API**: Camada de apresentação (Controllers)
- **FinanceControl.Core**: Camada de negócio (Services, Repositories, Domain)

## Pré-requisitos

- .NET 9 SDK
- SQL Server

## Configuração

1. Clone o repositório
2. Configure a connection string no arquivo `appsettings.json`
3. Execute as migrations do Entity Framework:

A URL da API é configurada no arquivo `Properties/launchSettings.json`. Por padrão, a documentação Swagger estará disponível em `/swagger`.

## Endpoints Principais

- `GET/POST/PUT/DELETE /api/pessoas` - Gerenciamento de pessoas
- `GET/POST/PUT/DELETE /api/categorias` - Gerenciamento de categorias
- `GET/POST/PUT/DELETE /api/transacoes` - Gerenciamento de transações
- `GET /api/transacoes/totais/pessoa/{id}` - Total por pessoa
- `GET /api/transacoes/totais/categoria/{id}` - Total por categoria
- `GET /api/transacoes/totais/geral` - Total geral

## Validações

- Transações do tipo Despesa apenas em categorias de Despesa ou Ambas
- Transações do tipo Receita apenas em categorias de Receita ou Ambas
- Validação de campos obrigatórios e limites de caracteres
- Validação de valores positivos para transações

## Execução