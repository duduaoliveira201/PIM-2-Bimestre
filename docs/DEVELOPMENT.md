# Guia de Desenvolvimento - PIM 2025

## Padrões de Código

### Nomenclatura
- **Classes:** PascalCase (ex: `ProdutoService`)
- **Métodos:** PascalCase (ex: `CalcularPreco`)
- **Variáveis:** camelCase (ex: `nomeCompleto`)
- **Constantes:** UPPER_SNAKE_CASE (ex: `MAX_TENTATIVAS`)

### Organização de Arquivos
```
src/
├── PIM.Application/           # Camada de aplicação
│   ├── Services/             # Serviços de aplicação
│   ├── DTOs/                 # Data Transfer Objects
│   └── Interfaces/           # Interfaces da aplicação
├── PIM.Domain/               # Camada de domínio
│   ├── Entities/             # Entidades do domínio
│   ├── ValueObjects/         # Objetos de valor
│   └── Repositories/         # Interfaces de repositórios
└── PIM.Infrastructure/       # Camada de infraestrutura
    ├── Data/                 # Acesso a dados
    ├── Repositories/         # Implementações de repositórios
    └── Services/             # Serviços de infraestrutura
```

## Boas Práticas

### Controle de Versão
- Commits frequentes e pequenos
- Mensagens de commit descritivas
- Use o padrão: `tipo: descrição`
  - `feat:` nova funcionalidade
  - `fix:` correção de bug
  - `docs:` documentação
  - `style:` formatação
  - `refactor:` refatoração
  - `test:` testes

### Código Limpo
- Métodos pequenos e com responsabilidade única
- Nomes descritivos para variáveis e métodos
- Comentários apenas quando necessário
- Evite código duplicado
- Use SOLID principles

### Testes
- Teste unitário para cada método público
- Nomeação de testes: `Metodo_Cenario_ResultadoEsperado`
- Arrange, Act, Assert pattern
- Cobertura mínima de 80%

## Configuração do Ambiente

### Visual Studio
```json
{
  "editor.formatOnSave": true,
  "editor.codeActionsOnSave": {
    "source.organizeImports": true
  }
}
```

### EditorConfig
```ini
root = true

[*]
charset = utf-8
end_of_line = crlf
insert_final_newline = true
indent_style = space
indent_size = 4

[*.{json,yml,yaml}]
indent_size = 2
```

## Processo de Desenvolvimento

### Workflow Git
1. `git checkout -b feature/nova-funcionalidade`
2. Desenvolver a funcionalidade
3. `git add .`
4. `git commit -m "feat: adicionar nova funcionalidade"`
5. `git push origin feature/nova-funcionalidade`
6. Criar Pull Request
7. Code Review
8. Merge para main

### Code Review Checklist
- [ ] Código segue os padrões estabelecidos
- [ ] Testes foram implementados
- [ ] Documentação foi atualizada
- [ ] Não há código duplicado
- [ ] Performance adequada

## Dependências e Pacotes

### Principais Bibliotecas
- `Microsoft.EntityFrameworkCore` - ORM
- `Newtonsoft.Json` - Serialização JSON
- `AutoMapper` - Mapeamento de objetos
- `FluentValidation` - Validação de dados

### Ferramentas de Desenvolvimento
- `StyleCop.Analyzers` - Análise de código
- `SonarAnalyzer.CSharp` - Qualidade de código
- `Microsoft.CodeAnalysis.FxCopAnalyzers` - Análise estática

## Debugging e Logs

### Configuração de Logs
```csharp
// Exemplo de configuração
services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.AddDebug();
});
```

### Níveis de Log
- `Trace`: Informações muito detalhadas
- `Debug`: Informações de debug
- `Information`: Informações gerais
- `Warning`: Avisos
- `Error`: Erros
- `Critical`: Erros críticos

---
**Importante:** Sempre revisar este guia antes de iniciar o desenvolvimento!