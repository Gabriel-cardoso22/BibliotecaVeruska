
# README — Configuração passo a passo do projeto **Biblioteca**

Este README descreve, passo a passo, como configurar e executar o projeto **Biblioteca** usando Entity Framework Core com **MySQL (Pomelo)** — ajustado para .NET 10.

---

## Pré-requisitos

1. .NET SDK compatível com `net10.0` instalado.
2. MySQL Server (ex.: XAMPP) em execução.
3. VS Code ou outro editor.
4. Terminal para rodar comandos `dotnet`.

---

## Pacotes utilizados (versões usadas no seu ambiente)

```
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Relational --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0
```

---

## Passos completos

### 1) Criar o projeto

```
dotnet new classlib -n Biblioteca
cd Biblioteca
```

### 2) Remover pacotes antigos (caso existam)

```
dotnet remove package Microsoft.EntityFrameworkCore.SqlServer
dotnet remove package Microsoft.EntityFrameworkCore
dotnet remove package Microsoft.EntityFrameworkCore.Design
dotnet remove package Microsoft.EntityFrameworkCore.Relational
dotnet remove package Pomelo.EntityFrameworkCore.MySql
```

### 3) Instalar pacotes corretos

```
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Relational --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0
```

### 4) Instalar ferramentas EF

```
dotnet tool install --global dotnet-ef
```

### 5) Criar classes de entidades

- Aluno.cs
- Livro.cs
- Emprestimo.cs

### 6) Criar BibliotecaContext

DbContext contendo DbSets e configurações.

### 7) Criar BibliotecaContextFactory

Necessário para executar migrations em projetos Class Library.

```
optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
```

### 8) Criar Program.cs (se API ou Console)

Registrar o DbContext no DI.

### 9) Criar appsettings.json (no projeto host)

```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=biblioteca;User=root;Password=;"
  }
}
```

### 10) Apagar migrations antigas (se existirem)

```
rmdir /s /q Migrations   (Windows)
```

### 11) Criar migration

```
dotnet ef migrations add Inicial
dotnet ef database update
```

---

## Problemas comuns

- **Erro \"Unable to create DbContext\"** → faltando BibliotecaContextFactory.
- **Erro de versão (Method not found)** → conflito de versões EF Core vs Pomelo.
- **Erros SqlServerModelBuilderExtensions** → migrations antigas feitas com SQL Server.
- **Avisos CS8618** → propriedades não anuláveis (não impede funcionamento).

---

## Observação final

Apesar de EF Core 10 existir, o Pomelo 10 não estava compatível no seu ambiente, então optamos por **Pomelo 9.0.0**, que funciona corretamente com MySQL do XAMPP.

