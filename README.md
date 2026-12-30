# Calculadora de impostos — POC de Arquitetura Hexagonal

Aplicação de console em .NET para demonstrar uma calculadora configurável de tributos e a separação entre domínio, casos de uso e adaptadores.

## Estrutura

- `ArquiteturaHexagonal.Domain`: regras e modelos do domínio, sem dependências externas.
- `ArquiteturaHexagonal.Application`: caso de uso e portas de entrada/saída.
- `ArquiteturaHexagonal.Adapters.InMemory`: adaptador de saída que fornece um perfil de taxas em memória.
- `ArquiteturaHexagonal.csproj`: adaptador de entrada de console e raiz de composição da aplicação.

Fluxo: **Console → porta de entrada (`ICalculateTaxes`) → caso de uso → porta de saída (`ITaxProfileProvider`) → adaptador em memória**. O caso de uso depende da abstração, não da implementação do adaptador.

## Executar

Na raiz do repositório:

```powershell
dotnet run --project .\ArquiteturaHexagonal.csproj
```

Informe um valor bruto usando vírgula ou ponto decimal, por exemplo `1000,00`.

## Escopo fiscal

O perfil em memória usa alíquotas meramente ilustrativas aplicadas diretamente ao valor bruto. Ele não representa o cálculo legal de um regime tributário brasileiro, não considera bases de cálculo, faixas, deduções, município, atividade ou período de apuração, e não deve ser usado para apuração fiscal. A POC deixa a origem do perfil isolada atrás de `ITaxProfileProvider` para permitir substituir os dados e regras por implementações adequadas.
