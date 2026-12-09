using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  public partial class Mundo : GameWindow
  {
    private static Objeto mundo;
    private char rotuloAtual = '?';
    private Objeto objetoSelecionado;

    public Mundo(GameWindowSettings configuracaoJogo, NativeWindowSettings configuracaoJanela)
      : base(configuracaoJogo, configuracaoJanela)
    {
      mundo ??= new Objeto(null, ref rotuloAtual);
    }

    protected override void OnLoad()
    {
      base.OnLoad();
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);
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

      AtualizarCorPoligonoSelecionado();

      if (KeyboardState.IsKeyDown(Keys.V))
        MoverVerticeMaisProximo();

      if (objetoSelecionado != null)
      {
        AtualizarTranslacao(objetoSelecionado);
        AtualizarEscala(objetoSelecionado);
        AtualizarRotacao(objetoSelecionado);
      }

      AtualizarSelecao();
    }

    private Ponto4D MouseNoSRU()
    {
      return Utilitario.NDC_TelaSRU(
        ClientSize.X,
        ClientSize.Y,
        new Ponto4D(MousePosition.X, MousePosition.Y));
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
      base.OnFramebufferResize(e);
      GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();
      base.OnUnload();
    }
  }
}
