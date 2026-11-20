# CONTEXTO DO PROJETO — FinanceControl

> Cole este arquivo no início de uma nova conversa com o Claude e guarde-o na raiz do repositório.
> Atualize as seções "Estado atual" e "Próximo passo" ao final de cada etapa.

## 1. Objetivo
- Sistema de controle financeiro pessoal, feito do zero, para **portfólio profissional** (entrevistas) e **uso pessoal**.
- Sem assinatura, sem venda de licença, sem foco comercial por enquanto.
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

## 6. Regras de domínio (a detalhar)
- Dinheiro sempre em tipo decimal exato; nunca ponto flutuante.
- Campos obrigatórios são obrigatórios no código **e** no banco (restrições).
- Datas em UTC; conversão só na exibição.
- Operações compostas (ex.: criar parcelamento) em transação: grava tudo ou nada.
- Parcelamento modelado como **plano de parcelamento** com parcelas em registros próprios (duração restante e antecipação viram consultas simples).
- Exclusão lógica e trilha de auditoria (quem alterou, o quê e quando) para dados financeiros.
- Isolamento por usuário: todo dado pertence a um usuário e a consulta é filtrada por ele em um **único ponto** da infraestrutura.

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
- Projetos criados e referenciados; ainda sem código de negócio (só os arquivos de exemplo dos modelos, a apagar).
- Repositório Git ainda não criado.
- Decisões principais confirmadas (seção 2); itens da seção 3 ainda em aberto.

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
1. Criar o repositório Git na raiz, com `.gitignore` do modelo Visual Studio (mais banco local `.db`, `.env` e arquivos de segredos), conferir a lista de arquivos antes do primeiro commit e fazer o commit inicial.
2. Apagar os arquivos de exemplo (`Class1.cs`, `UnitTest1.cs`) e o exemplo da Api.
3. Modelar o domínio (transações, plano de parcelamento) começando pelos **testes** das regras.
