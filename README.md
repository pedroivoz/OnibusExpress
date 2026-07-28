---

# Decisões de Projeto

Durante o desenvolvimento foi adotada uma arquitetura em camadas (**Controller → Service → Entity Framework Core**) por ser a abordagem que melhor equilibra simplicidade, organização e prazo de entrega.

Embora arquiteturas como **Clean Architecture**, **DDD** ou **CQRS** proporcionem maior desacoplamento em sistemas de grande porte, elas também introduzem uma quantidade significativa de abstrações, interfaces e camadas adicionais.

Considerando que este projeto foi desenvolvido para um desafio técnico com prazo reduzido, a prioridade foi entregar uma solução que fosse:

- organizada;
- de fácil manutenção;
- com responsabilidades bem definidas;
- facilmente testável;
- preparada para evolução futura.

As responsabilidades foram distribuídas da seguinte forma:

### Controllers

Responsáveis exclusivamente por:

- receber as requisições HTTP;
- validar o fluxo da requisição;
- retornar os códigos HTTP apropriados;
- delegar toda a regra de negócio para a camada de Services.

### Services

Concentram toda a lógica de negócio da aplicação, incluindo:

- validações;
- consultas ao banco de dados;
- regras para emissão e cancelamento de passagens;
- cadastro de passageiros;
- gerenciamento de viagens e rotas.

Dessa forma, as Controllers permanecem enxutas e toda a regra de negócio fica centralizada em um único local.

### Entity Framework Core

Responsável pelo acesso aos dados através do DbContext, utilizando o padrão Repository implícito fornecido pelo próprio Entity Framework Core.

Também foram utilizadas configurações para:

- definição dos relacionamentos;
- índices únicos;
- restrições de exclusão;
- precisão de valores monetários;
- conversão de enums.

## Evolução futura
Em caso de evolução do projeto para um ambiente de produção com maior complexidade, algumas melhorias arquiteturais poderiam ser implementadas, como:

- Repositórios específicos para abstração do acesso aos dados;
- AutoMapper para mapeamento entre entidades e DTOs;
- Autenticação e autorização com JWT;
- Paginação, filtros e ordenação nas consultas;
- Logs estruturados e observabilidade;
- Cache para consultas frequentes.

Para o contexto deste desafio, optou-se por manter uma arquitetura simples, limpa e consistente, priorizando legibilidade, qualidade do código e cumprimento dos requisitos propostos.

![alt text](image.png) 
![alt text](image-1.png)

Cancelamento de Tickets

Uma decisão de projeto foi não utilizar a operação de DELETE para cancelar um ticket. Em vez de remover o registro do banco de dados, foi adotada uma abordagem baseada em status, utilizando um enum para representar o estado atual do ticket (por exemplo: Active, Cancelled, Used).

Essa estratégia preserva o histórico das operações, permitindo manter informações importantes para auditoria, rastreabilidade e consultas futuras. Além disso, evita a perda definitiva de dados que podem ser relevantes para relatórios, validações de negócio ou investigações de inconsistências.

Com essa abordagem, o cancelamento passa a ser uma alteração de estado da entidade, refletindo de forma mais fiel o processo de negócio: um ticket cancelado continua existindo, porém não pode mais ser utilizado.

![alt text](image-2.png)