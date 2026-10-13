using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System;

namespace gcgcg
{
  internal class Joystick : Objeto
  {
    private readonly Ponto4D centroMaior;
    private readonly double raioMaior;
    private readonly double metadeBBoxInterna; 

    private Ponto4D centroMenor;
    private readonly Circulo circuloMenor;
    private readonly Ponto pontoCentroMenor;
    private readonly Retangulo bboxInterna;

    public Joystick(Objeto _paiRef, ref char _rotulo, Ponto4D _centro, double _raioMaior, double _raioMenor)
      : base(_paiRef, ref _rotulo)
    {
      centroMaior = new Ponto4D(_centro.X, _centro.Y);
      raioMaior = _raioMaior;
      metadeBBoxInterna = _raioMaior * Math.Sqrt(2) / 2;
      centroMenor = new Ponto4D(_centro.X, _centro.Y);

      Shader shaderAmarela = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");

      new Retangulo(this, ref _rotulo,
        new Ponto4D(_centro.X - _raioMaior, _centro.Y - _raioMaior),
        new Ponto4D(_centro.X + _raioMaior, _centro.Y + _raioMaior))
      {
        PrimitivaTipo = PrimitiveType.LineLoop,
        ShaderObjeto = shaderAmarela
      };

      new Circulo(this, ref _rotulo, _raioMaior, new Ponto4D(_centro.X, _centro.Y))
      {
        PrimitivaTipo = PrimitiveType.LineLoop
      };

      bboxInterna = new Retangulo(this, ref _rotulo,
        new Ponto4D(_centro.X - metadeBBoxInterna, _centro.Y - metadeBBoxInterna),
        new Ponto4D(_centro.X + metadeBBoxInterna, _centro.Y + metadeBBoxInterna))
      {
        PrimitivaTipo = PrimitiveType.LineLoop,
        PrimitivaTamanho = 10
      };

      circuloMenor = new Circulo(this, ref _rotulo, _raioMenor, new Ponto4D(centroMenor.X, centroMenor.Y))
      {
        PrimitivaTipo = PrimitiveType.LineLoop
      };

      pontoCentroMenor = new Ponto(this, ref _rotulo, new Ponto4D(centroMenor.X, centroMenor.Y))
      {
        PrimitivaTipo = PrimitiveType.Points,
        PrimitivaTamanho = 10
      };

      new Ponto(this, ref _rotulo, new Ponto4D(_centro.X, _centro.Y))
      {
        PrimitivaTipo = PrimitiveType.Points,
        PrimitivaTamanho = 10,
        ShaderObjeto = shaderAmarela
      };
    }

    public bool Mover(double dx, double dy)
    {
      double novoX = centroMenor.X + dx;
      double novoY = centroMenor.Y + dy;
      double relX = novoX - centroMaior.X;
      double relY = novoY - centroMaior.Y;

      bool dentroBBox = Math.Abs(relX) <= metadeBBoxInterna && Math.Abs(relY) <= metadeBBoxInterna;

      if (!dentroBBox)
      {
        double distanciaQuadrada = relX * relX + relY * relY;
        if (distanciaQuadrada > raioMaior * raioMaior)
          return false;
      }

      centroMenor = new Ponto4D(novoX, novoY);
      pontoCentroMenor.PontosAlterar(new Ponto4D(novoX, novoY), 0);
      pontoCentroMenor.ObjetoAtualizar();
      circuloMenor.Atualizar(new Ponto4D(novoX, novoY));

      bboxInterna.PrimitivaTipo = dentroBBox ? PrimitiveType.LineLoop : PrimitiveType.Points;

      return true;
    }
  }
}