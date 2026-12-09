# CG_N3-2 — Questões 9 a 14

> [Roteiro completo da apresentação da Unidade 3, com trabalho em grupo e exemplos de código](explicacao-atividades-1-4-e-11-14.html)

Este projeto corresponde à continuação do trabalho da equipe na Unidade 3.

- **Questões 1 a 8:** já desenvolvidas pela equipe e mantidas como base do projeto.
- **Questão 9 — Interação: BBox:** seleção de polígonos pelo clique esquerdo do mouse, com teste inicial da BBox e verificação pelo algoritmo Scan Line. A BBox do polígono selecionado é destacada; quando nenhum polígono é selecionado, não há BBox destacada.
- **Questão 10 — Transformações geométricas: translação:** movimentação do polígono selecionado pelas setas direcionais, utilizando matriz de transformação, sem alterar diretamente as coordenadas originais dos vértices.
- **Questão 11 — Transformações geométricas: escala:** ampliação e redução uniforme do polígono selecionado em relação ao centro da sua BBox, utilizando matriz de transformação.
- **Questão 12 — Transformações geométricas: rotação:** rotação do polígono selecionado em relação ao centro da sua BBox, utilizando matriz de transformação.
- **Questão 13 — Grafo de cena: selecionar:** criação de novos polígonos como filhos do polígono selecionado. Os cliques são convertidos para o sistema de coordenadas local do pai.
- **Questão 14 — Grafo de cena: transformação:** acumulação da matriz global durante o percurso do grafo. Translação, escala e rotação aplicadas a um pai também transformam todos os seus descendentes.

## Controles das questões 9 a 14

- **Clique esquerdo:** tenta selecionar o polígono sob o cursor. A seleção verifica primeiro a BBox e depois o interior pelo Scan Line.
- **Setas direcionais:** movimentam o polígono selecionado por matriz de translação.
- `Home`: amplia o polígono selecionado em 10% em relação ao centro da BBox.
- `End`: reduz o polígono selecionado em 10% em relação ao centro da BBox.
- `3`: gira o polígono selecionado 5 graus no sentido anti-horário.
- `4`: gira o polígono selecionado 5 graus no sentido horário.

As teclas `3` e `4` também funcionam no teclado numérico.

## Criação no grafo de cena

- Para criar um polígono filho, selecione o pai com o clique esquerdo e comece o novo desenho com o botão direito.
- Para criar um polígono na raiz, clique primeiro em uma área vazia para limpar a seleção.
- O pai é definido no primeiro vértice e permanece o mesmo até finalizar o novo polígono com `Enter`.
- Ao transformar um polígono pai com as setas, `Home`/`End` ou `3`/`4`, os filhos acompanham a transformação global acumulada.

## Controles anteriores (questões 5 a 8)

Os controles abaixo pertencem às funcionalidades anteriores da equipe e foram mantidos no projeto:

- `E`: remove o vértice mais próximo do mouse no polígono selecionado. O polígono mantém no mínimo dois vértices.
- Durante a criação, os segmentos já desenhados permanecem visíveis como um rastro aberto.
- `Enter`: finaliza o polígono fechado e o seleciona.
- `P`: alterna o polígono selecionado entre aberto e fechado.
- `R`, `G`, `B`: define a cor do polígono selecionado como vermelho, verde ou azul.

## Projeto

Abra o arquivo `CG_N3.csproj` nesta pasta. A biblioteca `CG_Biblioteca` fica na pasta irmã e é referenciada pelo projeto.
