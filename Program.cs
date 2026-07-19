using System;

class Program
{
    static void Main()
    {
        // datos iniciales del cliente
        string numeroCuenta = "100200300";
        string nombre = "Juan Pérez";
        int pin = 2580;
        decimal saldoDisponible = 2750.50m;
        decimal limiteDiario = 1200.00m;
        decimal montoRetiradoDia = 350.00m;

        // login
        Console.Write("Ingrese su numero de cuenta: ");
        string cuentaIngresada = Console.ReadLine() ?? "";

        if (cuentaIngresada != numeroCuenta)
        {
            Console.WriteLine("Cuenta no encontrada.");
            return;
        }

        Console.Write("Ingrese su PIN: ");
        if (!int.TryParse(Console.ReadLine(), out int pinIngresado) || pinIngresado != pin)
        {
            Console.WriteLine("PIN incorrecto.");
            return;
        }

        Console.WriteLine($"Bienvenido {nombre}");
        Console.WriteLine("=========================================");
        Console.WriteLine("BANCO TECH");
        Console.WriteLine("=========================================");
        Console.WriteLine("1. Consultar saldo");
        Console.WriteLine("2. Retirar dinero");
        Console.WriteLine("3. Depositar dinero");
        Console.WriteLine("4. Transferir dinero");
        Console.WriteLine("5. Cambiar PIN");
        Console.WriteLine("6. Simular prestamo");
        Console.WriteLine("7. Ver resumen de cuenta");
        Console.WriteLine("8. Salir");
        Console.Write("Opcion: ");

        if (!int.TryParse(Console.ReadLine(), out int opcion))
        {
            Console.WriteLine("Entrada invalida. Fin del programa.");
            return;
        }

        switch (opcion)
        {
            case 1:
                ConsultarSaldo(saldoDisponible, limiteDiario, montoRetiradoDia);
                break;

            case 2:
                if (LeerMonto("Ingrese el monto a retirar: ", out decimal monto))
                {
                    Retirar(monto, ref saldoDisponible, ref montoRetiradoDia, limiteDiario);
                }
                break;

            case 3:
                if (LeerMonto("Ingrese el monto a depositar: ", out decimal deposito))
                {
                    Depositar(deposito, ref saldoDisponible);
                }
                break;

            case 4:
                Transferir(numeroCuenta, ref saldoDisponible);
                break;

            case 5:
                CambiarPin(ref pin);
                break;

            case 6:
                SimularPrestamo();
                break;

            case 7:
                VerResumen(nombre, numeroCuenta, saldoDisponible, montoRetiradoDia, limiteDiario);
                break;

            case 8:
                Console.WriteLine("Gracias por utilizar BancoTech.");
                break;

            default:
                Console.WriteLine("Opcion invalida.");
                break;
        }

        Console.WriteLine("\nFin del programa.");
    }

    // sirve para no repetir el tryparse en cada opcion que pide un monto
    static bool LeerMonto(string mensaje, out decimal monto)
    {
        Console.Write(mensaje);
        if (!decimal.TryParse(Console.ReadLine(), out monto))
        {
            Console.WriteLine("Monto invalido.");
            return false;
        }
        return true;
    }

    // opcion 1
    static void ConsultarSaldo(decimal saldo, decimal limiteDiario, decimal montoRetiradoDia)
    {
        decimal restante = limiteDiario - montoRetiradoDia;
        if (restante < 0) restante = 0;

        Console.WriteLine("\n--- CONSULTAR SALDO ---");
        Console.WriteLine($"Saldo actual: ${saldo:N2}");
        Console.WriteLine($"Saldo disponible para retiro: ${saldo:N2}");
        Console.WriteLine($"Limite restante del dia: ${restante:N2}");
    }

    // opcion 2
    static void Retirar(decimal monto, ref decimal saldoDisponible, ref decimal montoRetiradoDia, decimal limiteDiario)
    {
        Console.WriteLine("\n--- RETIRAR DINERO ---");
        decimal limiteRestante = limiteDiario - montoRetiradoDia;

        if (monto <= 0)
        {
            Console.WriteLine("El monto debe ser mayor que cero.");
        }
        else if (monto > saldoDisponible)
        {
            Console.WriteLine("No puede retirar mas del saldo disponible.");
        }
        else if (monto > limiteRestante)
        {
            Console.WriteLine("No puede retirar mas del limite diario restante.");
        }
        else if (monto > 500)
        {
            Console.WriteLine("No puede retirar mas de $500 en una sola operacion.");
        }
        else if (monto % 10 != 0)
        {
            Console.WriteLine("Solo se permiten multiplos de $10.");
        }
        else
        {
            saldoDisponible -= monto;
            montoRetiradoDia += monto;
            Console.WriteLine("Retiro realizado exitosamente.");
            Console.WriteLine($"Nuevo saldo disponible: ${saldoDisponible:N2}");
            Console.WriteLine($"Monto retirado hoy: ${montoRetiradoDia:N2}");
        }
    }

    // opcion 3
    static void Depositar(decimal deposito, ref decimal saldoDisponible)
    {
        Console.WriteLine("\n--- DEPOSITAR DINERO ---");

        if (deposito <= 0)
        {
            Console.WriteLine("El monto debe ser mayor que cero.");
        }
        else if (deposito > 5000)
        {
            Console.WriteLine("No puede depositar mas de $5,000.");
        }
        else
        {
            saldoDisponible += deposito;
            Console.WriteLine("Deposito realizado exitosamente.");

            if (deposito > 2500)
            {
                Console.WriteLine("Deposito sujeto a revision bancaria.");
            }

            Console.WriteLine($"Nuevo saldo disponible: ${saldoDisponible:N2}");
        }
    }

    // opcion 4
    static void Transferir(string numeroCuenta, ref decimal saldoDisponible)
    {
        Console.WriteLine("\n--- TRANSFERIR DINERO ---");
        Console.Write("Ingrese cuenta destino (9 digitos): ");
        string cuentaDestino = Console.ReadLine() ?? "";

        if (cuentaDestino == numeroCuenta)
        {
            Console.WriteLine("La cuenta destino no puede ser igual a la propia.");
            return;
        }

        bool esNumerica = cuentaDestino.Length == 9 && long.TryParse(cuentaDestino, out _);
        if (!esNumerica)
        {
            Console.WriteLine("La cuenta destino debe contener exactamente 9 digitos.");
            return;
        }

        if (!LeerMonto("Ingrese el monto a transferir: ", out decimal montoTransferencia))
        {
            return;
        }

        if (montoTransferencia <= 0)
        {
            Console.WriteLine("El monto debe ser mayor que cero.");
            return;
        }

        if (montoTransferencia > saldoDisponible)
        {
            Console.WriteLine("No puede transferir mas del saldo disponible.");
            return;
        }

        // comision segun el monto transferido
        decimal comision;
        if (montoTransferencia <= 500) comision = 2m;
        else if (montoTransferencia <= 1000) comision = 5m;
        else comision = 8m;

        if (montoTransferencia + comision > saldoDisponible)
        {
            Console.WriteLine("Fondos insuficientes para cubrir monto y comision.");
            return;
        }

        saldoDisponible -= (montoTransferencia + comision);

        Console.WriteLine("Transferencia realizada:");
        Console.WriteLine($"Cuenta destino: {cuentaDestino}");
        Console.WriteLine($"Monto: ${montoTransferencia:N2}");
        Console.WriteLine($"Comision: ${comision:N2}");
        Console.WriteLine($"Saldo restante: ${saldoDisponible:N2}");
    }

    // opcion 5
    static void CambiarPin(ref int pin)
    {
        Console.WriteLine("\n--- CAMBIAR PIN ---");
        Console.Write("Ingrese su PIN actual: ");
        if (!int.TryParse(Console.ReadLine(), out int pinActual) || pinActual != pin)
        {
            Console.WriteLine("PIN incorrecto.");
            return;
        }

        Console.Write("Ingrese su nuevo PIN: ");
        if (!int.TryParse(Console.ReadLine(), out int nuevoPin))
        {
            Console.WriteLine("PIN invalido.");
            return;
        }

        Console.Write("Confirme su nuevo PIN: ");
        if (!int.TryParse(Console.ReadLine(), out int confirmacionPin))
        {
            Console.WriteLine("PIN invalido.");
            return;
        }

        if (nuevoPin == pin)
        {
            Console.WriteLine("El nuevo PIN no puede ser igual al PIN actual.");
        }
        // el rango 1000 a 9999 asegura 4 digitos sin empezar en cero
        else if (nuevoPin < 1000 || nuevoPin > 9999)
        {
            Console.WriteLine("El PIN debe tener exactamente 4 digitos y no puede iniciar con cero.");
        }
        else if (nuevoPin != confirmacionPin)
        {
            Console.WriteLine("Los PIN no coinciden.");
        }
        else
        {
            pin = nuevoPin;
            Console.WriteLine("PIN actualizado correctamente.");
        }
    }

    // opcion 6
    static void SimularPrestamo()
    {
        Console.WriteLine("\n--- SIMULAR PRESTAMO ---");

        if (!LeerMonto("Ingrese el monto solicitado: ", out decimal montoPrestamo))
        {
            return;
        }

        if (montoPrestamo <= 0)
        {
            Console.WriteLine("El monto debe ser mayor que cero.");
            return;
        }

        Console.WriteLine("Seleccione el plazo:");
        Console.WriteLine("1. 12 meses");
        Console.WriteLine("2. 24 meses");
        Console.WriteLine("3. 36 meses");
        Console.Write("Opcion: ");

        if (!int.TryParse(Console.ReadLine(), out int plazoOpcion))
        {
            Console.WriteLine("Opcion invalida.");
            return;
        }

        int plazoMeses;
        decimal tasaInteres;

        switch (plazoOpcion)
        {
            case 1:
                plazoMeses = 12;
                tasaInteres = 0.08m;
                break;
            case 2:
                plazoMeses = 24;
                tasaInteres = 0.12m;
                break;
            case 3:
                plazoMeses = 36;
                tasaInteres = 0.18m;
                break;
            default:
                Console.WriteLine("Opcion de plazo invalida.");
                return;
        }

        // la tasa es sobre el monto total, no se multiplica por los meses
        decimal interes = montoPrestamo * tasaInteres;
        decimal totalPagar = montoPrestamo + interes;
        decimal cuotaMensual = totalPagar / plazoMeses;

        Console.WriteLine($"Interes: ${interes:N2}");
        Console.WriteLine($"Total a pagar: ${totalPagar:N2}");
        Console.WriteLine($"Cuota mensual: ${cuotaMensual:N2}");

        if (montoPrestamo > 15000)
        {
            Console.WriteLine("Requiere aprobacion del gerente.");
        }
    }

    // opcion 7
    static void VerResumen(string nombre, string numeroCuenta, decimal saldo, decimal montoRetiradoDia, decimal limiteDiario)
    {
        Console.WriteLine("\n--- RESUMEN DE CUENTA ---");

        decimal limiteRestante = limiteDiario - montoRetiradoDia;
        if (limiteRestante < 0) limiteRestante = 0;

        string estado;
        if (saldo > 2000) estado = "Cliente Oro";
        else if (saldo >= 1000) estado = "Cliente Plata";
        else estado = "Cliente Bronce";

        string mensaje;
        if (saldo > 5000) mensaje = "Excelente capacidad financiera";
        else if (saldo >= 2000) mensaje = "Finanzas saludables";
        else if (saldo >= 1000) mensaje = "Controle sus gastos";
        else mensaje = "Nivel de saldo bajo";

        Console.WriteLine($"Cliente: {nombre}");
        Console.WriteLine($"Numero de cuenta: {numeroCuenta}");
        Console.WriteLine($"Saldo actual: ${saldo:N2}");
        Console.WriteLine($"Monto retirado hoy: ${montoRetiradoDia:N2}");
        Console.WriteLine($"Limite restante: ${limiteRestante:N2}");
        Console.WriteLine($"Estado de la cuenta: {estado}");
        Console.WriteLine(mensaje);
    }
}
