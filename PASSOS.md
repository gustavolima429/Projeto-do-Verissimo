# IF Food: roteiro da reformulação

## Banco de dados

O único script do banco é o **`Downloads\G8.sql`** (com cópia de segurança em `G8_backup.sql`).
No fim dele foram acrescentadas as tabelas `G8_Pedido` e `G8_Item_Pedido`. Rode só esse trecho novo, porque as outras tabelas já existem.

### Regras
- Só criamos tabelas **novas**, sempre com o prefixo `G8_`.
- **Nunca** alteramos uma tabela que não comece com `G8_` (`PRODUTO`, `PEDIDO`, `ITEM_PEDIDO`...).
- Só gravamos dados nas tabelas `G8_`. As tabelas `PEDIDO`, `PRODUTO` e `ITEM_PEDIDO` não são nossas.
- Toda coluna tem o tipo de dado certo.

### Quem usa cada tabela
| Tabela | Usada por | Observação |
|---|---|---|
| `G8_Usuario` | `UsuarioBD` | login, cadastro, perfil, Ger. Usuário (pela chave `id_usuario`) |
| `G8_Imagens` + `G8_Imagem_Usuario` | `UsuarioBD` (foto) | a foto do usuário também fica no banco (BLOB `IMAGEM`); `id_img` não é gerado sozinho, então o sistema usa MAX + 1 |
| `G8_Produto` | `ProdutoBD` | `id_produto` não é gerado sozinho (MAX + 1). **Preço máximo R$ 99,99** (`numeric(4,2)`; o `BancoSetup` aumenta a coluna se ela ainda for (3,2)). Não tem estoque. |
| `G8_Pedido` + `G8_Item_Pedido` | `PedidoBD`, `ItemPedidoBD` | criadas no fim do G8.sql. O carrinho é um pedido RASCUNHO. |
| `G8_Imagens` + `G8_Imagem_Produto` | `ProdutoBD` (foto do produto) | a foto fica **dentro do banco**: coluna `IMAGEM` (BLOB) da `G8_Imagens`; a `G8_Imagem_Produto` liga a foto ao `G8_Produto` |
| `G8_Carrinho` | **não é usada** | a chave estrangeira dela aponta para `PRODUTO` (não é do grupo), e não para `G8_Produto` |

## Estrutura

```
Classes/
  Usuario.cs          (modelo + IdUsuario + Foto + EhAdm())
  Produto.cs          (IdProduto, Nome, Preco, Categoria, Descricao)
  Pedido.cs           (status RASCUNHO/CONFIRMADO/FINALIZADO + Copiar())
  ItemPedido.cs       (modelo)
  ImagemUtil.cs       (arquivo/imagem <-> bytes do BLOB; reduz para no máx. 800 px, JPEG)
  Sessao.cs           (static: usuário logado + pedido atual)
  Verificadores.cs    (campos vazios)
  Impressao.cs        (PrintDocument para todos os relatórios + Coluna())
  BD/
    ConexaoOracle.cs
    Interfaces/IBD.cs
    UsuarioBD.cs      (G8_Usuario + G8_Imagens + G8_Imagem_Usuario)
    ProdutoBD.cs      (G8_Produto + foto em G8_Imagens / G8_Imagem_Produto)
    PedidoBD.cs       (G8_Pedido: salvar em transação, listar, finalizar)
    ItemPedidoBD.cs   (G8_Item_Pedido com JOIN na G8_Produto)
Forms/
  FrmAcesso           (login + cadastro numa tela só, com MenuStrip)
  FrmPrincipal        (MenuStrip: Perfil / Ver Carrinho / ADM + painel do perfil + relatórios)
  FrmEditarPerfil     (foto com OpenFileDialog, gravada no banco como BLOB + nome)
  FrmProduto          (cadastrar e editar produto: nome, categoria, preço, descrição, FOTO)
  FrmEscolherProduto  (lista para escolher: editar ou pôr no carrinho; mostra a foto ao selecionar)
  FrmUsuario          (cadastrar e editar usuário, feito pelo ADM)
  FrmEscolherUsuario  (lista para escolher o usuário a editar ou excluir)
  FrmCarrinho         (If Food: mexe numa cópia, grava em Salvar rascunho/Confirmar)
  FrmMeusPedidos      (Outros e Finalizar Pedido)
  FrmHistoricoGeral   (ADM: pedidos de TODOS os usuários, com filtro por situação e cliente)
```

## Passos

- [x] 0. Banco: tabelas de pedido no G8.sql e limpeza do .csproj
- [x] 1. Classes de modelo + Sessao
- [x] 2. UsuarioBD completo
- [x] 3. FrmAcesso (login + cadastro)
- [x] 4. FrmPrincipal (MenuStrip + Ver Perfil + menu ADM só para ADM)
- [x] 5. Editar Perfil (OpenFileDialog para a foto + alterar nome)
- [x] 6. Ger. Produto (cadastrar, editar, imprimir) + classe Impressao (PrintDocument)
- [x] 7. Ger. Usuário (cadastrar, editar, imprimir)
- [x] 8. Carrinho "If Food" (edita uma CÓPIA; só grava em Salvar Rascunho/Confirmar)
- [x] 9. Carrinho "Outros" + Finalizar Pedido
- [x] 10. Imprimir Histórico de Pedidos (mais recente para o mais antigo)
- [x] 11. Apagar as telas antigas (os originais estão no IF_FOOD.zip)
- [x] 12. Adaptar o sistema às tabelas reais do G8.sql

## Ajustes finais
- [x] Tabelas G8_PRODUTO / G8_PEDIDO / G8_ITEM_PEDIDO: o programa confere ao abrir (`BancoSetup`) e cria só se faltar (corrige "tabela não existe")
- [x] "Imprimir" agora só mostra os dados numa ListBox (`FrmRelatorio`); sem impressora, sem PrintDocument
- [x] Menu Ver Carrinho > **Novo Pedido**: começa um pedido vazio e já abre a lista de produtos
- [x] Visual estilo iFood: `Classes/Tema.cs` (menu vermelho, letras brancas, menus suspensos brancos) + relatórios em ListBox com cabeçalho e total fixos
- [x] Foto do produto salva no banco: `FrmProduto` (Escolher foto / Remover foto) -> `ProdutoBD` grava o BLOB em `G8_Imagens.IMAGEM` e liga em `G8_Imagem_Produto` (tudo numa transação). `BancoSetup` cria a coluna/tabela se faltar.
- [x] Foto de perfil do usuário também no banco (BLOB): `Usuario.Foto` agora é `byte[]`; não copia mais arquivo para a pasta `Fotos`
- [x] Preço do produto agora é `NUMBER(4,2)` (máx. R$ 99,99), no SQL e no sistema
- [x] ADM > **Histórico Geral de Pedidos**: tela `FrmHistoricoGeral` (todos os usuários, do mais recente ao mais antigo, filtros de situação e cliente; o total não conta rascunhos)
- [x] ADM > Ger. Usuário > **Excluir** e Ger. Produto > **Excluir** (só tabelas G8_):
  - usuário: apaga também os pedidos/itens, o carrinho e a foto dele; não deixa excluir a si mesmo nem o último ADM
  - produto: apaga a foto e tira o produto dos carrinhos RASCUNHO; **não deixa excluir** se ele estiver em pedido CONFIRMADO/FINALIZADO (quebraria o histórico)
