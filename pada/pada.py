def main():

  total_compra = float(input("Ingrese el total de la compra (S/): "))

  metodo_pago = input("Ingrese el método de pago (efectivo / tarjeta / transferencia): ").strip().lower()

  descuento = 0

  incremento = 0

  if metodo_pago == "efectivo":

    descuento = total_compra * 0.07

  elif metodo_pago == "tarjeta":

    tipo_tarjeta = input("¿Es tarjeta de débito o crédito?: ").strip().lower()

    if tipo_tarjeta == "débito" or tipo_tarjeta == "debito":

      cantidad_productos = int(input("¿Cuántos productos lleva?: "))

      if cantidad_productos > 10:

        descuento = total_compra * 0.05

    elif tipo_tarjeta == "crédito" or tipo_tarjeta == "credito":

      incremento = total_compra * 0.05

  elif metodo_pago == "transferencia":

    if total_compra == 100.00:

      descuento = 10.00

  monto_final = total_compra - descuento + incremento

  print("\n--- RESUMEN DE COMPRA ---")

  print("Total inicial: S/ {:.2f}".format(total_compra))

  if descuento > 0:

    print("Descuento aplicado: S/ {:.2f}".format(descuento))

  if incremento > 0:

    print("Incremento aplicado: S/ {:.2f}".format(incremento))

  print("Monto final a pagar: S/ {:.2f}".format(monto_final))

if __name__ == "__main__":

  main()
