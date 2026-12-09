using CG_Biblioteca;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  public partial class Mundo
  {
    private void AtualizarTranslacao(Objeto objeto)
    {
      const double passo = 0.05;

      if (KeyboardState.IsKeyPressed(Keys.Left))
        objeto.MatrizTranslacaoXYZ(-passo, 0, 0);

      if (KeyboardState.IsKeyPressed(Keys.Right))
        objeto.MatrizTranslacaoXYZ(passo, 0, 0);

      if (KeyboardState.IsKeyPressed(Keys.Up))
        objeto.MatrizTranslacaoXYZ(0, passo, 0);

      if (KeyboardState.IsKeyPressed(Keys.Down))
        objeto.MatrizTranslacaoXYZ(0, -passo, 0);
    }
  }
}
