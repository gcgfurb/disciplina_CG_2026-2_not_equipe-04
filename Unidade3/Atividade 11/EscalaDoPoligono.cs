using CG_Biblioteca;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  public partial class Mundo
  {
    private void AtualizarEscala(Objeto objeto)
    {
      if (KeyboardState.IsKeyPressed(Keys.Home))
        objeto.MatrizEscalaXYZBBox(1.1, 1.1, 1.0);

      if (KeyboardState.IsKeyPressed(Keys.End))
        objeto.MatrizEscalaXYZBBox(0.9, 0.9, 1.0);
    }
  }
}
