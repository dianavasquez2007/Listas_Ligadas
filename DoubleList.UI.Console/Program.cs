using DoubleList;

var list = new DoublyLinkedList<string>();
var opc = "0";

do
{
    opc = Menu();
    switch (opc)
    {
        case "0":
            Console.WriteLine("Bye.");
            break;
        case "1":
            Console.Write("Ingrese el valor: ");
            list.InsertOrdered(Console.ReadLine()!);
            break;
        case "2":
            Console.WriteLine(" ");
            Console.WriteLine(" == Liasta hacia adelante == ");
            Console.WriteLine(" ");
            Console.WriteLine(list.GetForward());
            break;
        case "3":
            Console.WriteLine(" ");
            Console.WriteLine("Lista hacia atras");
            Console.WriteLine(" ");
            Console.WriteLine(list.GetBackward());
            break;
        case "4":
            list.SortDescending();
            Console.WriteLine(" ");
            Console.WriteLine("Lista ordenada descendentemente.");
            Console.WriteLine(" ");
            Console.WriteLine(list.GetBackward());
            break;
        case "5":
            var modas = list.GetModes();
            if (modas.Count == 0)
            {
                Console.WriteLine("No hay modas.");
            }
            else
            {
                Console.WriteLine("MODAS");
                foreach (var m in modas)
                {
                    Console.WriteLine($"Item: {m.Valor}  =>  Frecuencia: {m.Frecuencia}");
                }
            }
            break;
        case "6":
            Console.WriteLine(" ");
            Console.WriteLine("Gráfico de la lista");
            Console.WriteLine(" ");
            Console.WriteLine(list.GetTextGraph());
            break;
        case "7":
            Console.WriteLine(" ");
            Console.Write("Ingrese el Item a buscar: ");
            Console.WriteLine(" ");
            var exists = list.Exists(Console.ReadLine()!);
            Console.WriteLine(exists ? "El Item existe en la lista." : "El Item no existe en la lista.");
            break;
        case "8":
            Console.WriteLine(" ");
            Console.Write("Ingrese el Item a eliminar: ");
            Console.WriteLine(" ");
            list.RemoveFirstOccurrence(Console.ReadLine()!);
            Console.WriteLine(" ");
            Console.WriteLine("Un Item eliminado.");
            break;
        case "9":
            Console.WriteLine(" ");
            Console.Write("Ingrese el Item a eliminar por completo: ");
            Console.WriteLine(" ");
            list.RemoveAllOccurrences(Console.ReadLine()!);
            Console.WriteLine(" ");
            Console.WriteLine("Todas los Item con ese Valor fueron eliminados.");
            break;
        default:
            Console.WriteLine("Opción inválida.");
            break;
    }
}
while (opc != "0");

string Menu()
{
    Console.WriteLine(" ");
    Console.WriteLine("1. Adicionar");
    Console.WriteLine("2. Mostrar hacia adelante");
    Console.WriteLine("3. Mostrar hacia atras");
    Console.WriteLine("4. Ordenar descendentemente");
    Console.WriteLine("5. Mostrar la moda");
    Console.WriteLine("6. Mostrar gráfico");
    Console.WriteLine("7. Existe");
    Console.WriteLine("8. Eliminar una Ocurrencia");
    Console.WriteLine("9. Eliminar todas las Ocurrencias");
    Console.WriteLine("0. Salir");
    Console.WriteLine(" ");
    Console.Write("Ingrese una opción: ");
    return Console.ReadLine() ?? "0";
    
}