using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal class Circulo : Objeto
  {
    private const int QuantidadePontos = 72;
    private const double PassoAngularGraus = 360.0 / QuantidadePontos;
    private readonly double raio;

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio)
      : this(_paiRef, ref _rotulo, _raio, new Ponto4D())
    {
    }

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio, Ponto4D ptoDeslocamento)
      : base(_paiRef, ref _rotulo)
    {
      raio = _raio;
      PrimitivaTipo = PrimitiveType.Points;
      PrimitivaTamanho = 5;

      Atualizar(ptoDeslocamento);
    }

    public void Atualizar(Ponto4D ptoDeslocamento)
    {
      pontosLista.Clear();

      for (int indice = 0; indice < QuantidadePontos; indice++)
      {
        double angulo = indice * PassoAngularGraus;
        Ponto4D pontoNoPerimetro = Matematica.GerarPtosCirculo(angulo, raio);
        pontosLista.Add(pontoNoPerimetro + ptoDeslocamento);
      }

      base.ObjetoAtualizar();
    }

#if CG_DEBUG
    public override string ToString()
    {
      string retorno = "__ Objeto Circulo _ Tipo: " + PrimitivaTipo
        + " _ Tamanho: " + PrimitivaTamanho
        + " _ Raio: " + raio
        + " _ Pontos: " + PontosListaTamanho + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif
  }
}