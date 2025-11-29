# 🛒 E-commerce Microservices Architecture

Um projeto prático demonstrando uma arquitetura de microsserviços robusta utilizando .NET 8, comunicação assíncrona e API Gateway.

## 🚀 Sobre o Projeto
Este sistema simula um fluxo de e-commerce composto por serviços independentes para gestão de estoque e vendas. O objetivo foi implementar padrões de mercado como **API Gateway**, **Autenticação JWT** e **Mensageria** para garantir desacoplamento e escalabilidade.

## 🏗️ Arquitetura
O sistema é composto pelos seguintes componentes:

* **AuthService:** Responsável pela autenticação e emissão de tokens JWT.
* **StockService:** Gerencia o catálogo de produtos e atualização de estoque via Background Service.
* **SalesService:** Gerencia pedidos, valida estoque sincronamente (HTTP) e notifica vendas assincronamente (RabbitMQ).
* **API Gateway (Ocelot):** Ponto único de entrada que roteia as requisições e protege rotas sensíveis.
* **RabbitMQ:** Message Broker para comunicação assíncrona entre Vendas e Estoque.
* **SQL Server:** Banco de dados relacional (uma instância por serviço, isolamento de dados).

## 🛠️ Tecnologias Utilizadas
* **C# .NET 8** (Web API)
* **Entity Framework Core** (Code-First)
* **SQL Server** (via Docker)
* **RabbitMQ** (via Docker)
* **Ocelot** (API Gateway)
* **JWT Bearer** (Segurança)
* **Docker & Docker Compose**

## ⚙️ Como Rodar

### Pré-requisitos
* .NET 8 SDK
* Docker Desktop instalado e rodando

### Passo a Passo
1.  **Clone o repositório:**
    ```bash
    git clone [https://github.com/SEU-USUARIO/SEU-REPO.git](https://github.com/SEU-USUARIO/SEU-REPO.git)
    cd DesafioMicroservicos
    ```

2.  **Suba a infraestrutura (SQL Server e RabbitMQ):**
    ```bash
    docker-compose up -d
    ```

3.  **Execute os Microsserviços:**
    Abra 4 terminais diferentes e rode os comandos:
    * Terminal 1 (Auth): `cd AuthService && dotnet run`
    * Terminal 2 (Stock): `cd StockService && dotnet run`
    * Terminal 3 (Sales): `cd SalesService && dotnet run`
    * Terminal 4 (Gateway): `cd ApiGateway && dotnet run`

## 🔗 Endpoints (Via Gateway)
Acesse a API através da porta **5000** (Gateway).

* **Login (Público):** `POST /api/Auth/login`
* **Consultar Produtos (Público):** `GET /gateway/produtos`
* **Realizar Pedido (Protegido):** `POST /gateway/comprar`
    * *Requer Header:* `Authorization: Bearer <SEU_TOKEN>`

---
Desenvolvido para fins de estudo sobre Arquitetura de Software Distribuída.
