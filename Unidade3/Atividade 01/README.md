# Atividade 1 · Especificação

O Mundo recebe os controles e mantém a seleção. O Poligono representa o contorno e usa a estrutura gráfica de Objeto.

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
    -Objeto paiObjetoNovo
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
    +BBox Bbox()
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
