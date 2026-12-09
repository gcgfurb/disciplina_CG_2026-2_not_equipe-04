using System;

namespace CG_Biblioteca
{
  /// <summary>
  /// Classe com funções matemáticas.
  /// </summary>
  public abstract class Matematica
  {
    /// <summary>
    /// Função para calcular um ponto sobre o perímetro de um círculo informando um ângulo e raio.
    /// </summary>
    /// <param name="angulo"></param>
    /// <param name="raio"></param>
    /// <returns></returns>
    public static Ponto4D GerarPtosCirculo(double angulo, double raio)
    {
      Ponto4D pto = new()
      {
        X = raio * Math.Cos(Math.PI * angulo / 180.0),
        Y = raio * Math.Sin(Math.PI * angulo / 180.0),
        Z = 0
      };
      return pto;
    }

    public static double GerarPtosCirculoSimetrico(double raio)
    {
      return raio * Math.Cos(Math.PI * 45 / 180.0);
    }

    public static Ponto4D InterpolarRetaPonto(Ponto4D ptoA, Ponto4D ptoB, double t)
    {
      Ponto4D pto = new()
      {
        X = InterpolarRetaValor(ptoA.X, ptoB.X, t),
        Y = InterpolarRetaValor(ptoA.Y, ptoB.Y, t)
      };
      return pto;
    }

    public static bool Dentro(BBox bBox, Ponto4D pto, double margemX = 0, double margemY = 0)
    {
      return pto.X >= bBox.ObterMenorX - margemX && pto.X <= bBox.ObterMaiorX + margemX &&
             pto.Y >= bBox.ObterMenorY - margemY && pto.Y <= bBox.ObterMaiorY + margemY &&
             pto.Z >= bBox.ObterMenorZ && pto.Z <= bBox.ObterMaiorZ;
    }

    // Distância Euclidiana sem a Raiz
    public static double DistanciaQuadrado(Ponto4D ptoA, Ponto4D ptoB)
    {
      return (
        Math.Pow(ptoB.X - ptoA.X, 2) +
          Math.Pow(ptoB.Y - ptoA.Y, 2)
      );
    }

    // Distância Euclidiana
    public static double Distancia(Ponto4D ptoA, Ponto4D ptoB)
    {
      return (
        Math.Sqrt(DistanciaQuadrado(ptoA, ptoB))
      );
    }

    public static double ScanLineInterseccao(double yi, double y1, double y2)
    {
      if (Math.Abs(y2 - y1) < 1e-12)
      {
        return double.NaN;
      }
      return (yi - y1) / (y2 - y1);
    }

    public static double InterpolarRetaValor(double valor1, double valor2, double ti)
    {
      return valor1 + (valor2 - valor1) * ti;
    }

    public static bool PontoSobreSegmento(Ponto4D ponto, Ponto4D inicio, Ponto4D fim,
      double margemX = 1e-9, double margemY = 1e-9)
    {
      // Mede a distância ao segmento em unidades da margem em cada eixo.
      double x = (ponto.X - inicio.X) / margemX;
      double y = (ponto.Y - inicio.Y) / margemY;
      double dx = (fim.X - inicio.X) / margemX;
      double dy = (fim.Y - inicio.Y) / margemY;
      double comprimentoQuadrado = dx * dx + dy * dy;
      double t = comprimentoQuadrado > 0
        ? Math.Clamp((x * dx + y * dy) / comprimentoQuadrado, 0, 1)
        : 0;
      double distanciaX = x - t * dx;
      double distanciaY = y - t * dy;
      return distanciaX * distanciaX + distanciaY * distanciaY <= 1;
    }

    public static bool ScanLine(Ponto4D ptoClique, Ponto4D ptoIni, Ponto4D ptoFim)
    {
      // O intervalo semiaberto evita contar duas vezes um vértice compartilhado.
      if ((ptoIni.Y > ptoClique.Y) == (ptoFim.Y > ptoClique.Y))
        return false;

      double ti = ScanLineInterseccao(ptoClique.Y, ptoIni.Y, ptoFim.Y);
      return InterpolarRetaValor(ptoIni.X, ptoFim.X, ti) > ptoClique.X;
    }

  }
}
