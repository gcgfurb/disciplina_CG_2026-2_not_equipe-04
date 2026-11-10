using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using System.Collections.Generic;

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo;
    private char rotuloAtual = '?';
    private Objeto objetoSelecionado;
    private Poligono objetoNovo;
    private readonly List<Ponto4D> pontosNovoPoligono = [];
    private readonly Transformacao4D matrizGrafo = new();

    public Mundo(GameWindowSettings configuracaoJogo, NativeWindowSettings configuracaoJanela)
      : base(configuracaoJogo, configuracaoJanela)
    {
      mundo ??= new Objeto(null, ref rotuloAtual);
    }

    protected override void OnLoad()
    {
      base.OnLoad();
      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit);
      matrizGrafo.AtribuirIdentidade();
      mundo.Desenhar(matrizGrafo, objetoSelecionado);
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);

      if (KeyboardState.IsKeyPressed(Keys.Escape))
        Close();

      if (MouseState.IsButtonPressed(MouseButton.Right))
        AdicionarVertice(MouseNoSRU());

      if (KeyboardState.IsKeyPressed(Keys.Enter))
        FinalizarPoligono();

      if (KeyboardState.IsKeyPressed(Keys.D))
        RemoverPoligonoSelecionado();

      if (KeyboardState.IsKeyPressed(Keys.E))
        RemoverVerticeMaisProximo();

      if (KeyboardState.IsKeyPressed(Keys.P))
        AlternarPoligonoAbertoFechado();

      if (KeyboardState.IsKeyPressed(Keys.R))
        AtribuirCorPoligonoSelecionado(new Vector3(1.0f, 0.0f, 0.0f));

      if (KeyboardState.IsKeyPressed(Keys.G))
        AtribuirCorPoligonoSelecionado(new Vector3(0.0f, 1.0f, 0.0f));

      if (KeyboardState.IsKeyPressed(Keys.B))
        AtribuirCorPoligonoSelecionado(new Vector3(0.0f, 0.0f, 1.0f));

      if (KeyboardState.IsKeyDown(Keys.V))
        MoverVerticeMaisProximo();

      // ## 10. Transformações Geométricas: translação
      // Move o polígono selecionado usando a matriz de transformação.
      if (objetoSelecionado != null)
      {
        const double passoTranslacao = 0.05;
        const double fatorAmpliacao = 1.1;
        const double fatorReducao = 0.9;
        const double passoRotacaoGraus = 5.0;

        if (KeyboardState.IsKeyPressed(Keys.Left))
          objetoSelecionado.MatrizTranslacaoXYZ(-passoTranslacao, 0, 0);

        if (KeyboardState.IsKeyPressed(Keys.Right))
          objetoSelecionado.MatrizTranslacaoXYZ(passoTranslacao, 0, 0);

        if (KeyboardState.IsKeyPressed(Keys.Up))
          objetoSelecionado.MatrizTranslacaoXYZ(0, passoTranslacao, 0);

        if (KeyboardState.IsKeyPressed(Keys.Down))
          objetoSelecionado.MatrizTranslacaoXYZ(0, -passoTranslacao, 0);

        // ## 11. Transformações Geométricas: escala
        // Redimensiona pela matriz do objeto em relação ao centro da BBox.
        if (KeyboardState.IsKeyPressed(Keys.Home))
          objetoSelecionado.MatrizEscalaXYZBBox(
            fatorAmpliacao,
            fatorAmpliacao,
            1.0);

        if (KeyboardState.IsKeyPressed(Keys.End))
          objetoSelecionado.MatrizEscalaXYZBBox(
            fatorReducao,
            fatorReducao,
            1.0);

        // ## 12. Transformações Geométricas: rotação
        // Gira no eixo Z em relação ao centro da BBox, sem alterar os vértices.
        if (KeyboardState.IsKeyPressed(Keys.D3) ||
            KeyboardState.IsKeyPressed(Keys.KeyPad3))
          objetoSelecionado.MatrizRotacaoZBBox(passoRotacaoGraus);

        if (KeyboardState.IsKeyPressed(Keys.D4) ||
            KeyboardState.IsKeyPressed(Keys.KeyPad4))
          objetoSelecionado.MatrizRotacaoZBBox(-passoRotacaoGraus);
      }

      // ## 9. Interação: BBox
      // Primeiro testa a BBox e, se o clique estiver nela, aplica Scan Line.
      if (MouseState.IsButtonPressed(MouseButton.Left) && objetoNovo == null)
      {
        objetoSelecionado = null;
        mundo.ScanLine(MouseNoSRU(), ref objetoSelecionado);
      }
    }

    private Ponto4D MouseNoSRU()
    {
      return Utilitario.NDC_TelaSRU(
        FramebufferSize.X,
        FramebufferSize.Y,
        new Ponto4D(MousePosition.X, MousePosition.Y));
    }

    private void AdicionarVertice(Ponto4D ponto)
    {
      if (objetoNovo != null)
      {
        objetoNovo.PontosAdicionar(ponto);
        return;
      }

      pontosNovoPoligono.Add(ponto);
      if (pontosNovoPoligono.Count == 2)
      {
        objetoNovo = new Poligono(
          mundo,
          ref rotuloAtual,
          new List<Ponto4D>(pontosNovoPoligono));
        pontosNovoPoligono.Clear();
      }
    }

    private void FinalizarPoligono()
    {
      if (objetoNovo != null)
      {
        objetoNovo.Fechar();
        objetoSelecionado = objetoNovo;
        objetoNovo = null;
      }
      else
      {
        // Um único ponto não forma um objeto gráfico válido.
        pontosNovoPoligono.Clear();
      }
    }

    private void RemoverPoligonoSelecionado()
    {
      if (objetoSelecionado == null)
        return;

      objetoSelecionado.ObjetoRemover();
      objetoSelecionado = null;
    }

    private void MoverVerticeMaisProximo()
    {
      if (objetoSelecionado == null || objetoSelecionado.PontosListaTamanho < 2)
        return;

      Ponto4D pontoNoObjeto = objetoSelecionado.MatrizGlobalInversa(MouseNoSRU());
      objetoSelecionado.PontoMaisPerto(pontoNoObjeto, false);
    }

    private void RemoverVerticeMaisProximo()
    {
      // Mantém pelo menos dois vértices para o polígono continuar existindo.
      if (objetoSelecionado is not Poligono poligono || poligono.PontosListaTamanho <= 2)
        return;

      Ponto4D pontoNoObjeto = poligono.MatrizGlobalInversa(MouseNoSRU());
      // A remoção atualiza as coordenadas e o buffer, sem alterar a matriz do objeto.
      poligono.PontoMaisPerto(pontoNoObjeto, true);
    }

    private void AlternarPoligonoAbertoFechado()
    {
      if (objetoSelecionado is Poligono poligono)
        poligono.AlternarAbertoFechado();
    }

    private void AtribuirCorPoligonoSelecionado(Vector3 cor)
    {
      if (objetoSelecionado is Poligono poligono)
        poligono.AtribuirCor(cor);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();
      base.OnUnload();
    }
  }
}
