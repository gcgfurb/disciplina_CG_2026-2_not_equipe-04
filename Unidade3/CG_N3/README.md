# CG_N3 — itens 1 a 4

## Controles

- botão direito: adiciona um vértice ao novo polígono;
- `Enter`: finaliza e seleciona o novo polígono;
- `D`: remove o polígono selecionado;
- `V`: enquanto pressionada, move o vértice mais próximo para a posição do mouse;
- `Esc`: fecha a aplicação.

Um polígono só é criado após o segundo vértice. Pressionar `Enter` quando apenas um ponto foi informado descarta esse ponto.

## Diagrama de classes

```mermaid
classDiagram
  class Program {
    -Main() void
  }

  class Mundo {
    -Objeto mundo
    -char rotuloAtual
    -Objeto objetoSelecionado
    -Poligono objetoNovo
    -List~Ponto4D~ pontosNovoPoligono
    -Transformacao4D matrizGrafo
    #OnLoad() void
    #OnRenderFrame(FrameEventArgs e) void
    #OnUpdateFrame(FrameEventArgs e) void
    -MouseNoSRU() Ponto4D
    -AdicionarVertice(Ponto4D ponto) void
    -FinalizarPoligono() void
    -RemoverPoligonoSelecionado() void
    -MoverVerticeMaisProximo() void
  }

  class Poligono {
    +Poligono(Objeto pai, char rotulo, List~Ponto4D~ pontos)
  }

  class Objeto {
    #List~Ponto4D~ pontosLista
    +int PontosListaTamanho
    +PontosAdicionar(Ponto4D ponto) void
    +ObjetoRemover() void
    +MatrizGlobalInversa(Ponto4D ponto) Ponto4D
    +PontoMaisPerto(Ponto4D ponto, bool remover) int
  }

  class Ponto4D {
    +double X
    +double Y
    +double Z
    +double W
  }

  GameWindow <|-- Mundo
  Objeto <|-- Poligono
  Mundo --> Objeto : mantém a cena e a seleção
  Mundo --> Poligono : cria
  Objeto "1" *-- "*" Ponto4D : vértices
```
