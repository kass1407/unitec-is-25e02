using System;
using Xunit;
using Application;

namespace Application.UnitTest
{
    public class Figura253E02Test
    {
        //Fórmula: P = 2b + 2a
        [Theory]
        [InlineData(3, 4, 14)]
        [InlineData(5, 6, 22)]
        [InlineData(7, 2, 18)]
        [InlineData(8, 3, 22)]
        [InlineData(10, 5, 30)]
        [InlineData(6, 6, 24)]
        [InlineData(9, 1, 20)]
        [InlineData(4, 4, 16)]
        [InlineData(2, 2, 8)]
        [InlineData(1, 1, 4)]
        public void TestPerimetro(double baseRect, double altura, double perimetro)
        {
            double resultado = Figura253E02.Perimetro(baseRect, altura);
            Assert.Equal(resultado, perimetro);
        }
        //Fórmula: A = a × b
        [Theory]
        [InlineData(3, 4, 12)]
        [InlineData(5, 6, 30)]
        [InlineData(7, 2, 14)]
        [InlineData(8, 3, 24)]
        [InlineData(10, 5, 50)]
        [InlineData(6, 6, 36)]
        [InlineData(9, 1, 9)]
        [InlineData(4, 4, 16)]
        [InlineData(2, 2, 4)]
        [InlineData(1, 1, 1)]
        public void TestArea(double baseRect, double altura, double area)
        {
            double resultado = Figura253E02.Area(baseRect, altura);
            Assert.Equal(resultado, area);
        }
        //Fórmula: V = A × h
        [Theory]
        [InlineData(12, 2, 24)]
        [InlineData(30, 3, 90)]
        [InlineData(14, 4, 56)]
        [InlineData(24, 5, 120)]
        [InlineData(50, 2, 100)]
        [InlineData(36, 3, 108)]
        [InlineData(9, 6, 54)]
        [InlineData(16, 2, 32)]
        [InlineData(4, 5, 20)]
        [InlineData(1, 10, 10)]
        public void TestVolumen(double area, double alturaVolumen, double volumenEsperado)
        {
            double volumen = Figura253E02.Volumen(area, alturaVolumen);
            Assert.Equal(volumenEsperado, volumen);
        }
        //Fórmula: V = (a × b) × h
        [Theory]
        [InlineData(3, 4, 2, 24)]
        [InlineData(5, 6, 3, 90)]
        [InlineData(7, 2, 4, 56)]
        [InlineData(8, 3, 5, 120)]
        [InlineData(10, 5, 2, 100)]
        [InlineData(6, 6, 3, 108)]
        [InlineData(9, 1, 6, 54)]
        [InlineData(4, 4, 2, 32)]
        [InlineData(2, 2, 5, 20)]
        [InlineData(1, 1, 10, 10)]
        public void TestVolumenConBaseAlturaYAlturaVolumen(double baseRect, double altura, double alturaVolumen, double volumenEsperado)
        {
            double area = Figura253E02.Area(baseRect, altura);
            double volumen = Figura253E02.Volumen(area, alturaVolumen);
            Assert.Equal(volumenEsperado, volumen);
        }
    }
}
