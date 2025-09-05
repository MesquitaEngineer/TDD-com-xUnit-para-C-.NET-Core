using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoOnline.DominioTest.Cursos
{
    public class CursoTest
    {
        [Fact]
        public void DeveCriarCurso()
        {
            var curso = new Curso(Nome: "Curso de Teste", Descricao:"C# e .NET", CargaHoraria:10, Valor:200);
            Assert.Equal("Curso de Teste", curso.Nome); 
            Assert.Equal("C# e .NET", curso.Descricao); 
            Assert.Equal(10, curso.CargaHoraria);
            Assert.Equal(200, curso.Valor);

        }
    }

    public class Curso
    {
        public Curso(string Nome, string Descricao, int CargaHoraria, double Valor)
        {
            this.Nome = Nome;
            this.Descricao = Descricao;
            this.CargaHoraria = CargaHoraria;
            this.Valor = Valor;
        }

        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public int CargaHoraria { get; private set; }
        public double Valor { get; private set; }
    }
}
