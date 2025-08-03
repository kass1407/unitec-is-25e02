
namespace Application
{
 public static class Figura253E02
 {
 public static double Perimetro(double baseRectangulo, double alturaRectangulo)
 {
 return 2 * (baseRectangulo + alturaRectangulo);
 }

 public static double Area(double baseRectangulo, double alturaRectangulo)
 {
 return baseRectangulo * alturaRectangulo;
 }

        // Aquí agregas el nuevo método:
 public static double Volumen(double area, double altura)
 {
 return area * altura ;
 }
 }
}
