//Gabriela A. Ramirez, 2025-0993

namespace ContactesApp
{
    internal class Program
    {
        static List<Contact> contacts = new List<Contact>();

        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido a mi lista de Contactes");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1. Agregar Contacto   2. Ver Contactos   3. Buscar Contacto   4. Modificar Contacto   5. Eliminar Contacto   6. Salir");
                Console.WriteLine("Digite el número de la opción deseada");

                int opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        AgregarContacto();
                        break;
                    case 2:
                        VerContactos();
                        break;
                    case 3:
                        BuscarContacto();
                        break;
                    case 4:
                        ModificarContacto();
                        break;
                    case 5:
                        EliminarContacto();
                        break;
                    case 6:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Tu eres o te haces el idiota?");
                        break;
                }
            }
        }

        static void AgregarContacto()
        {
            Console.WriteLine("Digite el nombre de la persona");
            string nombre = Console.ReadLine();
            Console.WriteLine("Digite el apellido de la persona");
            string apellido = Console.ReadLine();
            Console.WriteLine("Digite el telefono de la persona");
            string telefono = Console.ReadLine();
            Console.WriteLine("Digite la dirección");
            string direccion = Console.ReadLine();
            Console.WriteLine("Digite el email de la persona");
            string email = Console.ReadLine();
            Console.WriteLine("Digite la edad de la persona en números");
            int edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Especifique si es mejor amigo: 1. Si, 2. No");
            bool esMejorAmigo = Convert.ToInt32(Console.ReadLine()) == 1;

            int nuevoId = contacts.Count + 1;
            contacts.Add(new Contact(nuevoId, nombre, apellido, telefono, direccion, email, edad, esMejorAmigo));

            Console.WriteLine("Contacto agregado exitosamente.");
        }

        static void VerContactos()
        {
            if (contacts.Count == 0)
            {
                Console.WriteLine("No hay contactos registrados.");
                return;
            }

            Console.WriteLine($"\n{"ID",-5} {"Nombre",-15} {"Apellido",-15} {"Telefono",-15} {"Email",-25} {"Edad",-6} {"Mejor Amigo?"}");
            Console.WriteLine(new string('_', 100));

            foreach (var c in contacts)
            {
                string mejorAmigo = c.IsBestFriend ? "Si" : "No";
                Console.WriteLine($"{c.Id,-5} {c.Name,-15} {c.LastName,-15} {c.Phone,-15} {c.Email,-25} {c.Age,-6} {mejorAmigo}");
            }
        }

        static void BuscarContacto()
        {
            Console.WriteLine("Digite el nombre o apellido del contacto que desea buscar");
            string busqueda = Console.ReadLine().ToLower();

            bool encontrado = false;

            foreach (var c in contacts)
            {
                if (c.Name.ToLower().Contains(busqueda) || c.LastName.ToLower().Contains(busqueda))
                {
                    string mejorAmigo = c.IsBestFriend ? "Si" : "No";
                    Console.WriteLine($"\nContacto encontrado:");
                    Console.WriteLine($"  ID:           {c.Id}");
                    Console.WriteLine($"  Nombre:       {c.Name} {c.LastName}");
                    Console.WriteLine($"  Telefono:     {c.Phone}");
                    Console.WriteLine($"  Direccion:    {c.Address}");
                    Console.WriteLine($"  Email:        {c.Email}");
                    Console.WriteLine($"  Edad:         {c.Age}");
                    Console.WriteLine($"  Mejor Amigo:  {mejorAmigo}");
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontró ningún contacto con ese nombre.");
            }
        }

        static void ModificarContacto()
        {
            if (contacts.Count == 0)
            {
                Console.WriteLine("No hay contactos registrados.");
                return;
            }

            VerContactos();

            Console.WriteLine("\nDigite el ID del contacto que desea modificar");
            int id = Convert.ToInt32(Console.ReadLine());

            Contact c = contacts.Find(x => x.Id == id);

            if (c == null)
            {
                Console.WriteLine("No existe un contacto con ese ID.");
                return;
            }

            Console.WriteLine("Ingrese el nuevo nombre (deje vacío para mantener el actual)");
            string nuevoNombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoNombre)) c.Name = nuevoNombre;

            Console.WriteLine("Ingrese el nuevo apellido (deje vacío para mantener el actual)");
            string nuevoApellido = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoApellido)) c.LastName = nuevoApellido;

            Console.WriteLine("Ingrese el nuevo telefono (deje vacío para mantener el actual)");
            string nuevoTelefono = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoTelefono)) c.Phone = nuevoTelefono;

            Console.WriteLine("Ingrese la nueva dirección (deje vacío para mantener la actual)");
            string nuevaDireccion = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevaDireccion)) c.Address = nuevaDireccion;

            Console.WriteLine("Ingrese el nuevo email (deje vacío para mantener el actual)");
            string nuevoEmail = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoEmail)) c.Email = nuevoEmail;

            Console.WriteLine("Ingrese la nueva edad (0 para mantener la actual)");
            int nuevaEdad = Convert.ToInt32(Console.ReadLine());
            if (nuevaEdad != 0) c.Age = nuevaEdad;

            Console.WriteLine("Es mejor amigo? 1. Si, 2. No, 0. Mantener actual");
            int opcionAmigo = Convert.ToInt32(Console.ReadLine());
            if (opcionAmigo == 1) c.IsBestFriend = true;
            else if (opcionAmigo == 2) c.IsBestFriend = false;

            Console.WriteLine("Contacto modificado exitosamente.");
        }

        static void EliminarContacto()
        {
            if (contacts.Count == 0)
            {
                Console.WriteLine("No hay contactos registrados.");
                return;
            }

            VerContactos();

            Console.WriteLine("\nDigite el ID del contacto que desea eliminar");
            int id = Convert.ToInt32(Console.ReadLine());

            Contact c = contacts.Find(x => x.Id == id);

            if (c == null)
            {
                Console.WriteLine("No existe un contacto con ese ID.");
                return;
            }

            Console.WriteLine($"Esta seguro que desea eliminar a {c.Name} {c.LastName}? 1. Si, 2. No");
            int confirmar = Convert.ToInt32(Console.ReadLine());

            if (confirmar == 1)
            {
                contacts.Remove(c);
                Console.WriteLine("Contacto eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("Operacion cancelada.");
            }
        }
    }
}