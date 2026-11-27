# SilversTasks

Sistema de acompanhamento de sessões de estudo desenvolvido em C# e .NET como parte da minha jornada de aprendizado em desenvolvimento backend.

## Status do projeto

Em desenvolvimento.

Atualmente o projeto possui uma aplicação console para organizar áreas, tarefas e sessões de estudo em memória. Os dados são perdidos ao encerrar a aplicação.

## Sobre o projeto

Este projeto faz parte da minha jornada de estudos para me tornar desenvolvedor backend utilizando C# e .NET.

O objetivo é evoluir gradualmente a aplicação, aplicando conceitos de Programação Orientada a Objetos, organização de código, persistência de dados, APIs e boas práticas utilizadas no mercado.

## Funcionalidades atuais

- Cadastro e listagem de áreas de estudo
- Cadastro e listagem de tarefas por área, com prazo opcional e alteração de status (a fazer, em andamento ou concluída)
- Cadastro e listagem de sessões por área e consulta do tempo total estudado
- Validação de campos obrigatórios, duração positiva e vínculo com uma área existente
- Geração automática de identificadores
- Organização inicial em camadas: Models, Services e UI

## Tecnologias utilizadas

- C#
- .NET
- Console Application

## Como executar

Instale o SDK do .NET 10 e, na pasta do projeto, execute:

```bash
dotnet run
```

Cadastre uma área antes de adicionar tarefas ou sessões. Use o identificador exibido na listagem para selecionar a área. O cadastro de sessões usa a data e hora atuais.

## Estrutura do projeto

```text
SilversTasks/
├── Models/
│   ├── StudyArea.cs
│   ├── StudySession.cs
│   └── StudyTask.cs
├── Services/
│   └── StudySessionService.cs
├── UI/
│   └── Menu.cs
├── Program.cs
├── SilversTasks.csproj
└── README.md
```
