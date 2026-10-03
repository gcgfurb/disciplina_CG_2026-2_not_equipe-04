using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal class SrPalito : Objeto
  {
    private double angulo = 45;
    private double raio = 0.5;
    private readonly Ponto4D ptoPe = new(0, 0);      
    private readonly Ponto4D ptoCabeca = new(0, 0);  

    public SrPalito(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Lines;   
      PrimitivaTamanho = 1;

      base.PontosAdicionar(ptoPe);
      base.PontosAdicionar(ptoCabeca);
      Atualizar();
    }

    public void Atualizar()
    {
      Ponto4D deslocamento = Matematica.GerarPtosCirculo(angulo, raio);
      ptoCabeca.X = ptoPe.X + deslocamento.X;
      ptoCabeca.Y = ptoPe.Y + deslocamento.Y;

      base.ObjetoAtualizar();   
    }

    public void AtualizarPe(double peInc)
    {
      ptoPe.X += peInc;         
      Atualizar();
    }

    public void AtualizarRaio(double raioInc)
    {
      raio += raioInc;
      if (raio < 0.05) raio = 0.05;   
      Atualizar();
    }

    public void AtualizarAngulo(double anguloInc)
    {
      angulo += anguloInc;
      Atualizar();
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto SrPalito _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += "angulo: " + angulo + " | raio: " + raio + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif
  }
}