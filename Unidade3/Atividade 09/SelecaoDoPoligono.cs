using OpenTK.Windowing.GraphicsLibraryFramework;

namespace gcgcg
{
  public partial class Mundo
  {
    private void AtualizarSelecao()
    {
      if (MouseState.IsButtonPressed(MouseButton.Left) && objetoNovo == null)
      {
        objetoSelecionado = null;
        const double margemEmPixels = 2;
        mundo.ScanLine(MouseNoSRU(), ref objetoSelecionado,
          2 * margemEmPixels / ClientSize.X, 2 * margemEmPixels / ClientSize.Y);
      }
    }
  }
}
