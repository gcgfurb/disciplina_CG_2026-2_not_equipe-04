using CG_Biblioteca;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  internal partial class Poligono
  {
    private readonly Shader shaderCor;

    public void AtribuirCor(Vector3 cor)
    {
      shaderCor.SetVector3("cor", cor);
    }
  }

  public partial class Mundo
  {
    private void AtualizarCorPoligonoSelecionado()
    {
      if (KeyboardState.IsKeyPressed(Keys.R))
        AtribuirCorPoligonoSelecionado(Vector3.UnitX);

      if (KeyboardState.IsKeyPressed(Keys.G))
        AtribuirCorPoligonoSelecionado(Vector3.UnitY);

      if (KeyboardState.IsKeyPressed(Keys.B))
        AtribuirCorPoligonoSelecionado(Vector3.UnitZ);
    }

    private void AtribuirCorPoligonoSelecionado(Vector3 cor)
    {
      if (objetoSelecionado is Poligono poligono)
        poligono.AtribuirCor(cor);
    }
  }
}
