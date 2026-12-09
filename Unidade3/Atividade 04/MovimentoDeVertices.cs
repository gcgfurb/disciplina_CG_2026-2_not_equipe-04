using CG_Biblioteca;

namespace gcgcg
{
  public partial class Mundo
  {
    private void MoverVerticeMaisProximo()
    {
      if (objetoSelecionado == null || objetoSelecionado.PontosListaTamanho < 2)
        return;

      Ponto4D pontoNoObjeto = objetoSelecionado.MatrizGlobalInversa(MouseNoSRU());
      objetoSelecionado.PontoMaisPerto(pontoNoObjeto, false);
    }
  }
}
