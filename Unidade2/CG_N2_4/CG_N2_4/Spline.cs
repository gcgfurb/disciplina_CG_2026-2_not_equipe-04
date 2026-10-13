using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Spline : Objeto
  {
    private const int QuantidadeAmostrasInicial = 10;
    private const int QuantidadeAmostrasMinima = 2;
    private const int QuantidadeAmostrasMaxima = 1000;
    private const double PassoMovimento = 0.02;

    private readonly List<Ponto4D> pontosControle = [];
    private readonly List<Ponto> marcadoresControle = [];
    private readonly List<SegReta> poliedroControle = [];
    private readonly Shader shaderPontoSelecionado;
    private readonly Shader shaderPontoNormal;
    private int pontoSelecionado;
    private int quantidadeAmostras = QuantidadeAmostrasInicial;

    public Spline(
      Objeto pai,
      ref char rotulo,
      Shader shaderSpline,
      Shader shaderPoliedro,
      Shader shaderSelecionado,
      Shader shaderPonto)
      : base(pai, ref rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineStrip;
      PrimitivaTamanho = 2;
      ShaderObjeto = shaderSpline;
      shaderPontoSelecionado = shaderSelecionado;
      shaderPontoNormal = shaderPonto;

      pontosControle.AddRange(
      [
        new Ponto4D(-0.75, -0.55),
        new Ponto4D(-0.25, 0.65),
        new Ponto4D(0.25, -0.65),
        new Ponto4D(0.75, 0.55)
      ]);

      for (int i = 1; i < pontosControle.Count; i++)
      {
        poliedroControle.Add(new SegReta(
          this,
          ref rotulo,
          new Ponto4D(pontosControle[i - 1]),
          new Ponto4D(pontosControle[i]))
        {
          ShaderObjeto = shaderPoliedro
        });
      }

      for (int i = 0; i < pontosControle.Count; i++)
      {
        marcadoresControle.Add(new Ponto(this, ref rotulo, new Ponto4D(pontosControle[i]))
        {
          PrimitivaTamanho = 12,
          ShaderObjeto = shaderPontoNormal
        });
      }

      SelecionarPonto(0);
      Atualizar();
    }

    public void SelecionarProximoPonto()
    {
      SelecionarPonto((pontoSelecionado + 1) % pontosControle.Count);
    }

    public void MoverPontoSelecionado(double deslocamentoX, double deslocamentoY)
    {
      Ponto4D atual = pontosControle[pontoSelecionado];
      Ponto4D atualizado = new(atual.X + deslocamentoX, atual.Y + deslocamentoY, atual.Z);
      pontosControle[pontoSelecionado] = atualizado;
      marcadoresControle[pontoSelecionado].PontosAlterar(new Ponto4D(atualizado), 0);

      if (pontoSelecionado > 0)
        poliedroControle[pontoSelecionado - 1].PontosAlterar(new Ponto4D(atualizado), 1);
      if (pontoSelecionado < poliedroControle.Count)
        poliedroControle[pontoSelecionado].PontosAlterar(new Ponto4D(atualizado), 0);

      Atualizar();
    }

    public void AlterarQuantidadeAmostras(int incremento)
    {
      quantidadeAmostras = Math.Clamp(
        quantidadeAmostras + incremento,
        QuantidadeAmostrasMinima,
        QuantidadeAmostrasMaxima);
      Atualizar();
    }

    public void Atualizar()
    {
      pontosLista.Clear();
      for (int i = 0; i < quantidadeAmostras; i++)
      {
        double t = (double)i / (quantidadeAmostras - 1);
        pontosLista.Add(CalcularBezier(t));
      }
      ObjetoAtualizar();
    }

    private void SelecionarPonto(int indice)
    {
      pontoSelecionado = indice;
      for (int i = 0; i < marcadoresControle.Count; i++)
      {
        marcadoresControle[i].ShaderObjeto = i == pontoSelecionado
          ? shaderPontoSelecionado
          : shaderPontoNormal;
      }
    }

    private Ponto4D CalcularBezier(double t)
    {
      int grau = pontosControle.Count - 1;
      double x = 0;
      double y = 0;

      for (int i = 0; i <= grau; i++)
      {
        double peso = CoeficienteBinomial(grau, i)
          * Math.Pow(1 - t, grau - i)
          * Math.Pow(t, i);
        x += peso * pontosControle[i].X;
        y += peso * pontosControle[i].Y;
      }

      return new Ponto4D(x, y);
    }

    private static double CoeficienteBinomial(int n, int k)
    {
      double resultado = 1;
      for (int i = 1; i <= k; i++)
        resultado = resultado * (n - (k - i)) / i;
      return resultado;
    }
  }
}
