using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double total, descuento = 0, incremento = 0, montofi;
            string metodoPago;

            Console.Write("Ingrese el total de su compra: S/ ");
            total = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el método de pago (efectivo, tarjeta, transferencia): ");
            metodoPago = Console.ReadLine().ToLower();

            if (metodoPago == "efectivo")
            {
                descuento = total * 0.07;
            }
            else if (metodoPago == "tarjeta")
            {
                Console.Write("¿Es débito o crédito?: ");
                string tipoTarjeta = Console.ReadLine().ToLower();

                if (tipoTarjeta == "debito")
                {
                    Console.Write("¿Cuántos productos está llevando?: ");
                    int cantidadProductos = Convert.ToInt32(Console.ReadLine());

                    if (cantidadProductos > 10)
                    {
                        descuento = total * 0.05;
                    }
                }
                else if (tipoTarjeta == "credito")
                {
                    incremento = total * 0.05;
                }
                else
                {
                    Console.WriteLine("Tipo de tarjeta no válido.");
                }
            }
            else if (metodoPago == "transferencia")
            {
                if (total == 100)
                {
                    descuento = 10;
                }
            }
            else
            {
                Console.WriteLine("Método de pago no reconocido.");
            }

            montofi = total - descuento + incremento;

            Console.WriteLine("\n----- RESUMEN DE PAGO -----");
            Console.WriteLine("Total original: S/"+total);
            Console.WriteLine("Descuento aplicado: S/"+descuento);
            Console.WriteLine("Incremento aplicado: S/"+incremento);
            Console.WriteLine("Monto final a pagar: S/"+montofi);

            Console.ReadKey();
        }
    }
}
