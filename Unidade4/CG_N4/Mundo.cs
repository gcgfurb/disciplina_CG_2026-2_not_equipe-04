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
    private Objeto _pivoOrbita;
    private Cubo _cuboMenor;
    private Camera _camera;
    private Shader _shaderTextura;
    private Texture _texturaEquipe;
    private Texture _texturaEspecular;

    // Modos de iluminação: 0 = desligada; 1 a 6 conforme o enunciado.
    private int _modoIluminacao = 0;

    // Órbita: velocidade angular em graus por segundo.
    private const float VelocidadeOrbita = 45.0f;

    // Câmera orbital controlada pelo arrasto do mouse.
    private const float SensibilidadeMouse = 0.25f;
    private float _distanciaCamera;
    private bool _arrastandoCamera;
    private Vector2 _ultimaPosicaoMouse;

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
      _shaderTextura.SetInt("mapaEspecular", 1);

      _texturaEquipe = Texture.LoadFromFile("Imagens/equipe.png");
      _texturaEspecular = Texture.LoadFromFile("Imagens/equipe_specular.png");

      char rotulo = '?';
      _mundo = new Objeto(null, ref rotulo);

      // Cubo maior: permanece fixo na origem do SRU.
      var cuboMaior = new Cubo(_mundo, ref rotulo);
      cuboMaior.ShaderObjeto = _shaderTextura;

      // Objeto-pivô sem geometria. A rotação dele movimenta o cubo
      // menor ao redor da origem, mantendo o cubo maior parado.
      _pivoOrbita = new Objeto(_mundo, ref rotulo);

      _cuboMenor = new Cubo(_pivoOrbita, ref rotulo);
      _cuboMenor.ShaderObjeto = _shaderTextura;
      _cuboMenor.MatrizEscalaXYZ(0.35, 0.35, 0.35);
      _cuboMenor.MatrizTranslacaoXYZ(2.65, 0, 0);

      var posicao = new Vector3(2.8f, 2.2f, 5.8f);
      _distanciaCamera = posicao.Length();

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

      // Mantém a câmera apontada para a origem após redimensionar.
      AtualizarPosicaoCamera();
    }

    // Recalcula a posição da câmera a partir dos ângulos de órbita.
    // A direção frontal da Camera aponta para a origem (0,0,0).
    private void AtualizarPosicaoCamera()
    {
      float yaw = MathHelper.DegreesToRadians(_camera.Yaw);
      float pitch = MathHelper.DegreesToRadians(_camera.Pitch);

      var direcao = new Vector3(
        MathF.Cos(pitch) * MathF.Cos(yaw),
        MathF.Sin(pitch),
        MathF.Cos(pitch) * MathF.Sin(yaw)
      );

      _camera.Position = -direcao * _distanciaCamera;
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

      // Texturas: imagem da equipe (difusa) e mapa especular.
      _texturaEquipe.Use(TextureUnit.Texture0);
      _texturaEspecular.Use(TextureUnit.Texture1);

      // Os uniforms permanecem ativos durante o desenho dos dois cubos.
      ConfigurarIluminacao();

      _mundo.Desenhar(identidade, _camera);

      SwapBuffers();
    }

    // Envia ao shader o modo selecionado e os parâmetros da cena.
    // A iluminação é calculada nos shaders (pipeline moderno OpenGL 3.3).
    private void ConfigurarIluminacao()
    {
      _shaderTextura.Use();

      int programa = _shaderTextura.Handle;

      GL.Uniform1(GL.GetUniformLocation(programa, "modoIluminacao"), _modoIluminacao);

      // A posição da câmera também é usada como posição do holofote (modo 5).
      var cameraPos = _camera.Position;
      GL.Uniform3(GL.GetUniformLocation(programa, "posicaoCamera"),
        cameraPos.X, cameraPos.Y, cameraPos.Z);

      // Luz direcional comum aos modos 2, 3 e 6.
      GL.Uniform3(GL.GetUniformLocation(programa, "direcaoLuz"),
        -0.4f, -1.0f, -0.3f);

      GL.Uniform3(GL.GetUniformLocation(programa, "posicaoLuz"),
        2.0f, 3.0f, 3.0f);

      GL.Uniform3(GL.GetUniformLocation(programa, "corLuz"),
        1.0f, 1.0f, 1.0f);

      // Direção do holofote: acompanha a direção frontal da câmera.
      var frente = _camera.Front;
      GL.Uniform3(GL.GetUniformLocation(programa, "direcaoSpot"),
        frente.X, frente.Y, frente.Z);

      GL.Uniform1(GL.GetUniformLocation(programa, "corteInterno"),
        MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
      GL.Uniform1(GL.GetUniformLocation(programa, "corteExterno"),
        MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);

      if (KeyboardState.IsKeyPressed(Keys.Escape))
        Close();

      // Alternância dos modos de iluminação solicitados na atividade.
      if (KeyboardState.IsKeyPressed(Keys.D0)) _modoIluminacao = 0;
      if (KeyboardState.IsKeyPressed(Keys.D1)) _modoIluminacao = 1;
      if (KeyboardState.IsKeyPressed(Keys.D2)) _modoIluminacao = 2;
      if (KeyboardState.IsKeyPressed(Keys.D3)) _modoIluminacao = 3;
      if (KeyboardState.IsKeyPressed(Keys.D4)) _modoIluminacao = 4;
      if (KeyboardState.IsKeyPressed(Keys.D5)) _modoIluminacao = 5;
      if (KeyboardState.IsKeyPressed(Keys.D6)) _modoIluminacao = 6;

      // Rotaciona o pivô no sentido anti-horário em torno do eixo Z.
      // O cubo menor é filho do pivô; por isso acompanha a rotação.
      float anguloOrbita = VelocidadeOrbita * (float)e.Time;
      _pivoOrbita.MatrizRotacao(anguloOrbita);

      // Inicia o arrasto e guarda a posição inicial do cursor.
      if (MouseState.IsButtonPressed(MouseButton.Left))
      {
        _arrastandoCamera = true;
        _ultimaPosicaoMouse = MousePosition;
      }

      if (MouseState.IsButtonReleased(MouseButton.Left))
        _arrastandoCamera = false;

      // Enquanto o botão esquerdo estiver pressionado, altera
      // yaw e pitch para orbitar a câmera ao redor da origem.
      if (_arrastandoCamera && MouseState.IsButtonDown(MouseButton.Left))
      {
        Vector2 deslocamento = MousePosition - _ultimaPosicaoMouse;
        _ultimaPosicaoMouse = MousePosition;

        _camera.Yaw += deslocamento.X * SensibilidadeMouse;
        _camera.Pitch -= deslocamento.Y * SensibilidadeMouse;

        AtualizarPosicaoCamera();
      }
    }

    protected override void OnUnload()
    {
      _mundo?.OnUnload();

      if (_texturaEquipe != null)
        GL.DeleteTexture(_texturaEquipe.Handle);

      if (_texturaEspecular != null)
        GL.DeleteTexture(_texturaEspecular.Handle);

      if (_shaderTextura != null)
        GL.DeleteProgram(_shaderTextura.Handle);

      base.OnUnload();
    }
  }
}
