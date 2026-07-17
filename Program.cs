using System;
class Program
{
    static void Main(string[] args)
    {
        const int IdCuenta = 100200300;
        string nombre = "Juan Perez";
        int password = 2580;
        double saldoDisponible = 2750.50;
        const double limiteRetiro = 1200.00;
        double montoRetirodia = 350.00;

        Console.WriteLine("Bienvenido a BancoTech");
        Console.WriteLine("ingrese su numero de cuenta:");
        int Cuentas = Convert.ToInt32(Console.ReadLine());
        if (Cuentas == IdCuenta)
        {
            Console.WriteLine("Ingrese su PIN:");
            int passwordIngresado = Convert.ToInt32(Console.ReadLine());
            if (passwordIngresado == password)
            {
                Console.WriteLine("================================");
                Console.WriteLine("BANCO TECH");
                Console.WriteLine("================================");
                Console.WriteLine($"Bienvenido {nombre}");
                Console.WriteLine("Menu de opciones:");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Retirar dinero");
                Console.WriteLine("3. Depositar dinero");
                Console.WriteLine("4. Transferir dinero");
                Console.WriteLine("5. cambiar PIN");
                Console.WriteLine("6. simular prestamo");
                Console.WriteLine("7. resumen");
                Console.WriteLine("8. Salir");
                int option = Convert.ToInt32(Console.ReadLine());
                switch (option)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        Console.WriteLine("cambio de PIN");
                        Console.WriteLine("Ingrese su PIN actual:");
                        int pinActual = Convert.ToInt32(Console.ReadLine());
                        if (pinActual == password)
                        {
                            Console.WriteLine("Ingrese su nuevo PIN:");
                            int nuevoPIN = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Confirme su nuevo PIN:");
                            int confirmacionPIN = Convert.ToInt32(Console.ReadLine());
                            if (nuevoPIN != confirmacionPIN)
                            {
                                Console.WriteLine("Los PIN no coinciden.");
                                break;
                            }
                            else if (nuevoPIN < 1000 || nuevoPIN > 9999)
                            {
                                Console.WriteLine("El PIN debe ser un número de 4 dígitos.");
                                break;
                            }
                            else if (nuevoPIN == password)
                            {
                                Console.WriteLine("El nuevo PIN no puede ser igual al PIN actual.");
                                break;
                            }
                            password = nuevoPIN;
                            Console.WriteLine("PIN cambiado exitosamente.");
                        }
                        else
                        {
                            Console.WriteLine("PIN incorrecto.");
                        }
                        break;
                    case 6:
                        Console.WriteLine("Simulación de préstamo");
                        Console.WriteLine("Ingrese el monto del préstamo:");
                        double montoPrestamo = Convert.ToDouble(Console.ReadLine());
                        if (montoPrestamo < 0)
                        {
                            Console.WriteLine("Monto inválido.");
                        }
                        else
                        {
                            Console.WriteLine("Ingrese el plazo en meses:");
                            Console.WriteLine("1. 6 meses");
                            Console.WriteLine("2. 12 meses");
                            Console.WriteLine("3. 24 meses");
                            int plazoOpcion = Convert.ToInt32(Console.ReadLine());
                            switch (plazoOpcion)
                            {
                                case 1:
                                    int plazo12Meses = 12;
                                    double tasaInteres = 0.08; // 8% de interés
                                    double interesTotal = montoPrestamo * tasaInteres * plazo12Meses;
                                    double totalPagar = montoPrestamo + interesTotal;
                                    Console.WriteLine($"Monto del préstamo: {montoPrestamo:C}");
                                    Console.WriteLine($"Interés: {interesTotal:C}");
                                    Console.WriteLine($"Total a pagar: {totalPagar:C}");
                                    Console.WriteLine($"Cuota mensual: {totalPagar / plazo12Meses:C}");
                                    if (montoPrestamo > 15000)
                                    {
                                        Console.WriteLine("Requiere aprobacion del gerente para montos mayores a $15,000.");
                                    }
                                    break;
                                case 2:
                                    int plazo24Meses = 24;
                                    tasaInteres = 0.12; // 12% de interés
                                    interesTotal = montoPrestamo * tasaInteres * plazo24Meses;
                                    totalPagar = montoPrestamo + interesTotal;
                                    Console.WriteLine($"Monto del préstamo: {montoPrestamo:C}");
                                    Console.WriteLine($"Interés: {interesTotal:C}");
                                    Console.WriteLine($"Total a pagar: {totalPagar:C}");
                                    Console.WriteLine($"Cuota mensual: {totalPagar / plazo24Meses:C}");
                                    if (montoPrestamo > 15000)
                                    {
                                        Console.WriteLine("Requiere aprobacion del gerente para montos mayores a $15,000.");
                                    }
                                    break;
                                case 3:
                                    int plazo36Meses = 36;
                                    tasaInteres = 0.18; // 18% de interés
                                    interesTotal = montoPrestamo * tasaInteres * plazo36Meses;
                                    totalPagar = montoPrestamo + interesTotal;
                                    Console.WriteLine($"Monto del préstamo: {montoPrestamo:C}");
                                    Console.WriteLine($"Interés: {interesTotal:C}");
                                    Console.WriteLine($"Total a pagar: {totalPagar:C}");
                                    Console.WriteLine($"Cuota mensual: {totalPagar / plazo36Meses:C}");
                                    if (montoPrestamo > 15000)
                                    {
                                        Console.WriteLine("Requiere aprobacion del gerente para montos mayores a $15,000.");
                                    }
                                    break;
                                default:
                                    Console.WriteLine("Opción de plazo inválida.");
                                    break;
                            }
                        }
                        break;
                    case 7:
                    case 8:
                        Console.WriteLine("Gracias por utilizar BancoTech.");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("PIN incorrecto.");
            }
        }
        else
        {
            Console.WriteLine("Cuenta no encontrada.");
        }
    }
}
