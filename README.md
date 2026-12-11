# Estoque de equipamentos de rede

- **Aluno:** João Vítor Fernandes Caixeta
- **Disciplina:** Desenvolvimento em C# e .NET Core
- **Curso:** Sistemas de Informação · UNIPAM
- **Domínio:** controle de estoque de equipamentos de rede.

Uma categoria possui vários equipamentos. Cada equipamento pertence a uma única categoria. A quantidade representa o saldo disponível de cada modelo. Ao registrar uma entrada ou saída, edite o saldo pela tela de equipamentos ou pelo PUT da API.

## Execução local

Instale o SDK do .NET 8 e deixe o PostgreSQL em execução. Execute os comandos na raiz do repositório, onde está `EstoqueRede.sln`.

### 1. Conferir a conexão

O arquivo `src/EstoqueRede.Web/appsettings.json` usa a configuração local abaixo.

```text
Host=localhost;Port=5432;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

Se as credenciais forem diferentes, defina a variável de ambiente `ConnectionStrings__Estoque` com a conexão local antes de executar os comandos. O usuário do PostgreSQL precisa de permissão para criar o banco ou de acesso a um banco vazio já criado com esse nome.

### 2. Restaurar as dependências e aplicar a migration

```sh
dotnet restore EstoqueRede.sln
dotnet tool restore
dotnet build EstoqueRede.sln
dotnet ef database update --project src/EstoqueRede.Infrastructure --startup-project src/EstoqueRede.Web
```

O manifesto em `.config/dotnet-tools.json` instala o comando local do Entity Framework Core. A migration inicial cria as tabelas `Categorias` e `Equipamentos`, a chave estrangeira e o índice de categoria.

### 3. Iniciar a aplicação

```sh
dotnet run --project src/EstoqueRede.Web --no-launch-profile -- --urls http://localhost:5080
```

Abra [Equipamentos](http://localhost:5080) no navegador. Em [Categorias](http://localhost:5080/Categorias), cadastre **Roteadores** com a descrição **Roteadores de acesso** e estoque mínimo **3**. Confira o ID da categoria na listagem. Depois, cadastre um equipamento pela tela ou pela API.

## API REST

O arquivo [EstoqueRede.http](EstoqueRede.http) reúne as cinco requisições. Para usar o Postman, envie os corpos abaixo com `Content-Type: application/json`. Substitua `categoriaId` pelo ID exibido na tela de categorias e o número da URL pelo ID do equipamento retornado no POST.

| Método | Caminho | Resultado esperado |
| --- | --- | --- |
| GET | `/api/equipamentos` | 200 com a lista e o nome da categoria |
| GET | `/api/equipamentos/1` | 200 com os dados do equipamento |
| POST | `/api/equipamentos` | 201 com o registro e o cabeçalho Location |
| PUT | `/api/equipamentos/1` | 204 após atualizar |
| DELETE | `/api/equipamentos/1` | 204 após excluir |

### POST http://localhost:5080/api/equipamentos

```json
{
  "nome": "Archer C6",
  "fabricante": "TP-Link",
  "quantidade": 8,
  "categoriaId": 1
}
```

### PUT http://localhost:5080/api/equipamentos/1

```json
{
  "nome": "Archer C6",
  "fabricante": "TP-Link",
  "quantidade": 2,
  "categoriaId": 1
}
```

Após o PUT, a quantidade passa de 8 para 2. Com mínimo de 3, a listagem exibe **Abaixo do mínimo**. O saldo pode chegar a zero.

## Regras de negócio e conferência

- Tente excluir a categoria com um equipamento vinculado. A aplicação bloqueia a exclusão e orienta a remover ou transferir os equipamentos.
- Envie uma quantidade negativa ou um ID de categoria inexistente. A API retorna **400**. O serviço também rejeita estoque mínimo negativo no cadastro de categorias.
- Exclua o equipamento e consulte o mesmo ID. A API retorna **404**. A categoria pode ser excluída após a remoção do último vínculo.

## Organização da solução

| Projeto | Responsabilidade |
| --- | --- |
| EstoqueRede.Domain | Entidades Categoria e Equipamento, contratos de repositório e exceções |
| EstoqueRede.Infrastructure | Contexto EF Core, mapeamento 1:N, PostgreSQL, migrations e repositórios |
| EstoqueRede.Application | Serviços e validações comuns à interface e à API |
| EstoqueRede.Web | Controllers MVC e REST, formulários, DTO de resposta e views Razor |
