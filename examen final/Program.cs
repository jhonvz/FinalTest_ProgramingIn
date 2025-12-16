using System;

namespace examen_final
{
    class Program
    {
        static void Main(string[] args)
        {

            int videos = 0, vistas =0,vistast=0,montot=0, monto=0, tasaingrso=0, ganancia=0;
            string publicitado = "";
            ingreso:
            Console.WriteLine("ingrese el nummero de videos a evaluar:");
            try
            {
                
                videos = Convert.ToInt32(Console.Read());
                if (videos >0 && videos <=  20)
                {
                    for (int ciclo = 0; ciclo < videos; ciclo++)
                    {
                        video:
                        Console.WriteLine("ingrese el nombre del video:");
                        Console.Read();
                        Console.WriteLine("escriba (si) si el video es publicitado, en caso contrario escriba (no)");
                        try
                        {
                            publicitado = Convert.ToString(Console.Read());
                            switch (publicitado)
                            {
                                case "si":
                                    publicitado:
                                    Console.WriteLine("ingrese el monto de ingresos que generaron los anuncios: ");
                                    try
                                    {
                                        monto = Convert.ToInt32(Console.Read());
                                        if (monto > 0)
                                        {
                                            montot = montot + monto;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Error: el valor ingresado no puede ser menor a 1");
                                            Console.WriteLine("Presione cualquier tecla para continuar");
                                            Console.ReadKey();
                                            Console.Clear();
                                            goto publicitado;
                                        }


                                    }
                                    catch
                                    {
                                        Console.WriteLine("Error: el valor ingresado no es una cantidad");
                                        Console.WriteLine("Presione cualquier tecla para continuar");
                                        Console.ReadKey();
                                        Console.Clear();
                                        goto publicitado;

                                    }

                                    vistas:
                                    Console.WriteLine("ingrese el numero de vistas del video: ");
                                    try
                                    {
                                        vistas = Convert.ToInt32(Console.Read());
                                        if (vistas > 0)
                                        {
                                            vistast = vistast + vistas;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Error: el valor ingresado no puede ser menor a 1");
                                            Console.WriteLine("Presione cualquier tecla para continuar");
                                            Console.ReadKey();
                                            Console.Clear();
                                            goto vistas;
                                        }


                                    }
                                    catch
                                    {
                                        Console.WriteLine("Error: el valor ingresado no es una cantidad");
                                        Console.WriteLine("Presione cualquier tecla para continuar");
                                        Console.ReadKey();
                                        Console.Clear();
                                        goto publicitado;

                                    }

                                    break;

                                case "no":
                                    vistasn:
                                    Console.WriteLine("ingrese el numero de vistas del video: ");
                                    try
                                    {
                                        vistas = Convert.ToInt32(Console.Read());
                                        if (vistas > 0)
                                        {

                                        }
                                        else
                                        {
                                            Console.WriteLine("Error: el valor ingresado no puede ser menor a 1");
                                            Console.WriteLine("Presione cualquier tecla para continuar");
                                            Console.ReadKey();
                                            Console.Clear();
                                            goto vistasn;
                                        }


                                    }catch {
                                        Console.WriteLine("Error: el valor ingresado no es una cantidad");
                                        Console.WriteLine("Presione cualquier tecla para continuar");
                                        Console.ReadKey();
                                        Console.Clear();
                                        goto vistasn;

                                    }


                                    break;
                            }
                        }
                        catch
                        {
                            Console.WriteLine("Error: el valor ingresado no es una palabra");
                            Console.WriteLine("Presione cualquier tecla para continuar");
                            Console.ReadKey();
                            Console.Clear();
                            goto video;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Error: el valor ingresado no puede ser menor a 1 o mayor a 20");
                    Console.WriteLine("Presione cualquier tecla para continuar");
                    Console.ReadKey();
                    Console.Clear();
                    goto ingreso;
                }

                tasaingrso = montot / vistast;
                Console.WriteLine("ingrese las ganancias que desea conseguir");

               ganancia:
                try
                {
                    vistas = Convert.ToInt32(Console.Read());
                    if (vistas > 0)
                    {

                    }
                    else
                    {
                        Console.WriteLine("Error: el valor ingresado no puede ser menor a 1");
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadKey();
                        Console.Clear();
                        goto ganancia;
                    }
                }
                catch
                {
                    Console.WriteLine("Error: el valor ingresado no es una palabra");
                    Console.WriteLine("Presione cualquier tecla para continuar");
                    Console.ReadKey();
                    Console.Clear();
                    goto ganancia;
                }

                Console.WriteLine("Para poder ganar Q"+ganancia + "necesita " + (ganancia/tasaingrso));



            }
            catch
            {

                Console.WriteLine("Error: el valor ingresado no es una numero");
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadKey();
                Console.Clear();
              goto ingreso;
            }
        }
    }
}
