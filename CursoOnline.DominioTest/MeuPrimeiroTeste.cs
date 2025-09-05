using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoOnline.DominioTest
{
    public class MeuPrimeiroTeste
    {
        [Fact(DisplayName = "Teste")]
        public void Teste()
        {
            // Arrange - cenário
            var esperado = 3;
            // Act - ação
            var atual = 1 + 2;
            // Assert - verificação
            Assert.Equal(esperado, atual);
        }
    }
}
