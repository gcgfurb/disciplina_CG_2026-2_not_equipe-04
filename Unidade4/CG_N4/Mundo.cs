using System;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  internal sealed class Mundo(GameWindowSettings configuracao, NativeWindowSettings janela)
    : GameWindow(configuracao, janela)
  {
    private readonly Transformacao4D identidade = new();
    private Objeto _mundo;
    private Camera _camera;
    private Shader _shaderTextura;
    private Texture _texturaEquipe;

    protected override void OnLoad()
    {
      base.OnLoad();

      GL.ClearColor(0.055f, 0.063f, 0.085f, 1f);
      GL.Enable(EnableCap.DepthTest);
      GL.Enable(EnableCap.CullFace);
      GL.CullFace(TriangleFace.Back);
      GL.FrontFace(FrontFaceDirection.Ccw);

      _shaderTextura = new Shader("Shaders/shader.vert", "Shaders/shaderTextura.frag");
      _shaderTextura.SetInt("texturaEquipe", 0);
      _texturaEquipe = Texture.LoadFromFile("Imagens/equipe.png");

      char rotulo = '?';
      _mundo = new Objeto(null, ref rotulo);
      var cuboMaior = new Cubo(_mundo, ref rotulo);
      cuboMaior.ShaderObjeto = _shaderTextura;

      var cuboMenor = new Cubo(_mundo, ref rotulo);
      cuboMenor.MatrizEscalaXYZ(0.35, 0.35, 0.35);
      cuboMenor.MatrizTranslacaoXYZ(2.65, 0, 0);

      var posicao = new Vector3(2.8f, 2.2f, 5.8f);
      var direcao = Vector3.Normalize(-posicao);
      _camera = new Camera(posicao, 1f)
      {
        Yaw = MathHelper.RadiansToDegrees(MathF.Atan2(direcao.Z, direcao.X)),
        Pitch = MathHelper.RadiansToDegrees(MathF.Asin(direcao.Y)),
        Fov = 45f
      };

      AtualizarViewport(FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
      base.OnFramebufferResize(e);
      if (_camera != null)
        AtualizarViewport(e.Width, e.Height);
    }

    private void AtualizarViewport(int largura, int altura)
    {
      if (largura <= 0 || altura <= 0)
        return;

      GL.Viewport(0, 0, largura, altura);
      _camera = new Camera(_camera.Position, largura / (float)altura)
      {
        Yaw = _camera.Yaw,
        Pitch = _camera.Pitch,
        Fov = _camera.Fov
      };
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);
      GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
      _texturaEquipe.Use(TextureUnit.Texture0);
      _mundo.Desenhar(identidade, _camera);
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);
      if (KeyboardState.IsKeyPressed(Keys.Escape))
        Close();
    }

    protected override void OnUnload()
    {
      _mundo?.OnUnload();
      if (_texturaEquipe != null)
        GL.DeleteTexture(_texturaEquipe.Handle);
      if (_shaderTextura != null)
        GL.DeleteProgram(_shaderTextura.Handle);
      base.OnUnload();
    }
  }
}
