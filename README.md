# 📌 Sistema de Gerenciamento de Tarefas - API

Esta é uma API desenvolvida em **.NET 9.0** com foco na criação, leitura, atualização e exclusão de tarefas, com autenticação via **JWT**. O projeto segue boas práticas como separação em camadas (Controller, Service, Repository), utiliza **Dapper** para acesso ao banco de dados **PostgreSQL**, **FluentValidation** para validações e **AutoMapper** para mapeamento entre entidades e DTOs.

---

## 🛠️ Tecnologias e Bibliotecas Utilizadas

| Ferramenta             | Descrição                                                                 |
|------------------------|---------------------------------------------------------------------------|
| ![Dotnet](https://img.shields.io/badge/.NET-9.0-purple?logo=dotnet&logoColor=white)         | Framework utilizado para desenvolvimento da API               |
| ![Dapper](https://img.shields.io/badge/Dapper-ORM-blue?logo=.net&logoColor=white)           | Micro ORM para acesso rápido ao banco de dados                |
| ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Banco%20de%20Dados-336791?logo=postgresql&logoColor=white) | Banco de dados relacional utilizado                          |
| ![FluentValidation](https://img.shields.io/badge/FluentValidation-Validações-lightblue)     | Biblioteca para validações fluentes e elegantes               |
| ![AutoMapper](https://img.shields.io/badge/AutoMapper-Mapeamento-red?logo=automapper)       | Realiza mapeamento entre objetos e DTOs                       |
| ![JWT](https://img.shields.io/badge/JWT-Autenticação-orange?logo=jwt&logoColor=white)       | Autenticação baseada em token JWT                             |
| ![Bearer Token](https://img.shields.io/badge/Bearer%20Token-Segurança-black)                | Segurança nas requisições HTTP com tokens Bearer              |
| ![XUnit](https://img.shields.io/badge/xUnit-Testes-9b4f96?logo=xunit&logoColor=white)       | Framework de testes unitários                                 |
| 🧰 Helpers              | Classes auxiliares utilizadas para modularização de lógica           |

---

## 🔐 Autenticação

A API utiliza autenticação baseada em **JWT (Bearer Token)**. Para acessar rotas protegidas, é necessário enviar o token no cabeçalho da requisição:
Authorization: Bearer {seu_token}

---

## 📁 Estrutura do Projeto

```plaintext
📦 src/
 ┣ 📂 Controllers/       # Endpoints HTTP
 ┣ 📂 Services/          # Regras de negócio
 ┣ 📂 Repositories/      # Acesso ao banco (Dapper)
 ┣ 📂 DTOs/              # Objetos de transferência de dados
 ┣ 📂 Validators/        # Validações com FluentValidation
 ┣ 📂 Helpers/           # Utilitários e extensões
 ┣ 📂 Config/            # Configurações de JWT, AutoMapper, etc.
 ┣ 📂 Tests/             # Testes unitários com xUnit
```

---

## 🧪 Testes

* Framework: xUnit
* Cobertura de testes unitários para os principais serviços e validações.

Para rodar os testes: `dotnet test`

---

## 📫 Contato

Desenvolvido por **Julya Werneck**  
Entre em contato pelo [LinkedIn](https://www.linkedin.com/in/julya-werneck-b166892bb/).
