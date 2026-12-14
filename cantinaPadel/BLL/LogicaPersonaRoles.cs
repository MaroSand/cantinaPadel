using cantinaPadel.DAL;
using cantinaPadel.Models;
using Microsoft.EntityFrameworkCore;

namespace cantinaPadel.BLL
{
    public class LogicaPersonaRoles
    {
        public Cliente? ObtenerClientePorPersonaId(int idPersona)
        {
            using var ctx = new AppDbContext();
            return ctx.Clientes
                .Include(c => c.Persona)
                .FirstOrDefault(c => c.IdPersona == idPersona);
        }

        public Proveedor? ObtenerProveedorPorPersonaId(int idPersona)
        {
            using var ctx = new AppDbContext();
            return ctx.Proveedores
                .Include(p => p.Persona)
                .FirstOrDefault(p => p.IdPersona == idPersona);
        }

        public Empleado? ObtenerEmpleadoPorPersonaId(int idPersona)
        {
            using var ctx = new AppDbContext();
            return ctx.Empleados
                .Include(e => e.Persona)
                .FirstOrDefault(e => e.IdPersona == idPersona);
        }

        public void GuardarRoles(Persona persona, Cliente? cliente, Proveedor? proveedor, Empleado? empleado)
        {
            if (persona == null)
                throw new ArgumentException("Los datos de la persona son obligatorios.");

            bool requiereDni = empleado != null;
            persona.ValidarDatosComunes(dniObligatorio: requiereDni);

            if (cliente != null)
            {
                cliente.Persona = persona;
                cliente.Validar();
            }

            if (proveedor != null)
            {
                proveedor.Persona = persona;
                proveedor.ValidarNombreEmpresa();
            }

            if (empleado != null)
            {
                empleado.Persona = persona;
                empleado.ValidarFormato(dniObligatorio: true);
            }

            using var ctx = new AppDbContext();
            using var tx = ctx.Database.BeginTransaction();

            var personasConDocumentosCoincidentes = ctx.Personas
                .AsNoTracking()
                .Where(p => p.IdPersona != persona.IdPersona &&
                    ((!string.IsNullOrWhiteSpace(persona.Dni) && p.Dni == persona.Dni) ||
                     (!string.IsNullOrWhiteSpace(persona.Cuit) && p.Cuit != null &&
                      p.Cuit.Replace("-", "").Replace(" ", "") == persona.Cuit.Replace("-", "").Replace(" ", ""))))
                .ToList();
            ValidarDocumentosUnicos(persona, personasConDocumentosCoincidentes);

            Persona personaDb = ObtenerOAgregarPersona(ctx, persona);
            ActualizarPersona(personaDb, persona);

            ctx.SaveChanges();

            if (cliente != null)
                GuardarCliente(ctx, personaDb, cliente);

            if (proveedor != null)
                GuardarProveedor(ctx, personaDb, proveedor);

            if (empleado != null)
                GuardarEmpleado(ctx, personaDb, empleado);

            ctx.SaveChanges();
            tx.Commit();
        }

        private static Persona ObtenerOAgregarPersona(AppDbContext ctx, Persona persona)
        {
            if (persona.IdPersona > 0)
            {
                return ctx.Personas.FirstOrDefault(p => p.IdPersona == persona.IdPersona)
                    ?? throw new ArgumentException("La persona que se intenta modificar no existe.");
            }

            ctx.Personas.Add(persona);
            return persona;
        }

        private static void ActualizarPersona(Persona destino, Persona origen)
        {
            destino.Nombre = origen.Nombre;
            destino.Apellido = origen.Apellido;
            destino.Dni = origen.Dni;
            destino.Cuit = origen.Cuit;
            destino.CondicionIva = origen.CondicionIva;
            destino.Telefono = origen.Telefono;
            destino.Direccion = origen.Direccion;
            destino.Activo = origen.Activo;
        }

        private static void GuardarCliente(AppDbContext ctx, Persona personaDb, Cliente cliente)
        {
            var clienteDb = ctx.Clientes.FirstOrDefault(c => c.IdPersona == personaDb.IdPersona);

            if (clienteDb == null)
            {
                cliente.IdPersona = personaDb.IdPersona;
                cliente.Persona = personaDb;
                personaDb.EsCliente = true;
                ctx.Clientes.Add(cliente);
                return;
            }

            clienteDb.Email = cliente.Email;
            personaDb.EsCliente = true;

            // La persona ya era cliente (por ejemplo, se cargó un DNI que ya existía): se devuelve el id real en el objeto recibido,
            // así quien llama sabe cuál es el cliente que quedó guardado
            cliente.IdCliente = clienteDb.IdCliente;
            cliente.IdPersona = personaDb.IdPersona;
        }

        private static void GuardarProveedor(AppDbContext ctx, Persona personaDb, Proveedor proveedor)
        {
            var proveedorDb = ctx.Proveedores.FirstOrDefault(p => p.IdPersona == personaDb.IdPersona);

            if (proveedorDb == null)
            {
                proveedor.IdPersona = personaDb.IdPersona;
                proveedor.Persona = personaDb;
                personaDb.EsProveedor = true;
                ctx.Proveedores.Add(proveedor);
                return;
            }

            proveedorDb.NombreEmpresa = proveedor.NombreEmpresa;
            personaDb.EsProveedor = true;
        }

        private static void GuardarEmpleado(AppDbContext ctx, Persona personaDb, Empleado empleado)
        {
            var empleadoDb = ctx.Empleados.FirstOrDefault(e => e.IdPersona == personaDb.IdPersona);

            // IdEmpleado puede faltar al guardar desde cliente/proveedor; en ese caso la identidad viene de IdPersona.
            // Un IdEmpleado explícito distinto sí indica que se intenta asociar otra persona.
            ValidarEmpleadoExistente(empleadoDb, empleado);

            bool usuarioDuplicado = ctx.Empleados.Any(e =>
                e.NombreUsuario == empleado.NombreUsuario &&
                e.IdEmpleado != (empleadoDb == null ? empleado.IdEmpleado : empleadoDb.IdEmpleado));

            if (usuarioDuplicado)
                throw new ArgumentException("El nombre de usuario ya está registrado en el sistema.");

            if (empleadoDb == null)
            {
                empleado.IdPersona = personaDb.IdPersona;
                empleado.Persona = personaDb;
                empleado.Activo = true;
                personaDb.EsEmpleado = true;
                ctx.Empleados.Add(empleado);
                return;
            }

            empleadoDb.NombreUsuario = empleado.NombreUsuario;
            empleadoDb.Contrasena = empleado.Contrasena;
            empleadoDb.Rol = empleado.Rol;
            if (empleado.IdEmpleado > 0)
                empleadoDb.Activo = empleado.Activo;
            personaDb.EsEmpleado = true;
        }

        internal static void ValidarEmpleadoExistente(Empleado? empleadoDb, Empleado empleado)
        {
            // Cliente y proveedor reconstruyen la entidad de empleado sin IdEmpleado.
            // El IdPersona ya determinó que se trata del empleado asociado a esta persona.
            if (empleadoDb != null && empleado.IdEmpleado > 0 && empleadoDb.IdEmpleado != empleado.IdEmpleado)
                throw new ArgumentException("El DNI ingresado ya pertenece a otra persona registrada.");
        }

        internal static void ValidarDocumentosUnicos(Persona persona, IEnumerable<Persona> personasExistentes)
        {
            string? cuitNormalizado = NormalizarCuit(persona.Cuit);

            foreach (var existente in personasExistentes)
            {
                if (existente.IdPersona == persona.IdPersona)
                    continue;

                if (!string.IsNullOrWhiteSpace(persona.Dni) && existente.Dni == persona.Dni)
                    throw new ArgumentException("El DNI ingresado ya pertenece a otra persona registrada.");

                if (cuitNormalizado != null && NormalizarCuit(existente.Cuit) == cuitNormalizado)
                    throw new ArgumentException("El CUIT ingresado ya pertenece a otra persona registrada.");
            }
        }

        private static string? NormalizarCuit(string? cuit)
        {
            if (string.IsNullOrWhiteSpace(cuit))
                return null;

            return cuit.Replace("-", "").Replace(" ", "").Trim();
        }
    }
}