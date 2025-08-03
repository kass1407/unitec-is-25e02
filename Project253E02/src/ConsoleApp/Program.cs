double baseRectangulo = 5;
double alturaRectangulo = 10;
double altura = 8; // Nueva dimensión para calcular el volumen

// Cálculo del perímetro y área del rectángulo
double perimetro = 2 * (baseRectangulo + altura);
double area = baseRectangulo * altura;

// Cálculo del volumen del prisma rectangular
double volumen = area * altura ;

Console.WriteLine($"El perímetro de un rectángulo de {baseRectangulo}cm x {alturaRectangulo}cm es {perimetro}cm");
Console.WriteLine($"El área de un rectángulo de {baseRectangulo}cm x {alturaRectangulo}cm es {area}cm2");
Console.WriteLine($"El volumen de un prisma rectangular de {area}cm x {altura}cm es {volumen}cm3");




