using CG_Biblioteca;

namespace gcgcg
{
  public partial class Mundo
  {
    private void RemoverVerticeMaisProximo()
    {
      if (objetoSelecionado is not Poligono poligono || poligono.PontosListaTamanho <= 2)
        return;

      Ponto4D pontoNoObjeto = poligono.MatrizGlobalInversa(MouseNoSRU());
      poligono.PontoMaisPerto(pontoNoObjeto, true);
    }
  }
}
