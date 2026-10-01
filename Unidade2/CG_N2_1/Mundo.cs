using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo = null;
    private char rotuloAtual = '?';
    private Objeto objetoSelecionado = null;
    private readonly Transformacao4D matrizGrafo = new();

    private readonly float[] sruEixos =
    [
      0.0f, 0.0f, 0.0f,  0.5f, 0.0f, 0.0f,
      0.0f, 0.0f, 0.0f,  0.0f, 0.5f, 0.0f
    ];

    private int vertexBufferObjectSruEixos;
    private int vertexArrayObjectSruEixos;

    private Shader shaderVermelha;
    private Shader shaderVerde;
    private Shader shaderAmarela;

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual);
    }

    protected override void OnLoad()
    {
      base.OnLoad();

      GL.ClearColor(0.08f, 0.10f, 0.16f, 1.0f);

      shaderVermelha = new Shader("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
      shaderVerde = new Shader("Shaders/shader.vert", "Shaders/shaderVerde.frag");
      shaderAmarela = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");

      ConfigurarEixosSru();

      _ = new Circulo(mundo, ref rotuloAtual, 0.5)
      {
        ShaderObjeto = shaderAmarela
      };
    }

    private void ConfigurarEixosSru()
    {
      vertexBufferObjectSruEixos = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObjectSruEixos);
      GL.BufferData(
        BufferTarget.ArrayBuffer,
        sruEixos.Length * sizeof(float),
        sruEixos,
        BufferUsageHint.StaticDraw);

      vertexArrayObjectSruEixos = GL.GenVertexArray();
      GL.BindVertexArray(vertexArrayObjectSruEixos);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit);

      matrizGrafo.AtribuirIdentidade();
      mundo.Desenhar(matrizGrafo, objetoSelecionado);
      DesenharEixosSru();

      SwapBuffers();
    }

    private void DesenharEixosSru()
    {
      Matrix4 transformacao = Matrix4.Identity;
      GL.BindVertexArray(vertexArrayObjectSruEixos);

      shaderVermelha.SetMatrix4("transform", transformacao);
      shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);

      shaderVerde.SetMatrix4("transform", transformacao);
      shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();

      GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
      GL.BindVertexArray(0);
      GL.UseProgram(0);

      GL.DeleteBuffer(vertexBufferObjectSruEixos);
      GL.DeleteVertexArray(vertexArrayObjectSruEixos);
      GL.DeleteProgram(shaderVermelha.Handle);
      GL.DeleteProgram(shaderVerde.Handle);
      GL.DeleteProgram(shaderAmarela.Handle);

      base.OnUnload();
    }
  }
}
