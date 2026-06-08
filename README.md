# SLC Agrícola - Desafio Técnico: Meteorologia

Este projeto é a solução para o desafio técnico de processamento de dados meteorológicos, desenvolvido com **.NET 8 (C#)**, arquitetura baseada em **DDD (Domain-Driven Design)** e **Clean Architecture**.

O sistema é focado em alta performance para ingestão massiva e leitura de dados geoespaciais, utilizando **PostgreSQL + PostGIS** e mensageria.

### Tecnologias e Bibliotecas em Destaque

* **MediatR:** Implementação estrita do padrão CQRS para separação de leituras e escritas.
* **NetTopologySuite:** Mapeamento geoespacial de alta performance integrado ao Entity Framework Core, evitando *casts* pesados de `geography` no banco de dados.
* **FluentValidation:** Validação de regras de negócio acoplada ao pipeline do MediatR (Fail-Fast), mantendo a Controller limpa.
* **xUnit, Moq e FluentAssertions:** Cobertura de testes unitários para as regras de domínio e fluxos de validação.

---

## Decisões Arquiteturais e Respostas do Desafio

As seções abaixo detalham as estratégias adotadas para resolver os desafios de arquitetura propostos (Questões 2, 4 e 5). A modelagem de domínio (Questão 3) e o endpoint de leitura (Questão 1) encontram-se implementados no código-fonte.

### 2. Estratégia de Busca e Persistência de Dados (CQRS e Mensageria)

A arquitetura baseia-se no padrão **CQRS** (Command Query Responsibility Segregation) utilizando o MediatR para separar as operações de leitura e escrita, garantindo escalabilidade independente.

* **Ingestão e Persistência (Escrita):** Para suportar o alto volume de dados externos, a API não acessa o banco de dados diretamente na requisição. O endpoint recebe o payload, faz validações estruturais rápidas (Fail-Fast) e publica um evento em uma fila do **RabbitMQ**, retornando `202 Accepted` imediatamente. Um **Worker Service** (Background Task) consome essa fila em lotes e realiza um *Bulk Insert* no banco de dados, protegendo o sistema contra gargalos de concorrência.
* **Busca (Leitura):** Para os endpoints de consulta (ex: `GET /registros-meteorologicos`), a requisição aciona uma Query no MediatR que bypassa o pipeline de domínio complexo e consulta o PostgreSQL da forma mais performática possível (utilizando `AsNoTracking` e `IAsyncEnumerable` para streaming *real-time*), retornando DTOs diretos ao frontend sem onerar a memória do servidor.

### 4. Performance, Escalabilidade e Retenção de Dados

Considerando o processamento de cerca de 25.000 registros interpolados por hora/fazenda, as estratégias adotadas são:

* **Performance Geoespacial:** O uso do PostGIS exige a criação de índices espaciais (`GiST`) para a coluna de coordenadas (tipo `geography`), além de índices compostos `B-Tree` (FazendaId, MapaFazendaLavouraId e DataHora) para otimizar os filtros da API.
* **Escalabilidade (Concorrência):** O uso de mensageria (RabbitMQ) evita *locks* no banco. A conteinerização com Docker e orquestração com Kubernetes permite escalar horizontalmente as réplicas do Worker Service conforme o tamanho da fila.
* **Retenção de Dados:** Para evitar a degradação de performance a longo prazo, adota-se o **Table Partitioning** no PostgreSQL (partições lógicas por tempo, ex: mensal). O expurgo de dados históricos ocorre através de um comando `DROP TABLE` na partição antiga, eliminando o alto consumo de logs de transação que um `DELETE` massivo causaria.

### 5. Autenticação e Autorização (OAuth 2.0)

A segurança é gerenciada via **OAuth 2.0** integrado a um provedor de identidade (IdP) externo (ex: Microsoft Entra ID). A API atua como um **Resource Server**:

* **Autenticação:** O cliente autentica-se no IdP e envia o token **JWT** via cabeçalho `Authorization: Bearer`. O middleware do .NET valida a assinatura do token (via chaves públicas do IdP), o emissor (`Issuer`) e a expiração.
* **Autorização:** O controle de acesso é granular, baseado em **Claims e Scopes** contidos no JWT (ex: `weather.read` para busca, `equipment.write` para alteração de nome de estações), seguindo o princípio do menor privilégio.

---

## Como Executar o Projeto

**Pré-requisitos:** `.NET 8 SDK` e `Docker` (Docker Desktop) instalados.

### Passo 1: Subir a Infraestrutura (Banco e Mensageria)

Na raiz do projeto (onde está o arquivo `docker-compose.yml`), execute:

```bash
docker-compose up -d
```

### Restaurando o Banco de Dados

Com os contêineres em execução, abra um terminal.

> Recomenda-se utilizar o **PowerShell** para evitar problemas de conversão de caminhos no Windows.

---

### 1. Copiar o arquivo de dump para o contêiner PostgreSQL

```bash
docker cp Database/HubMeteorologicoExercicio.dump slc_postgres:/tmp/HubMeteorologicoExercicio.dump
```

---

### 2. Criar o banco de dados vazio

```bash
docker exec -it slc_postgres createdb -U usuario HubMeteorologico
```

---

### 3. Restaurar os dados

> ⚠️ **Atenção:**  
> O arquivo de dump contém milhões de registros.  
> O processo pode levar entre **2 e 5 minutos**, dependendo do hardware da máquina.

```bash
docker exec -it slc_postgres pg_restore -U usuario -d HubMeteorologico -O /tmp/HubMeteorologicoExercicio.dump
```

---

### Passo 3: Executar a API

Rode o projeto principal através do CLI do .NET:

```bash
dotnet run --project SlcAgricola.Meteorologia.Api/SlcAgricola.Meteorologia.Api.csproj
```

### Passo 4: Executar os Testes Unitários

Para validar as regras de domínio e a pipeline de validação:

```bash
dotnet test
```

### Passo 5: Testar no Swagger

Acesse no seu navegador a URL gerada pelo terminal (exemplo: <http://localhost:5200/swagger>) e utilize o endpoint GET /api/RegistrosMeteorologicos com os parâmetros reais do banco:

FazendaId: 1

LavouraId: 2346

DataHora: 2026-03-01T12:00:00Z
