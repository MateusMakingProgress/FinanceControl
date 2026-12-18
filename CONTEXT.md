# CONTEXTO DO PROJETO — FinanceControl

> Cole este arquivo no início de uma nova conversa com o Claude e guarde-o na raiz do repositório.
> Atualize as seções "Estado atual" e "Próximo passo" ao final de cada etapa.

## 1. Objetivo
- Sistema de controle financeiro pessoal, feito do zero, para **portfólio profissional** (entrevistas) e **uso pessoal**.
- Sem assinatura, sem venda de licença, sem foco comercial por enquanto.
- **Forma de trabalho:** o autor quer acompanhamento passo a passo, com código e explicação de cada etapa (uma etapa por vez, em TDD). **Desde 16/12/2026:** o Claude escreve o código (testes e implementação); o autor lê, roda os testes, pergunta o que não entender e faz os commits. Trabalhar em branches `feature/...` e fazer commits pequenos, com mensagens em inglês. Criar a branch **antes** de mexer no código; nunca commitar direto na `main`.
- **Melhorias opcionais:** sempre anotar no backlog (seção 13) e, no momento adequado, perguntar ao autor se quer implementá-las.
- **Aprendizado:** até 15/12/2026 os desafios eram só com objetivo, **sem código de início**; a partir de 16/12/2026 a ajuda com código está liberada (o autor aprende melhor lendo o código pronto do que tentando escrever e se perdendo). O Claude entrega o código de cada etapa explicando o que cada parte faz e por quê; antes de usar um recurso novo do xUnit ou do C#, explicar o que ele faz (o autor tem pouca experiência com testes unitários). O plano e o escopo continuam os mesmos; muda só quem escreve o código.
- Princípios: enxuto, limpo, ferramentas simples, arquitetura em camadas, segurança, dados consistentes.
- Projeto anterior (apenas referência de requisitos, sem continuidade): github.com/MateusMakingProgress/PaydayCashTime

## 2. Decisões tomadas
| Tema | Decisão | Motivo |
|---|---|---|
| Plataforma | .NET com Web API | Ecossistema que o autor quer mostrar no portfólio |
| Armazenamento | Banco de dados na nuvem (descartado o modelo local-first com arquivo do usuário) | Decisão do autor |
| Idioma do código | Nomes de classes, models, métodos e arquivos **em inglês** | Padrão profissional |
| Autenticação | ASP.NET Core Identity + JWT | Mostra domínio de segurança; cada usuário só vê os próprios dados |
| Banco de dados | **PostgreSQL** via EF Core com migrations | Padrão de mercado |
| Banco em desenvolvimento | PostgreSQL **local** (contêiner) durante todo o desenvolvimento | Evita depender da nuvem e proteger dados reais enquanto o sistema é testado |
| Banco em produção | **Neon** (plano gratuito); a migração só acontece quando todos os testes estiverem concluídos e o sistema estiver 100% aceitável para uso | Dados reais do autor ficam na nuvem, sem depender do computador dele |
| Moeda | Somente **Real (BRL)** | Projeto pessoal; um conversor de moedas pode vir no futuro, fora do foco |
| Versão do .NET | **.NET 10 (LTS)** | Conferido no NuGet em 19/11/2026: o provider `Npgsql.EntityFrameworkCore.PostgreSQL` para o .NET 11 só tem versão candidata (11.0.0-rc.3), sem versão estável. Reavaliar a migração para o .NET 11 quando o provider tiver versão estável (ver seção 3) |
| Front-end | **Angular** | Autor já conhece; será feito depois da API |
| Escopo | Sem assinatura nem licença | Portfólio + uso pessoal |
| Tipo de API | **Controllers** (API tradicional), não minimal APIs | Mais estrutura pronta para quem está aprendendo, peso no mercado e comparação direta com o projeto antigo. Controller **fino**: só recebe, chama a Application e responde. Trocar para minimal APIs no futuro mexeria só na camada Api |

## 3. Em aberto e plano de migração

**Em aberto**
| Tema | Observação |
|---|---|
| Hospedagem da API | A definir mais adiante; planos gratuitos costumam "dormir" quando ficam parados. Não bloqueia o desenvolvimento |
| Migração para o .NET 11 | Reavaliar quando existir versão **estável** (sem `preview`/`rc`) do `Npgsql.EntityFrameworkCore.PostgreSQL` 11.x no NuGet. O .NET 11 (STS) foi lançado em 10/11/2026; .NET 8 e 9 estão sem suporte desde 10/11/2026 |

**Migração do PostgreSQL local para o Neon** (só acontece depois de cumprir tudo abaixo)
1. Todos os testes passando.
2. Sistema em condição 100% aceitável para uso real.
3. Migrations aplicam do zero em um banco vazio, sem erro.
4. Rotina de backup/exportação própria pronta e testada (a restauração gratuita do Neon cobre só 6 horas).
5. String de conexão fora do repositório, com conexão criptografada.
6. Dados de desenvolvimento não vão para o banco real.

### Limites verificados em novembro/2026 (confirmar na página oficial antes de depender deles)
- **Neon (gratuito):** 1 GB por projeto; computação suspende após 5 min parada e volta em poucas centenas de milissegundos; restauração instantânea com janela de apenas 6 horas; sem cartão de crédito.
- **Render (API gratuita):** dorme após 15 min parada e leva cerca de 1 min para acordar.
- **Atenção:** como o sistema guardará dados financeiros **reais** do autor, fazer **backup próprio periódico** (exportação), pois a janela de restauração gratuita é curta.

## 4. Arquitetura (camadas)
- **Domain:** entidades e regras de negócio puras, sem dependência de framework (parcelas, saldos, antecipação, validações de valores).
- **Application:** casos de uso, DTOs de entrada e saída, validações, interfaces (portas) de persistência e serviços.
- **Infrastructure:** acesso ao banco, implementação das portas, autenticação, serviços externos.
- **Api:** controllers finos; só recebem a requisição, chamam a Application e devolvem a resposta.
- **Regra de dependência:** Api → Application → Domain; Infrastructure implementa interfaces da Application; o Domain não depende de nada.
- Não usar, por enquanto, CQRS completo, mediadores ou microsserviços (excesso para o tamanho do projeto).

## 5. Convenções
- Entidades **nunca** saem pela API; sempre DTOs.
- Toda listagem é **paginada** e **filtrada**.
- Nenhuma regra de negócio em controller.
- Tratamento único de erros e de validação (sem repetição).
- Nomes claros e consistentes em inglês (ex.: `TransactionType`, em vez de `ExitJoin`).
- Reaproveitar funções e componentes; evitar duplicação.
- `.gitignore` completo desde o primeiro commit (sem `bin`, `obj`, `.vs`, banco local ou segredos).
- Segredos fora do repositório (variáveis de ambiente ou gerenciador de segredos).

## 6. Modelo e regras de domínio
> Regras desta seção confirmadas pelo autor em 20/11/2026.

### 6.1 Dinheiro (`Money`)
- Tipo próprio (value object) em cima de `decimal` (base 10, exato). Nunca `float`/`double`.
- Moeda: **Real (BRL)**, sem conversão. A criação passa só por `Money.Brl(...)`, o que permite acrescentar o código da moeda no futuro sem mexer no resto do sistema.
- No banco: `numeric(18,2)`.
- **Arredondamento comercial** (metade para cima: 0,005 → 0,01), sempre em 2 casas e só onde há divisão ou percentual.
- Somar e subtrair só valores da mesma moeda.
- Dividir em partes é uma operação de **alocação**: a soma das partes é sempre exatamente o total; os centavos que sobram vão para a **última** parte.
- O valor de uma transação é sempre maior que zero; a direção vem do tipo (receita ou despesa). O saldo pode ser negativo.

### 6.2 Planilha (`Household`) e membros (`Member`)
- `Household` é a "planilha". Na V1, **um login = uma planilha**. Todo dado pertence a uma planilha, e o isolamento e os filtros são por planilha.
- `Member` é uma pessoa dentro da planilha (ex.: usuário, esposa, filho A). O membro **não precisa ter login**.
- Cada receita e despesa tem um membro: quem **recebeu** ou quem **pagou**. O "para quem foi o gasto" (beneficiário) fica para depois.
- Visão **combinada** (tudo junto) ou **por membro**: são só formas de agrupar os mesmos dados. Divisão automática de custos entre membros fica para depois.
- Futuro: vincular um membro a um login e compartilhar uma planilha entre logins.

### 6.3 Transações
- **`Income` e `Expense` são entidades separadas** (evita campos opcionais que só servem a um dos tipos). `Expense`: valor maior que zero, data (`DateOnly`), descrição **opcional** (em branco vira nulo), natureza e forma de pagamento (`Cash`, `Debit`, `Credit`, `Pix`, `Transfer`); categoria e membro entram depois. Enums começam em 1 e valores fora da lista são rejeitados.
- **Natureza da despesa** (`Fixed`, `Variable`, `Unexpected`) é propriedade de **cada despesa**, e não da categoria. Ex.: Transporte pode ser fixo (passe mensal) ou variável (aplicativo) na mesma categoria.
- **Receita:** valor bruto e descontos opcionais (cada um com nome e valor). Líquido = bruto − descontos. Descontos não podem superar o bruto. O saldo usa o líquido. O usuário pode lançar direto o valor líquido, sem descontos.

### 6.4 Categorias
- Por planilha, criadas a partir de uma lista padrão no cadastro (ex.: moradia, transporte, alimentação, saúde, educação, lazer). **Renomeáveis**, e o usuário pode criar novas.
- A categoria tem identificador próprio e nome editável; renomear não altera os lançamentos. Categoria com lançamentos é **arquivada**, não apagada.

### 6.5 Cartão de crédito e fatura
- `CreditCard`: nome, dia de fechamento e dia de vencimento.
- Despesa em crédito referencia um cartão. O sistema calcula a **fatura** e o **mês em que o dinheiro sai** a partir da data da compra e do dia de fechamento.
- Regra inicial: compra **antes** do dia de fechamento entra na fatura que fecha neste mês; compra **no dia do fechamento ou depois** entra na fatura seguinte (a regra varia por banco; pode virar opção por cartão).
- Se o vencimento for anterior ao fechamento no calendário (ex.: fecha dia 25 e vence dia 5), o vencimento cai no mês seguinte.
- Dia que não existe no mês (ex.: 31 em fevereiro): usa o último dia do mês.
- Os totais por mês usam o mês de **vencimento** (saída do dinheiro, visão de caixa). A visão por data da compra (competência) fica para depois.
- Ao registrar um gasto imprevisto, o sistema **mostra antes de salvar** em qual fatura e mês ele cai.

### 6.6 Parcelamento (V1: valores informados pelo usuário)
- **O sistema não calcula juros na V1.** O usuário informa o valor que realmente paga (já com juros e taxas), porque cada banco usa fórmulas e taxas próprias e um cálculo próprio geraria divergência com o extrato.
- Duas formas de criar: (a) valor total + número de parcelas, com divisão por alocação; (b) valor da parcela + número de parcelas, e o total é a soma.
- `InstallmentPlan` gera `Installment`: número, vencimento, valor e situação (`Pending`, `Paid`, `Anticipated`).
- No cartão, as parcelas caem em faturas consecutivas a partir da primeira.
- Vencimentos mensais mantêm o dia original, ajustado nos meses curtos (31/01 → 28/02 → 31/03).
- Um simulador de juros (ex.: tabela Price) pode virar ferramenta futura, separada do núcleo.

### 6.7 Antecipação
- Antecipar consome as parcelas **do final**, encurtando o prazo. Ex.: 4 parcelas, antecipa 1 → o plano passa a durar 3 meses.
- O valor antecipado é lançado no mês atual (ou no mês escolhido).
- **Desconto:** o usuário informa o valor efetivamente pago; a diferença para o valor original é registrada como economia. Padrão: sem desconto.
- **Simular antes de aplicar:** a simulação não grava nada e devolve o antes e o depois (mês atual: valor A → B; último mês previsto: valor C → D, ou "mês removido").
- **Aplicar exige segunda confirmação** e revalida contra o estado atual: se o plano mudou desde a simulação, a aplicação é recusada e pede nova simulação.
- Não se antecipa parcela já paga ou já antecipada, nem mais parcelas do que restam.

### 6.8 Totais e saldo
- Por mês e período: receitas líquidas, despesas, **saldo** (positivo/negativo sinalizado), total de imprevistos, comprometimento com parcelas futuras e tempo restante.
- Saldo projetado considera as parcelas futuras já cadastradas.
- Visões combinada e por membro; a soma dos membros é igual ao total combinado.

### 6.9 Regras gerais
- Campos obrigatórios são obrigatórios no código **e** no banco (restrições).
- Datas de calendário (compra, vencimento) são **datas sem hora**; carimbos de criação e alteração em UTC.
- Operações compostas (ex.: criar parcelamento) em transação do banco: grava tudo ou nada.
- Exclusão lógica e trilha de auditoria (quem alterou, o quê e quando) para dados financeiros.
- Isolamento por planilha: todo dado pertence a uma planilha e a consulta é filtrada por ela em um **único ponto** da infraestrutura.

### 6.10 Casos de teste iniciais (Domain), em linguagem simples
**Dinheiro**
1. R$ 10,00 + R$ 5,50 = R$ 15,50.
2. Dividir R$ 100,00 em 3 → 33,33; 33,33; 33,34 (soma = 100,00).
3. Dividir R$ 0,01 em 3 → 0,00; 0,00; 0,01 (soma preservada).
3b. Dividir em menos de 1 parte (0 ou negativo) é rejeitado.
4. Arredondamento: 0,005 vira 0,01; 0,004 vira 0,00.
5. Transação com valor zero ou negativo é rejeitada.
**Receita**
6. Bruto 5.000,00 com descontos de 500,00 e 300,00 → líquido 4.200,00.
7. Descontos maiores que o bruto são rejeitados.
**Parcelamento**
8. Total 1.000,00 em 3 parcelas → 333,33; 333,33; 333,34.
9. Parcela de 150,00 × 4 → total 600,00.
10. Número de parcelas menor que 1 é rejeitado; 1 parcela é válida.
11. Primeira parcela em 31/01 → 28/02 (29 em ano bissexto) → 31/03.
**Antecipação**
12. 4 parcelas, antecipa 1 → restam 3 pendentes e o plano termina um mês antes.
13. Antecipar mais parcelas do que restam é rejeitado.
14. Antecipar parcela já paga ou antecipada é rejeitado.
15. Antecipar uma parcela de 100,00 pagando 90,00 → economia de 10,00.
16. Simular não altera o plano.
17. Aplicar uma simulação depois de o plano ter mudado é recusado.
**Cartão**
18. Fechamento dia 10: compra no dia 9 → fatura deste mês; no dia 10 e no dia 11 → fatura seguinte.
19. Fecha dia 25 e vence dia 5 → vencimento no mês seguinte.
20. Fechamento dia 31 em fevereiro → último dia do mês.
21. Parcelas no cartão caem em faturas consecutivas.
**Totais**
22. Mês sem transações → tudo zero.
23. Saldo negativo é sinalizado como negativo.
24. Soma dos totais por membro = total combinado.
**Isolamento (integração)**
25. Uma planilha nunca enxerga nem altera dados de outra.

## 7. Funcionalidades
**Iniciais**
- Cadastro e autenticação de usuário.
- Receitas (salários) e descontos.
- Despesas, incluindo gastos imprevistos.
- Parcelas a pagar: quanto tempo duram, simulação de antecipação.
- Somas e totais por período.

**Futuras (a definir)**
- Categorias e orçamentos, relatórios, metas, exportação de dados, contas compartilhadas (casal/família).
- **Check-in ao abrir a planilha:** perguntar se houve algum gasto imprevisto recente para registrar, evitando perder o controle. Deve ter registro de "último check-in" por usuário e opção de desativar/ajustar a frequência.
- **Dicas de educação financeira:** mensagens e alertas variados (ex.: para que serve o CPF na nota, o que fazer com a nota fiscal). Conteúdo curado, guardado como dados separados do núcleo financeiro (texto, categoria, fonte oficial, data da última revisão), exibido em rotação e com opção de dispensar. Cada dica deve ser conferida em fonte oficial antes de publicar, pois regras (especialmente programas de nota fiscal) variam por estado e mudam com o tempo.

## 8. Erros do projeto anterior a evitar
- Sem autenticação real e sem `UserId` nas transações (todos viam tudo).
- Entidades expostas direto na API.
- Retorno da lista inteira em todo POST/PUT/DELETE, sem paginação.
- Regra de negócio dentro de controller; sem camada de serviço.
- Bug no `Update` (busca antes de validar o `id`; não trata item inexistente).
- Valores e datas anuláveis onde deveriam ser obrigatórios; `DateTime` sem fuso.
- Repositório sujo (`bin/`, `obj/`, `.vs/`, banco `.db` commitados).
- Nomes confusos (`ExitJoin`, `ClienteApp`).
- Reaproveitar do antigo apenas a ideia: tipos de transação, formas de pagamento e parcelamento.

## 9. Qualidade e testes
O autor está aprendendo testes; explicar os conceitos com calma ao aplicar cada regra.

### Conceitos
- **Teste unitário:** verifica uma regra pequena de forma isolada, sem banco, sem rede e sem relógio real. Roda em milissegundos.
- **Teste de integração:** verifica peças trabalhando juntas (API + EF Core + PostgreSQL real em contêiner). São menos e mais lentos.
- **Proporção:** muitos unitários, alguns de integração, pouquíssimos de ponta a ponta.
- **Estrutura de cada teste (Arrange / Act / Assert):** preparar os dados, executar a ação, conferir o resultado. Separar essas três partes visualmente.

### Regras
1. **Um comportamento por teste.** Se o nome precisa de "e", são dois testes.
2. **Nome em inglês que diz cenário e resultado esperado** (ex.: `Method_Scenario_ExpectedResult`).
3. **Independentes e determinísticos:** não dependem de ordem nem de estado compartilhado. Data/hora e valores aleatórios entram por uma abstração injetada (ex.: relógio), nunca direto do sistema.
4. **Testar comportamento observável, não detalhes internos.** Refatorar sem mudar o comportamento não deve quebrar testes.
5. **Sem banco, rede ou arquivos nos unitários.** Dublês (fakes/mocks) só nas fronteiras (interfaces da Application). Nunca simular o Domain.
6. **Cobrir sempre:** caminho feliz, limites (zero, um, máximo), entradas inválidas (nulo, negativo, data impossível) e arredondamento de dinheiro.
7. **Bug encontrado = primeiro escrever o teste que falha, depois corrigir.**
8. **Testes simples de ler:** dados explícitos, sem `if` nem laços dentro do teste; construtores auxiliares para criar entidades.
9. **Cobertura é indicador, não meta.** Não perseguir 100%; priorizar Domain e Application.
10. **Teste quebrado = build quebrado.** Nunca desativar teste para "passar".
11. **Isolamento entre usuários é testado:** o usuário A nunca enxerga nem altera dado do usuário B (teste de integração).
12. **Criação de objetos nos testes por método auxiliar:** um método na classe de testes cria o objeto com valores padrão e recebe, por parâmetros opcionais nomeados, só o que o teste quer variar. Assim, se o construtor mudar, corrige-se em um lugar. O `Assert` nunca é alterado para fazer um teste passar. Nos auxiliares de teste, os argumentos são sempre **nomeados**. Enums são constantes e podem ser o valor padrão direto; `Money` e `DateOnly` não podem, então o parâmetro é simples (`decimal`) ou anulável (`DateOnly?`) e o valor real é montado dentro do método (com `??`). Datas dos testes são fixas, nunca `DateTime.Now`.

### Onde testar em cada camada
- **Domain:** maioria dos testes unitários (parcelas, antecipação, totais, validações de valor).
- **Application:** unitários com as portas de persistência substituídas por dublês.
- **Infrastructure:** integração com **PostgreSQL real** em contêiner (não banco em memória nem SQLite, pois o comportamento difere).
- **Api:** poucos testes de integração (autenticação, autorização, códigos HTTP, paginação).

### Fluxo de trabalho
- Nas regras de domínio, usar **TDD**: escrever o teste (falha), implementar o mínimo para passar, refatorar.
- Um projeto de testes por camada, espelhando a estrutura do código.

### Ferramentas (confirmar versões e licenças ao iniciar o projeto)
- xUnit como framework; biblioteca de dublês simples (ex.: NSubstitute); asserções nativas ou uma biblioteca leve; Testcontainers para o PostgreSQL de integração.
- Conferir a licença de bibliotecas de asserção e de dublês antes de adotar, pois algumas mudaram de modelo recentemente.

### Primeiros casos obrigatórios (Domain)
- Parcelamento com divisão não exata (ex.: valor que não divide igualmente): a soma das parcelas deve ser exatamente o valor total; a diferença de centavos vai para uma parcela definida (ex.: a última).
- Antecipação de parcelas: recalcula parcelas restantes e valor pago.
- Totais por período, incluindo período sem transações.
- Valores zero, negativos e datas inválidas rejeitados.

### Integração contínua
- Build e todos os testes rodam a cada push; falha bloqueia a integração.

## 10. Segurança e dados
- Senhas com hash (nunca em texto); conexão criptografada com o banco.
- Cada usuário acessa somente os próprios dados.
- Backup periódico próprio dos dados reais.
- Mesmo sendo projeto pessoal, tratar os dados como dados pessoais/financeiros reais.

## 11. Estado atual
- Solução `FinanceControl` (formato `.slnx`) criada no Visual Studio, em `E:\FinanceControl`, em .NET 10; **compila sem erros** (build da solução inteira em 20/11/2026).
- Projetos criados e referenciados.
- Repositório Git local criado em 20/11/2026, branch `main`, com `.gitignore` (modelo Visual Studio + `.db`, `.db-shm`, `.db-wal`, `.env`); publicado no GitHub (repositório público: github.com/MateusMakingProgress/FinanceControl; o Claude lê a branch depois do `git push`, somente leitura).
- Decisões principais confirmadas (seção 2); itens da seção 3 ainda em aberto.

### Domain já implementado (testes verdes, em `main`)
- `Money` (`ValueObjects`): criação só por `Money.Brl(...)`, arredondamento comercial em 2 casas, `Add`, `Subtract`, `Allocate` (centavos que sobram na última parte; menos de 1 parte é rejeitado), `IsPositive` e `IsNegative`.
- `Deduction` (`ValueObjects`): nome obrigatório (vazio ou só espaços é rejeitado) e valor não negativo.
- `LedgerEntry` (`Entities`): classe base abstrata com data (`DateOnly`) e descrição opcional (em branco vira nulo); `Income` e `Expense` herdam dela. Oferece `VerifyPositiveValue(Money value, string valueName)` (`protected static`), o **ponto único** da regra "valor maior que zero": lança `DomainException` com a mensagem "`<valueName>` must be greater than zero.". Não expõe propriedade de valor (ver item 13 do backlog).
- `Income` (`Entities`): herda de `LedgerEntry`; bruto maior que zero (`VerifyPositiveValue(gross, "Gross income")`); descontos não podem superar o bruto (igual é permitido); `Net` = bruto − descontos.
- `Expense` (`Entities`): herda de `LedgerEntry`; valor maior que zero (`VerifyPositiveValue(amount, "Amount expense")`), natureza e forma de pagamento validadas (cada uma com teste próprio).
- Testes: `IncomeTests` e `ExpenseTests` criam os objetos por `CreateIncome` e `CreateExpense` (método auxiliar, parâmetros opcionais nomeados).
- `Guard` (`Common`, `internal`): validações compartilhadas do Domain. `NotBlank(value, valueName)` rejeita texto vazio ou só espaços e devolve o texto sem espaços nas pontas; `NotEmpty(Guid, valueName)` rejeita `Guid.Empty`. As mensagens dizem qual valor falhou.
- `Member` (`Entities`): `Id` (`Guid`, vindo de fora), nome (obrigatório, sem espaços nas pontas) e `HouseholdId` (guarda o `Id` da planilha, e não uma referência a ela). `Id` e `HouseholdId` vazios são rejeitados.
- `Household` (`Entities`): `Id` (de fora, vazio rejeitado), nome obrigatório sem espaços nas pontas e `Members` somente leitura (`AsReadOnly()`). `AddMember` rejeita: membro nulo (`ArgumentNullException`, uso incorreto), membro de outra planilha (`HouseholdId` diferente), `Id` já existente e nome já usado na mesma planilha (ignora maiúsculas e minúsculas). Testes com `CreateHousehold` e `CreateMember` (`Guid` fixos, argumentos nomeados).
- `ExpenseNature` e `PaymentMethod` (`Enums`): numerados a partir de 1; valores fora da lista são rejeitados.
- `DomainException` (`Exceptions`): violação de regra de negócio. Exceções de argumento do .NET ficam para uso incorreto por quem programa.

### Em andamento (18/12/2026)
- Nada em andamento. Concluídos e mesclados na `main`: `LedgerEntry`, `CreateIncome`/`CreateExpense`, `VerifyPositiveValue` (item 8) e, em 18/12/2026, `Guard`, `Member` e `Household` (branch `feature/household-member`, 58 testes esperados no total).
- Forma de trabalhar com o autor (desde 16/12/2026): o Claude escreve o código e explica cada parte; o autor lê, roda os testes e pergunta. Quando houver erro, apontar a causa e o caminho; explicar cada recurso novo do C#/xUnit antes de usar. Código compartilhado por `git push`, e o Claude lê a branch no GitHub (repositório público, só leitura).
- Hábito de estudo: depois de ler cada etapa, explicar em uma frase o que o teste garante; quebrar a regra de propósito e ver o teste falhar antes de confiar nele.

### Estrutura em disco
- `E:\FinanceControl\FinanceControl.slnx`
- `src\FinanceControl.Domain`, `src\FinanceControl.Application`, `src\FinanceControl.Infrastructure`, `src\FinanceControl.Api` (ASP.NET Core Web API com controllers)
- `tests\FinanceControl.Domain.Tests`, `tests\FinanceControl.Application.Tests`, `tests\FinanceControl.Infrastructure.Tests`, `tests\FinanceControl.Api.Tests` (xUnit)
- Em `src` e `tests` as pastas existem **no disco** (não só como pastas de solução do Visual Studio).

### Referências entre projetos
- Application → Domain; Infrastructure → Application; Api → Application e Infrastructure.
- Cada projeto de testes referencia o projeto que testa.
- O Domain não referencia nenhum projeto.

## 12. Próximo passo
(Feitos: estrutura, Git, `Money`, `Deduction`, `Income`, `Expense`, `LedgerEntry`, ponto único da regra "maior que zero", `Guard`, `Member` e `Household`.)
1. **Decidido (29/11/2026):** extrair a classe base `LedgerEntry` ANTES de acrescentar campos; depois acrescentar `Id`, planilha, membro e categoria na etapa de ligação (item 7 do backlog). **Situação:** `LedgerEntry` concluída em 01/12/2026; o ponto único `VerifyPositiveValue` em 02/12/2026. O `Amount` comum na base fica adiado (item 13).
2. ~~`Household` e `Member`~~ **Concluído em 18/12/2026.** Decisões (16/12/2026): nomes obrigatórios sem espaços nas pontas; nomes repetidos na mesma planilha rejeitados (ignora maiúsculas e minúsculas); `Id` (`Guid`) vem de fora e `Guid.Empty` é rejeitado; lista de membros somente leitura. Fora do escopo: remover ou renomear membro, ligar membro a login (item 19). O `Id` de `Income` e `Expense` fica para a etapa de ligação (item 7).
3. **Próximo:** `Category` (padrão, renomear, arquivar; seção 6.4). Antes do código, o autor confirma as decisões (nome obrigatório e único por planilha? como representar "arquivada"? onde mora a lista padrão?).
4. Ligar receitas e despesas a planilha, membro e categoria.
5. Parcelamento e antecipação (6.6 e 6.7), depois cartão e fatura (6.5) e totais (6.8).
6. Camada Application (casos de uso, portas de persistência), depois Infrastructure (PostgreSQL/EF Core) e Api.

## 13. Backlog de melhorias opcionais
Perguntar ao autor, no momento indicado, se quer implementar.
| # | Melhoria | Origem | Quando perguntar |
|---|---|---|---|
| 1 | ~~`Money.IsPositive` / `IsNegative`~~ **Concluído** em 23/11/2026 (`IsZero` não foi criado: ninguém precisa dele) | Etapas 5 e 6 | — |
| 2 | Teste de limite documentando que desconto de R$ 0,00 é aceito (decisão consciente) | Etapa 6 | Ao revisar as regras de `Deduction` |
| 3 | Distribuir os centavos que sobram um por parte, em vez de tudo na última | Etapa 3 | Ao implementar o parcelamento |
| 4 | ~~Texto vazio~~ **Decidido**: descrição da despesa opcional (em branco vira nulo); nome do desconto obrigatório | Etapa 6 | — |
| 5 | ~~Enums inválidos~~ **Decidido**: validar no Domain (`Enum.IsDefined`); enums começam em 1 para que o valor padrão (0) seja inválido | Planejamento da `Expense` | — |
| 6 | Mapear `DomainException` para mensagens amigáveis em português na API | Etapa 5 | Ao criar a camada Api |
| 7 | Completar `Income` e `Expense` com `Id`, categoria e membro (data e descrição já vêm da `LedgerEntry`) | Etapa 4 | Ao ligar categoria, membro e persistência |
| 8 | ~~Extrair o que for comum entre `Income` e `Expense`~~ **Concluído** em 02/12/2026: data e descrição na `LedgerEntry` e a regra "maior que zero" em `VerifyPositiveValue` (a validação do valor é um método, e não uma propriedade comum) | Etapa 4 (regra dos três) | — |
| 9 | Revisar nomes de testes e variáveis pouco claros (ex.: `total`/`sub` → `expected`/`result`) | Etapa 4 | Em uma revisão geral dos testes |
| 10 | Remover espaços das pontas dos textos (descrição da despesa, nome do desconto). `Guard.NotBlank` já faz isso e pode ser reaproveitada | Etapa 7 | Ao revisar as validações de texto |
| 11 | A regra "o membro e a categoria informados pertencem à planilha" depende de dados, então é da camada Application (testar com dublês) | Planejamento da etapa 7 | Ao criar a camada Application |
| 12 | Nomes das categorias padrão em português e possível localização/tradução | Planejamento da etapa 8 | Quando houver telas ou mais de um idioma |
| 13 | Decidir se `LedgerEntry` expõe um valor comum a receita e despesa (ex.: `Amount`, que na receita seria o líquido), útil para os totais. **Adiado** em 02/12/2026: não colocar na base agora | Planejamento da etapa 7 | Ao implementar os totais (6.8) |
| 14 | Padronizar o estilo do código: namespaces em formato de arquivo (`namespace X;`) e remover `using` não usados (pode ser imposto por um `.editorconfig`) | Etapa 7 (revisão do código do autor) | Em uma revisão geral de estilo |
| 15 | `deductions` nulo na `Income`: hoje `deductions.ToList()` lança erro genérico do .NET; decidir se vira exceção de argumento explícita (uso incorreto de quem programa, e não regra de negócio) | Item 8 | Em uma revisão geral das validações |
| 16 | `Income.Deductions` devolve a própria lista interna como `IReadOnlyList`; quem fizer cast para `List<Deduction>` consegue alterá-la. Avaliar uma cópia somente leitura (`Household.Members` já nasceu assim, com `AsReadOnly()`) | Item 8 | Ao revisar o encapsulamento da `Income` |
| 17 | ~~Método auxiliar `CreateExpense` nos testes da `Expense`~~ **Concluído** em 02/12/2026 | Revisão do `ExpenseTests` | — |
| 18 | Teste que confira o **texto** da mensagem da `DomainException`. **Parcial:** a mensagem do nome repetido na `Household` já tem teste (18/12/2026, depois de um `$` esquecido passar despercebido); as demais mensagens ainda só têm o tipo conferido | Item 8 | Ao criar a camada Api (junto do item 6) |
| 19 | Remover e renomear membro; vincular membro a um login e compartilhar a planilha entre logins | Passo 2 (`Household`) | Ao criar a camada Application e a autenticação |
