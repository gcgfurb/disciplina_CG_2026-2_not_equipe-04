/*
 * Atividade 2 - Primitivas Geométricas
 * Baseado no projeto CG_N2_Exemplo fornecido na disciplina.
 */
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo = null;
    private char rotuloAtual = '?';
    private Objeto objetoPrimitiva = null;
    private readonly Transformacao4D matrizGrafo = new();

    // A barra de espaço percorre as primitivas na ordem solicitada no enunciado.
    private readonly PrimitiveType[] primitivas =
    [
      PrimitiveType.Points,
      PrimitiveType.Lines,
      PrimitiveType.LineLoop,
      PrimitiveType.LineStrip,
      PrimitiveType.Triangles,
      PrimitiveType.TriangleStrip,
      PrimitiveType.TriangleFan
    ];
    private int indicePrimitiva = 0;

#if CG_Gizmo
    private readonly float[] sruEixos =
    [
      0.0f, 0.0f, 0.0f,  0.5f, 0.0f, 0.0f,
      0.0f, 0.0f, 0.0f,  0.0f, 0.5f, 0.0f,
      0.0f, 0.0f, 0.0f,  0.0f, 0.0f, 0.5f
    ];
    private int vertexBufferObjectSruEixos;
    private int vertexArrayObjectSruEixos;
#endif

    private Shader shaderVermelha;
    private Shader shaderVerde;
    private Shader shaderAzul;
    private Shader shaderCiano;

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual);
    }

    protected override void OnLoad()
    {
      base.OnLoad();
      Utilitario.Diretivas();

      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);

      shaderVermelha = new Shader("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
      shaderVerde = new Shader("Shaders/shader.vert", "Shaders/shaderVerde.frag");
      shaderAzul = new Shader("Shaders/shader.vert", "Shaders/shaderAzul.frag");
      shaderCiano = new Shader("Shaders/shader.vert", "Shaders/shaderCiano.frag");

#if CG_Gizmo
      vertexBufferObjectSruEixos = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObjectSruEixos);
      GL.BufferData(BufferTarget.ArrayBuffer, sruEixos.Length * sizeof(float), sruEixos, BufferUsageHint.StaticDraw);
      vertexArrayObjectSruEixos = GL.GenVertexArray();
      GL.BindVertexArray(vertexArrayObjectSruEixos);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);
#endif

      // Quatro vértices de um retângulo. Cada primitiva interpreta esta mesma
      // lista de vértices de uma maneira diferente.
      objetoPrimitiva = new Retangulo(
        mundo,
        ref rotuloAtual,
        new Ponto4D(-0.5, -0.5),
        new Ponto4D(0.5, 0.5))
      {
        PrimitivaTipo = primitivas[indicePrimitiva],
        PrimitivaTamanho = 10
      };

      AtualizarTitulo();
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);
      GL.Clear(ClearBufferMask.ColorBufferBit);

      matrizGrafo.AtribuirIdentidade();
      mundo.Desenhar(matrizGrafo, (Objeto)null);

#if CG_Gizmo
      DesenharEixosSru();
#endif
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);
      var teclado = KeyboardState;

      if (teclado.IsKeyPressed(Keys.Escape))
        Close();

      if (teclado.IsKeyPressed(Keys.Space))
      {
        indicePrimitiva = (indicePrimitiva + 1) % primitivas.Length;
        objetoPrimitiva.PrimitivaTipo = primitivas[indicePrimitiva];
        objetoPrimitiva.PrimitivaTamanho = primitivas[indicePrimitiva] == PrimitiveType.Points ? 10 : 1;
        AtualizarTitulo();
        Console.WriteLine($"Primitiva atual: {primitivas[indicePrimitiva]}");
      }
    }

    private void AtualizarTitulo()
    {
      Title = $"CG_N2_2 - Primitivas Geométricas: {primitivas[indicePrimitiva]} (Espaço para alternar)";
    }

#if CG_Gizmo
    private void DesenharEixosSru()
    {
      var transform = Matrix4.Identity;
      GL.BindVertexArray(vertexArrayObjectSruEixos);

      shaderVermelha.SetMatrix4("transform", transform);
      shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);

      shaderVerde.SetMatrix4("transform", transform);
      shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);

      shaderAzul.SetMatrix4("transform", transform);
      shaderAzul.Use();
      GL.DrawArrays(PrimitiveType.Lines, 4, 2);
    }
#endif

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

#if CG_Gizmo
      GL.DeleteBuffer(vertexBufferObjectSruEixos);
      GL.DeleteVertexArray(vertexArrayObjectSruEixos);
#endif
      GL.DeleteProgram(shaderVermelha.Handle);
      GL.DeleteProgram(shaderVerde.Handle);
      GL.DeleteProgram(shaderAzul.Handle);
      GL.DeleteProgram(shaderCiano.Handle);
      base.OnUnload();
    }
  }
}
