using CG_Biblioteca;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  public partial class Mundo
  {
    private void AtualizarRotacao(Objeto objeto)
    {
      const double passo = 5.0;

      if (KeyboardState.IsKeyPressed(Keys.D3) || KeyboardState.IsKeyPressed(Keys.KeyPad3))
        objeto.MatrizRotacaoZBBox(passo);

      if (KeyboardState.IsKeyPressed(Keys.D4) || KeyboardState.IsKeyPressed(Keys.KeyPad4))
        objeto.MatrizRotacaoZBBox(-passo);
    }
  }
}
