using Ejercicio__5___Listado_de_Alumnos;

            // Nombre: Leonel Alejandro Enamorado Ramos
            // Número de Cuenta: 20251900275

            //  LISTA DE ALUMNOS
            List<Alumno> alumnos = new List<Alumno>();
            Alumno alumno1 = new Alumno
            {
                Nombre = "Angela",
                Apellido = "Baires",
                FechaNacimiento = new DateTime(2005, 3, 15),
                Nota = 85.5
            };

            Alumno alumno2 = new Alumno
            {
                Nombre = "Maria",
                Apellido = "Garcia",
                FechaNacimiento = new DateTime(2004, 7, 22),
                Nota = 92.0
            };

            Alumno alumno3 = new Alumno
            {
                Nombre = "Carlos",
                Apellido = "Martinez",
                FechaNacimiento = new DateTime(2005, 11, 8),
                Nota = 90.0
            };

            Alumno alumno4 = new Alumno
            {
                Nombre = "Aslhey",
                Apellido = "Pineda",
                FechaNacimiento = new DateTime(2005, 5, 30),
                Nota = 88.0
            };

            Alumno alumno5 = new Alumno
            {
                Nombre = "Pedro",
                Apellido = "Garcia",
                FechaNacimiento = new DateTime(2004, 9, 12),
                Nota = 75.0
            };

            Alumno alumno6 = new Alumno
            {
                Nombre = "Eliu",
                Apellido = "Amaya",
                FechaNacimiento = new DateTime(2005, 3, 15),
                Nota = 90.0
            };

            Alumno alumno7 = new Alumno
            {
                Nombre = "Leonel",
                Apellido = "Ramos",
                FechaNacimiento = new DateTime(2004, 12, 5),
                Nota = 90.0
            };

            Alumno alumno8 = new Alumno
            {
                Nombre = "Jose",
                Apellido = "Flores",
                FechaNacimiento = new DateTime(2005, 6, 18),
                Nota = 95.0
            };

            alumnos.Add(alumno1);
            alumnos.Add(alumno2);
            alumnos.Add(alumno3);
            alumnos.Add(alumno4);
            alumnos.Add(alumno5);
            alumnos.Add(alumno6);
            alumnos.Add(alumno7);
            alumnos.Add(alumno8);

            Console.WriteLine("LISTA DE ALUMNOS\n");
            foreach (var alumno in alumnos)
            {
                Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha Nacimiento: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota}\n");
            }

            // Filtro por apellido
            string filtroApellido = "Garcia";
            List<Alumno> alumnosConApellidoFiltrado =
                alumnos.Where(x => x.Apellido == filtroApellido).ToList();

            if (!alumnosConApellidoFiltrado.Any())
            {
                Console.WriteLine($"No se han encontrado alumnos con el apellido: {filtroApellido}");
            }
            else
            {
                Console.WriteLine("\n");
                Console.WriteLine($"FILTRO POR APELLIDO: {filtroApellido}\n");
                foreach (var alumno in alumnosConApellidoFiltrado)
                {
                    Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha Nacimiento: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota}\n");
                }
            }

            // Filtro por fecha de nacimiento
            DateTime filtroFecha = new DateTime(2005, 3, 15);
            List<Alumno> alumnosConFiltroDeFecha =
                alumnos.Where(x => x.FechaNacimiento == filtroFecha).ToList();


            Console.WriteLine("\n");
            Console.WriteLine($"FILTRO POR FECHA DE NACIMIENTO: {filtroFecha.ToShortDateString()}\n");
            foreach (var alumno in alumnosConFiltroDeFecha)
            {
                Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha Nacimiento: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota}\n");
            }

            // Filtro por nota
            double filtroNota = 90.0;
            List<Alumno> alumnosConFiltroPorNota =
                alumnos.Where(x => x.Nota == filtroNota).ToList();

            Console.WriteLine("\n");
            Console.WriteLine($"FILTRO POR NOTA: {filtroNota}\n");
            foreach (var alumno in alumnosConFiltroPorNota)
            {
                Console.WriteLine($"|Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha Nacimiento: {alumno.FechaNacimiento.ToShortDateString()} | Nota: {alumno.Nota}\n");
            }

            // Promedio de notas
            double sumatoriaNotasConSum = alumnos.Sum(x => x.Nota);
            double promedioNotasConSum = sumatoriaNotasConSum / alumnos.Count;
            Console.WriteLine($"Promedio de notas: {promedioNotasConSum:F2}");
            Console.WriteLine($"Sumatoria: {sumatoriaNotasConSum}");

