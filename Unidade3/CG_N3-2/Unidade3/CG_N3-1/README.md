# CG_N3 — itens 5 a 8

## Controles 

- `E`: remove o vértice mais próximo do mouse no polígono selecionado. O polígono mantém no mínimo dois vértices.
- Durante a criação, os segmentos já desenhados permanecem visíveis como um rastro aberto.
- `Enter`: finaliza o polígono fechado e o seleciona.
- `P`: alterna o polígono selecionado entre aberto e fechado.
- `R`, `G`, `B`: define a cor do polígono selecionado como vermelho, verde ou azul.
- Clique com o botão esquerdo: seleciona um polígono usando primeiro a BBox e depois o algoritmo Scan Line; a BBox do selecionado fica destacada.
- Setas direcionais: movimentam o polígono selecionado por meio de matriz de translação (passo de 0,05 no SRU).

## Diagrama de classes

```mermaid
classDiagram
  class Program {
    -Main() void
  }

  class Mundo {
    -static Objeto mundo
    -char rotuloAtual
    -Objeto objetoSelecionado
    -Poligono objetoNovo
    -List~Ponto4D~ pontosNovoPoligono
    -Transformacao4D matrizGrafo
    +Mundo(GameWindowSettings, NativeWindowSettings)
    #OnLoad() void
    #OnRenderFrame(FrameEventArgs e) void
    #OnUpdateFrame(FrameEventArgs e) void
    -MouseNoSRU() Ponto4D
    -AdicionarVertice(Ponto4D ponto) void
    -FinalizarPoligono() void
    -RemoverPoligonoSelecionado() void
    -MoverVerticeMaisProximo() void
    -RemoverVerticeMaisProximo() void
    -AlternarPoligonoAbertoFechado() void
    -AtribuirCorPoligonoSelecionado(Vector3 cor) void
  }

  class Poligono {
    -Shader shaderCor
    -bool fechado
    +Poligono(Objeto pai, char rotulo, List~Ponto4D~ pontos)
    +Fechar() void
    +AlternarAbertoFechado() void
    +AtribuirCor(Vector3 cor) void
  }

  class Objeto {
    #List~Ponto4D~ pontosLista
    +int PontosListaTamanho
    +PrimitiveType PrimitivaTipo
    +PontosAdicionar(Ponto4D ponto) void
    +PontosAlterar(Ponto4D ponto, int posicao) void
    +ObjetoRemover() void
    +ObjetoAtualizar() void
    +Desenhar(Transformacao4D matrizGrafo, Objeto objetoSelecionado) void
    +MatrizGlobalInversa(Ponto4D ponto) Ponto4D
    +PontoMaisPerto(Ponto4D ponto, bool remover) int
  }

  class Ponto4D {
    +double X
    +double Y
    +double Z
    +double W
  }

  class Transformacao4D {
    +AtribuirIdentidade() void
    +MultiplicarPonto(Ponto4D ponto) Ponto4D
    +MultiplicarMatriz(Transformacao4D matriz) Transformacao4D
  }

  class Shader {
    +SetVector3(string nome, Vector3 valor) void
    +SetMatrix4(string nome, Matrix4 valor) void
    +Use() void
  }

  class ShaderCorFrag {
    <<GLSL>>
    uniform vec3 cor
    saída RGBA opaca
  }

  GameWindow <|-- Mundo
  Objeto <|-- Poligono
  Program ..> Mundo : cria e executa
  Mundo --> Objeto : mantém a cena e a seleção
  Mundo --> Poligono : cria
  Objeto "1" *-- "*" Ponto4D : vértices
  Mundo ..> Transformacao4D : matriz do grafo
  Objeto ..> Transformacao4D : transforma vértices
  Poligono --> Shader : define a cor
  Shader ..> ShaderCorFrag : compila
```
