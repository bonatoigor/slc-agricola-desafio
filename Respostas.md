# SLC Agrícola - Respostas do Desafio Técnico

---

## Questão 2: Estratégia de Busca e Persistência de Dados (CQRS e Mensageria)

> [!QUESTION]
> Descreva detalhadamente a estratégia que você usaria para desenvolver um endpoint de busca e persistência de dados externos (dados das estações de terceiros ao banco de dados):
> **Exemplo:** `GET http://localhost:5000/registros-meteorológicos?Equipamento=X&DataHora=Y`

### Resposta

A arquitetura proposta baseia-se no padrão **CQRS** (Command Query Responsibility Segregation), utilizando a biblioteca **MediatR** para separar fisicamente e logicamente as operações de leitura (Queries) e escrita (Commands), garantindo escalabilidade independente para cada fluxo.

#### Fluxo de Ingestão e Persistência (Escrita)

Para suportar o alto volume de dados recebidos de estações de terceiros, a API **não deve acessar o banco de dados diretamente** no momento da requisição. O endpoint atuará como um receptor ágil:

1. **Receberá o payload** e fará validações estruturais rápidas (Fail-Fast)
2. **Publicará um evento** com os dados em uma fila de mensageria (**RabbitMQ**)
3. **Retornará imediatamente** o status `202 Accepted` para o sistema externo

Um **Worker Service** (Background Task .NET) consumirá as mensagens da fila de forma assíncrona, agrupará os registros em lotes (Batch) e executará um **Bulk Insert** no banco de dados. Essa estratégia protege o banco contra gargalos e concorrência durante picos de envio.

#### Fluxo de Busca (Leitura)

Para o endpoint de consulta (Ex: `GET /registros-meteorologicos`), a requisição será mapeada para uma **Query no MediatR**. Esta Query irá:

- Ignorar o pipeline de domínio complexo
- Consultar o banco de dados (**PostgreSQL**) da forma mais performática possível
- Utilizar `AsNoTracking` no Entity Framework Core (ou Dapper)
- Retornar modelos de leitura (**DTOs**) diretamente ao frontend

---

## Questão 3: Modelagem do Domínio e Atualização de Cadastros

> [!QUESTION]
> Descreva como você modelaria a atualização de dados cadastrais dos equipamentos no domínio da aplicação. Também descreva quais entidades você usaria e o porquê.
> **Regra de Negócio:** Existem Estações Meteorológicas e Pluviômetros. Apenas Estações podem ter o nome alterado.

### Resposta

Para garantir a integridade dos dados e respeitar a regra de negócio exigida, a modelagem foi feita utilizando princípios de **DDD (Domain-Driven Design)** com um modelo de domínio rico, evitando o anti-padrão de "modelos anêmicos" (classes apenas com getters e setters públicos).

#### Entidades Utilizadas e Justificativas

| Entidade | Tipo | Responsabilidade |
|----------|------|------------------|
| **Equipamento** | Classe Abstrata | Centraliza propriedades e comportamentos comuns (ID, Latitude, Longitude, DataCadastro) |
| **EstacaoMeteorologica** | Herança de Equipamento | Contém a propriedade "Nome" com `private set` e o método `AlterarNome(string novoNome)` |
| **Pluviometro** | Herança de Equipamento | **Não possui** a propriedade "Nome" nem o método de alteração |

#### Benefícios da Abordagem

1. **Equipamento (Classe Abstrata)**
   - Centraliza propriedades comuns a todos os dispositivos
   - Não pode ser instanciada diretamente
   - Define o contrato base para todas as subclasses

2. **EstacaoMeteorologica**
   - Contém a propriedade `Nome` com `private set`, garantindo encapsulamento
   - A única forma de alterar o nome é através do método de negócio `AlterarNome(string novoNome)`
   - O método concentra a validação da regra (ex: não permitir nomes vazios)

3. **Pluviometro**
   - Propositalmente **não possui** a propriedade `Nome`
   - Não possui método de alteração de nome
   - Impossibilita estruturalmente qualquer tentativa de alterar seu nome

#### Resultado

Essa abordagem baseada em **herança e encapsulamento rigoroso** resolve o desafio logo em **tempo de compilação**: o sistema estruturalmente impossibilita a tentativa de alterar o nome de um pluviômetro, blindando a regra de negócio na camada mais interna da Clean Architecture.

---

## Questão 4: Performance, Escalabilidade e Retenção de Dados

> [!QUESTION]
> Identifique e descreva os pontos críticos relacionados à performance, escalabilidade, e retenção de dados desse sistema que possui batchs recorrentes e alta demanda de leitura/escrita.

### Resposta

Considerando o processamento em batch de **25.000 registros interpolados por hora, por fazenda**, os pontos críticos e as estratégias arquiteturais para mitigá-los são:

#### Performance de Leitura e Dados Geoespaciais

O uso da extensão **PostGIS** exige a criação de índices espaciais adequados:

- **Índices GiST** para as colunas de latitude e longitude
- **Índices B-Tree compostos** nas colunas:
  - `Id do Equipamento`
  - `Id da Fazenda/Lavoura`
  - `DataHora`

Esses índices otimizam os filtros da API e aceleram consultas geoespaciais complexas.

#### Escalabilidade de Escrita (Concorrência)

O gargalo comum em sistemas de alta ingestão é o **lock de tabelas no banco de dados**.

**Solução adotada:**

- Adoção do **RabbitMQ** com Workers garante uma vazão controlada
- A arquitetura de microsserviços e o uso do **Kubernetes** permitirá escalar horizontalmente o número de réplicas do Worker Service de acordo com o tamanho da fila
- Elimina contentions e concorrência destrutiva

#### Retenção de Dados (Data Lifecycle)

Para evitar que a tabela cresça indefinidamente, prejudicando a performance ao longo dos anos, utilizamos **Table Partitioning** (Particionamento de Tabelas) no PostgreSQL:

- A tabela principal de medições é particionada **logicamente por tempo** (ex: partições mensais)
- **Partition Pruning** acelera a leitura: o banco consulta apenas a partição relevante ao filtro de data

**Expurgo de dados históricos:**

```
DROP TABLE partição_antiga
```

- **Extremamente barato e instantâneo**
- Elimina a degradação de performance
- Reduz o alto consumo de transaction logs que um comando `DELETE` massivo causaria

---

## Questão 5: Autenticação e Autorização com OAuth 2.0

> [!QUESTION]
> Descreva como você implementaria a autenticação e autorização nas APIs utilizando o protocolo OAuth.

### Resposta

A segurança das APIs será implementada utilizando o protocolo **OAuth 2.0** em conjunto com **OpenID Connect (OIDC)**, delegando a responsabilidade da autenticação para um provedor de identidade (IdP) externo e robusto, como:

- Microsoft Entra ID (Azure AD)
- Keycloak
- IdentityServer

#### Arquitetura: A API como Resource Server

A API atuará exclusivamente como um **Resource Server** (Servidor de Recursos).

#### Autenticação

1. O cliente (Frontend ou serviço de terceiro) autentica-se previamente no **IdP**
2. Após sucesso, o **IdP emite um token JWT** (JSON Web Token) criptograficamente assinado
3. O cliente envia o token para a API através do cabeçalho HTTP:

   ```
   Authorization: Bearer <token>
   ```

4. O middleware de autenticação do **.NET Core** valida:
   - ✅ A assinatura do token (via chaves públicas do IdP - JWKS endpoint)
   - ✅ O emissor (**Issuer**)
   - ✅ O público-alvo (**Audience**)
   - ✅ A expiração do token

#### Autorização (Baseada em Claims e Scopes)

A autorização **não será feita por perfis engessados**, mas sim pela **validação de Claims e Scopes** contidos no payload do JWT.

**Exemplos de escopos:**

| Escopo | Permissão |
|--------|-----------|
| `weather.read` | Permitir busca de registros interpolados |
| `equipment.write` | Permitir alteração do nome de Estações Meteorológicas |
| `admin.full` | Acesso completo ao sistema |

#### Princípios Aplicados

- **Controle de acesso granular** baseado em escopos
- **Princípio do menor privilégio**: cada token recebe apenas os escopos necessários
- **Validação contínua**: cada requisição valida o token e seus escopos

---

## 📚 Resumo das Decisões Arquiteturais

| Questão | Padrão/Estratégia | Benefício Principal |
|---------|-------------------|---------------------|
| **Q2** | CQRS + MediatR + RabbitMQ | Escalabilidade independente de leitura/escrita |
| **Q3** | DDD + Herança + Encapsulamento | Integridade de dados garantida em tempo de compilação |
| **Q4** | PostGIS + Partitioning + Kubernetes | Performance e escalabilidade com retenção eficiente |
| **Q5** | OAuth 2.0 + OpenID Connect + JWT | Autenticação robusta e autorização granular |
