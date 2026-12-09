using CG_Biblioteca;

namespace gcgcg
{
  public partial class Mundo
  {
    private Objeto paiObjetoNovo;

    private Ponto4D ConverterPontoParaPai(Ponto4D ponto)
    {
      // A seleção no primeiro clique define o pai até o desenho ser finalizado.
      paiObjetoNovo ??= objetoSelecionado ?? mundo;
      return paiObjetoNovo == mundo ? ponto : paiObjetoNovo.MatrizGlobalInversa(ponto);
    }
  }
}
