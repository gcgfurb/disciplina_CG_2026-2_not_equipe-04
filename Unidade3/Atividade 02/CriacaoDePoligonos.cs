using System.Collections.Generic;
using CG_Biblioteca;

namespace gcgcg
{
  public partial class Mundo
  {
    private Poligono objetoNovo;
    private readonly List<Ponto4D> pontosNovoPoligono = [];

    private void AdicionarVertice(Ponto4D ponto)
    {
      Ponto4D pontoNoPai = ConverterPontoParaPai(ponto);
      if (objetoNovo != null)
      {
        objetoNovo.PontosAdicionar(pontoNoPai);
        return;
      }

      pontosNovoPoligono.Add(pontoNoPai);
      if (pontosNovoPoligono.Count == 2)
      {
        objetoNovo = new Poligono(
          paiObjetoNovo,
          ref rotuloAtual,
          new List<Ponto4D>(pontosNovoPoligono));
        pontosNovoPoligono.Clear();
      }
    }

    private void FinalizarPoligono()
    {
      if (objetoNovo != null)
      {
        objetoNovo.Fechar();
        objetoSelecionado = objetoNovo;
        objetoNovo = null;
      }

      pontosNovoPoligono.Clear();
      paiObjetoNovo = null;
    }
  }
}
