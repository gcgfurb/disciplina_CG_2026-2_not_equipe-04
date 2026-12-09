namespace gcgcg
{
  public partial class Mundo
  {
    private void RemoverPoligonoSelecionado()
    {
      if (objetoSelecionado == null)
        return;

      objetoSelecionado.ObjetoRemover();
      objetoSelecionado = null;
    }
  }
}
