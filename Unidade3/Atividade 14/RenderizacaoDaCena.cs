using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;

namespace gcgcg
{
  public partial class Mundo
  {
    private readonly Transformacao4D matrizGrafo = new();

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit);
      matrizGrafo.AtribuirIdentidade();
      // Objeto.Desenhar acumula a transformação do pai antes de desenhar cada filho.
      mundo.Desenhar(matrizGrafo, objetoSelecionado);
      SwapBuffers();
    }
  }
}
