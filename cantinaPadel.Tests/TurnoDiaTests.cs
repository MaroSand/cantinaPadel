using cantinaPadel.BLL;
using cantinaPadel.DAL.Repositories;
using cantinaPadel.Models;

namespace cantinaPadel.Tests
{
    [TestClass]
    public class LogicaTurnoDiaTests
    {
        private const int IdClienteValido = 1;
        private const int IdEmpleadoValido = 1;
        private const int IdCanchaValida = 1;

        private static LogicaTurnoDia CrearLogica(
            TurnoDíaRepositoryFake? turnoRepo = null,
            CanchaRepositoryFake? canchaRepo = null,
            ClienteRepositoryFake? clienteRepo = null,
            HorarioCanchaRepositoryFake? horarioCanchaRepo = null,
            Func<DateTime>? ahora = null)
        {
            return new LogicaTurnoDia(
                turnoRepo ?? new TurnoDíaRepositoryFake(),
                canchaRepo ?? new CanchaRepositoryFake(),
                clienteRepo ?? new ClienteRepositoryFake(),
                horarioCanchaRepo ?? CrearHorarioCanchaRepoAbierto(),
                ahora);
        }

        // Reloj fijo: hoy a la hora indicada (así los tests de "horario ya pasado" no dependen de la hora real)
        private static Func<DateTime> HoyA(int hora, int minuto = 0, int segundo = 0) =>
            () => DateTime.Today.Add(new TimeSpan(hora, minuto, segundo));

        // Todas las canchas comparten las 19 franjas horarias fijas de cada día, de 08:00 a 03:00.
        private static HorarioCanchaRepositoryFake CrearHorarioCanchaRepoAbierto()
        {
            var repo = new HorarioCanchaRepositoryFake();
            int idHorario = 1;
            foreach (var dia in HorarioCancha.DiasValidos)
            {
                for (int hora = 8; hora < 27; hora++)
                {
                    repo.Cargar(new HorarioCancha
                    {
                        IdHorario = idHorario++,
                        DiaSemana = dia,
                        HoraInicio = TimeSpan.FromHours(hora),
                        HoraFin = TimeSpan.FromHours(hora + 1),
                        Activo = true
                    });
                }
            }
            return repo;
        }

        private static Cancha CrearCanchaActiva(int idCancha = IdCanchaValida)
        {
            return new Cancha { IdCancha = idCancha, Nombre = "Cancha 1", Activa = true };
        }

        // Próxima fecha (a partir de mañana) que caiga en el día de la semana pedido.
        private static DateTime ProximoDia(DayOfWeek dia)
        {
            var fecha = DateTime.Today.AddDays(1);
            while (fecha.DayOfWeek != dia)
                fecha = fecha.AddDays(1);
            return fecha;
        }

        // RegistrarAlquiler

        [TestMethod]
        public void ObtenerHorarios_DebeOfrecerTurnosHastaLasTresDeLaMadrugada()
        {
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo, ahora: HoyA(8));
            var fecha = DateTime.Today.AddDays(1);

            var horarios = logica.ObtenerHorarios(IdCanchaValida, fecha);

            Assert.HasCount(19, horarios);
            Assert.AreEqual(TimeSpan.FromHours(8), horarios.First().HoraInicio);
            Assert.AreEqual(TimeSpan.FromHours(26), horarios.Last().HoraInicio);
            Assert.AreEqual(TimeSpan.FromHours(27), horarios.Last().HoraFin);
        }

        [TestMethod]
        public void RegistrarAlquiler_ValidacionesDeEntrada_LanzaArgumentException()
        {
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo);
            var manana = DateTime.Today.AddDays(1);
            var inicio = new TimeSpan(10, 0, 0);
            var fin = new TimeSpan(11, 0, 0);

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(0, IdEmpleadoValido, IdCanchaValida, manana, inicio, fin, LogicaTurnoDia.ModalidadDia));
            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, 0, IdCanchaValida, manana, inicio, fin, LogicaTurnoDia.ModalidadDia));
            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, 0, manana, inicio, fin, LogicaTurnoDia.ModalidadDia));
            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, DateTime.Today.AddDays(-1), inicio, fin, LogicaTurnoDia.ModalidadDia));
            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, manana, inicio, new TimeSpan(9, 0, 0), LogicaTurnoDia.ModalidadDia));
            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, manana, new TimeSpan(6, 0, 0), new TimeSpan(7, 0, 0), LogicaTurnoDia.ModalidadDia));
        }

        [TestMethod]
        public void BuscarClientes_NoIncluyeConsumidorFinal()
        {
            var clienteRepo = new ClienteRepositoryFake();
            clienteRepo.Cargar(
                new Cliente
                {
                    IdCliente = 1,
                    Email = "cf@cantinapadel.com",
                    Persona = new Persona { Nombre = "Consumidor", Apellido = "Final", Dni = "00000000", Activo = true }
                },
                new Cliente
                {
                    IdCliente = 2,
                    Email = "martina@example.test",
                    Persona = new Persona { Nombre = "Martina", Apellido = "Benítez", Dni = "45000029", Activo = true }
                },
                new Cliente
                {
                    IdCliente = 3,
                    Email = "juan@example.test",
                    Persona = new Persona
                    {
                        Nombre = "Juan",
                        Apellido = "Pérez",
                        Dni = "12345678",
                        CondicionIva = "Consumidor Final",
                        Activo = true
                    }
                });
            var logica = CrearLogica(clienteRepo: clienteRepo);

            var resultadosConsumidor = logica.BuscarClientes("Consumidor");
            var resultadosMartina = logica.BuscarClientes("Martina");
            var resultadosJuan = logica.BuscarClientes("Juan");

            Assert.IsEmpty(resultadosConsumidor);
            Assert.AreEqual(1, resultadosMartina.Count);
            Assert.AreEqual(1, resultadosJuan.Count);
        }

        [TestMethod]
        public void RegistrarAlquiler_ConsumidorFinal_LanzaArgumentException()
        {
            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var clienteRepo = new ClienteRepositoryFake();
            clienteRepo.Cargar(new Cliente
            {
                IdCliente = 77,
                Email = "cf@cantinapadel.com",
                Persona = new Persona { Nombre = "Consumidor", Apellido = "Final", Dni = "00000000", Activo = true }
            });
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo, clienteRepo);

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(77, IdEmpleadoValido, IdCanchaValida, fecha,
                    new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadDia));
            Assert.IsNull(turnoRepo.TurnoRegistrado);
        }

        [TestMethod]
        public void RegistrarAlquiler_ClienteConCondicionIvaConsumidorFinal_NoSeBloquea()
        {
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var clienteRepo = new ClienteRepositoryFake();
            clienteRepo.Cargar(new Cliente
            {
                IdCliente = 78,
                Email = "juan@example.test",
                Persona = new Persona
                {
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    Dni = "12345678",
                    CondicionIva = "Consumidor Final",
                    Activo = true
                }
            });
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo, clienteRepo);

            logica.RegistrarAlquiler(78, IdEmpleadoValido, IdCanchaValida, DateTime.Today.AddDays(1),
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadDia);

            Assert.IsNotNull(turnoRepo.TurnoRegistrado);
        }

        [TestMethod]
        public void RegistrarAlquiler_MismaCanchaYFranjaYaOcupada_LanzaInvalidOperationException()
        {
            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            turnoRepo.CargarInstancia(new InstanciaTurno
            {
                IdCancha = IdCanchaValida,
                Fecha = fecha,
                Estado = InstanciaTurno.EstadoActiva,
                HorarioCancha = new HorarioCancha
                {
                    HoraInicio = TimeSpan.FromHours(10),
                    HoraFin = TimeSpan.FromHours(11)
                }
            });
            var logica = CrearLogica(turnoRepo, canchaRepo);

            Assert.ThrowsExactly<InvalidOperationException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                    new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadDia));
        }

        [TestMethod]
        public void RegistrarAlquiler_UnaHora_SeRegistraCorrectamenteSinCaja()
        {
            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo);

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadDia);

            Assert.HasCount(1, turnoRepo.InstanciasRegistradas!);
            Assert.AreEqual(IdCanchaValida, turnoRepo.InstanciasRegistradas![0].IdCancha);
            Assert.AreEqual(new TimeSpan(10, 0, 0), turnoRepo.InstanciasRegistradas[0].HorarioCancha.HoraInicio);
            Assert.AreEqual(new TimeSpan(11, 0, 0), turnoRepo.InstanciasRegistradas[0].HorarioCancha.HoraFin);
        }

        [TestMethod]
        public void RegistrarAlquiler_MismaFranja_SeOcupaSoloEnLaCanchaReservada()
        {
            var fecha = ProximoDia(DayOfWeek.Monday);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva(1), CrearCanchaActiva(2));
            var turnoRepo = new TurnoDíaRepositoryFake();
            turnoRepo.CargarInstancia(new InstanciaTurno
            {
                IdCancha = 1,
                Fecha = fecha,
                Estado = InstanciaTurno.EstadoActiva,
                HorarioCancha = new HorarioCancha
                {
                    HoraInicio = TimeSpan.FromHours(10),
                    HoraFin = TimeSpan.FromHours(11)
                }
            });
            var logica = CrearLogica(turnoRepo, canchaRepo);

            Assert.ThrowsExactly<InvalidOperationException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, 1, fecha,
                    TimeSpan.FromHours(10), TimeSpan.FromHours(11), LogicaTurnoDia.ModalidadDia));

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, 2, fecha,
                TimeSpan.FromHours(10), TimeSpan.FromHours(11), LogicaTurnoDia.ModalidadDia);

            Assert.HasCount(1, turnoRepo.InstanciasRegistradas!);
            Assert.AreEqual(2, turnoRepo.InstanciasRegistradas![0].IdCancha);
        }

        [TestMethod]
        public void RegistrarAlquiler_DuracionDistintaDeUnaHora_LanzaArgumentException()
        {
            // Ya no se permite elegir otra duración (antes existían 30 min, 1:30 y 2hs).
            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo);

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                    new TimeSpan(10, 0, 0), new TimeSpan(10, 30, 0), LogicaTurnoDia.ModalidadDia));

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                    new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), LogicaTurnoDia.ModalidadDia));
        }

        [TestMethod]
        public void RegistrarAlquiler_ModalidadMensual_RegistraUnaInstanciaPorSemanaDentroDelRango()
        {
            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo);

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadMensual);

            var fechaFinEsperada = logica.CalcularFechaFin(LogicaTurnoDia.ModalidadMensual, fecha);

            Assert.AreEqual(TurnoReservado.ModalidadFijo, turnoRepo.TurnoRegistrado!.Modalidad);
            Assert.AreEqual(fechaFinEsperada, turnoRepo.TurnoRegistrado.FechaFin);
            Assert.IsGreaterThan(1, turnoRepo.InstanciasRegistradas!.Count);
            Assert.IsTrue(turnoRepo.InstanciasRegistradas.All(i => i.Fecha >= fecha.Date && i.Fecha <= fechaFinEsperada));
        }

        [TestMethod]
        public void RegistrarAlquiler_ModalidadMensual_ReutilizaLaMismaFranjaParaTodasLasInstancias()
        {
            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo);

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadMensual);

            var instancias = turnoRepo.InstanciasRegistradas!;
            Assert.IsGreaterThan(1, instancias.Count); // hay varias instancias (una por semana)

            Assert.IsTrue(instancias.All(i => i.IdHorario == instancias[0].IdHorario));
        }

        [TestMethod]
        public void RegistrarAlquiler_UsaLaFranjaFijaDeMadrugada()
        {
            var domingo = ProximoDia(DayOfWeek.Sunday);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var horarioCanchaRepo = CrearHorarioCanchaRepoAbierto();
            var logica = CrearLogica(turnoRepo, canchaRepo, horarioCanchaRepo: horarioCanchaRepo);

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, domingo,
                new TimeSpan(1, 0, 0), new TimeSpan(2, 0, 0), LogicaTurnoDia.ModalidadAnual);

            var horarios = logica.ObtenerHorarios(IdCanchaValida, domingo);

            Assert.HasCount(1, horarios.Where(h => h.Horario == "01:00 - 02:00"));
            Assert.IsFalse(horarios.Single(h => h.Horario == "01:00 - 02:00").Disponible);
        }

        // CancelarTurno

        [TestMethod]
        public void CancelarTurno_CasosInvalidos_LanzaArgumentException()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CrearLogica().CancelarTurno(0));

            Assert.ThrowsExactly<ArgumentException>(() =>
                CrearLogica().CancelarTurno(999));

            var turnoRepoCancelada = new TurnoDíaRepositoryFake();
            turnoRepoCancelada.CargarInstancia(new InstanciaTurno { IdInstancia = 1, Fecha = DateTime.Today.AddDays(1), Estado = InstanciaTurno.EstadoCancelada });
            Assert.ThrowsExactly<ArgumentException>(() =>
                CrearLogica(turnoRepoCancelada).CancelarTurno(1));

            // No se puede cancelar retroactivamente un turno cuya fecha ya pasó
            var turnoRepoPasado = new TurnoDíaRepositoryFake();
            turnoRepoPasado.CargarInstancia(new InstanciaTurno { IdInstancia = 1, Fecha = DateTime.Today.AddDays(-1), Estado = InstanciaTurno.EstadoActiva });
            Assert.ThrowsExactly<ArgumentException>(() =>
                CrearLogica(turnoRepoPasado).CancelarTurno(1));
        }

        [TestMethod]
        public void CancelarTurnoFijoDesdeFecha_MantieneVisiblesInstanciasActivasAnteriores()
        {
            var turno = new TurnoReservado
            {
                IdTurno = 10,
                IdCliente = IdClienteValido,
                Modalidad = TurnoReservado.ModalidadFijo,
                Estado = TurnoReservado.EstadoActivo
            };
            var fechaAnterior = DateTime.Today.AddDays(1);
            var fechaCorte = DateTime.Today.AddDays(8);
            var fechaPosterior = DateTime.Today.AddDays(15);
            var instancias = new[]
            {
                new InstanciaTurno { IdInstancia = 1, Fecha = fechaAnterior, Estado = InstanciaTurno.EstadoActiva, TurnoReservado = turno },
                new InstanciaTurno { IdInstancia = 2, Fecha = fechaCorte, Estado = InstanciaTurno.EstadoActiva, TurnoReservado = turno },
                new InstanciaTurno { IdInstancia = 3, Fecha = fechaPosterior, Estado = InstanciaTurno.EstadoActiva, TurnoReservado = turno }
            };
            turno.Instancias = instancias;

            var turnoRepo = new TurnoDíaRepositoryFake();
            foreach (var instancia in instancias)
                turnoRepo.CargarInstancia(instancia);

            CrearLogica(turnoRepo).CancelarTurno(2, IdEmpleadoValido);

            var visibles = turnoRepo.ObtenerInstanciasPorCliente(IdClienteValido);

            Assert.HasCount(1, visibles);
            Assert.AreEqual(1, visibles[0].IdInstancia);
            Assert.AreEqual(InstanciaTurno.EstadoActiva, instancias[0].Estado);
            Assert.AreEqual(InstanciaTurno.EstadoCancelada, instancias[1].Estado);
            Assert.AreEqual(InstanciaTurno.EstadoCancelada, instancias[2].Estado);
            Assert.AreEqual(TurnoReservado.EstadoActivo, turno.Estado);
            Assert.HasCount(1, turnoRepo.ObtenerInstanciasPorFecha(fechaAnterior));
        }

        [TestMethod]
        public void CancelarTurnoFijoDesdePrimeraFecha_MarcaCanceladaLaCabeceraSinInstanciasActivas()
        {
            var turno = new TurnoReservado
            {
                IdTurno = 11,
                IdCliente = IdClienteValido,
                Modalidad = TurnoReservado.ModalidadFijo,
                Estado = TurnoReservado.EstadoActivo
            };
            var instancias = new[]
            {
                new InstanciaTurno { IdInstancia = 4, Fecha = DateTime.Today.AddDays(1), Estado = InstanciaTurno.EstadoActiva, TurnoReservado = turno },
                new InstanciaTurno { IdInstancia = 5, Fecha = DateTime.Today.AddDays(8), Estado = InstanciaTurno.EstadoActiva, TurnoReservado = turno }
            };
            turno.Instancias = instancias;

            var turnoRepo = new TurnoDíaRepositoryFake();
            foreach (var instancia in instancias)
                turnoRepo.CargarInstancia(instancia);

            CrearLogica(turnoRepo).CancelarTurno(4, IdEmpleadoValido);

            Assert.AreEqual(TurnoReservado.EstadoCancelado, turno.Estado);
            Assert.IsEmpty(turnoRepo.ObtenerInstanciasPorCliente(IdClienteValido));
            Assert.HasCount(2, turnoRepo.ObtenerInstanciasPorCliente(IdClienteValido, incluirCancelados: true));
        }

        // Horarios que ya pasaron o están en curso (se compara contra la hora actual)

        [TestMethod]
        public void RegistrarAlquiler_HorarioEnCursoHoy_LanzaArgumentException()
        {
            // Son las 16:30: el turno de las 16:00 ya está en curso
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo, ahora: HoyA(16, 30));

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, DateTime.Today,
                    new TimeSpan(16, 0, 0), new TimeSpan(17, 0, 0), LogicaTurnoDia.ModalidadDia));
            Assert.IsNull(turnoRepo.InstanciasRegistradas);
        }

        [TestMethod]
        public void RegistrarAlquiler_HorarioQueYaPasoHoy_LanzaArgumentException()
        {
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo, ahora: HoyA(16, 30));

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, DateTime.Today,
                    new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadDia));
            Assert.IsNull(turnoRepo.InstanciasRegistradas);
        }

        [TestMethod]
        public void RegistrarAlquiler_HorarioQueEmpiezaJustoAhora_LanzaArgumentException()
        {
            // A las 16:00 en punto el turno de las 16:00 ya empezó
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo, ahora: HoyA(16, 0));

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, DateTime.Today,
                    new TimeSpan(16, 0, 0), new TimeSpan(17, 0, 0), LogicaTurnoDia.ModalidadDia));
        }

        [TestMethod]
        public void RegistrarAlquiler_HorarioFuturoHoy_SeRegistra()
        {
            // Son las 16:30: el turno de las 17:00 todavía no empezó
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo, ahora: HoyA(16, 30));

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, DateTime.Today,
                new TimeSpan(17, 0, 0), new TimeSpan(18, 0, 0), LogicaTurnoDia.ModalidadDia);

            Assert.HasCount(1, turnoRepo.InstanciasRegistradas!);
            Assert.AreEqual(new TimeSpan(17, 0, 0), turnoRepo.InstanciasRegistradas![0].HorarioCancha.HoraInicio);
        }

        [TestMethod]
        public void RegistrarAlquiler_HoraYaPasadaPeroEnFechaFutura_SeRegistra()
        {
            // Que a las 16:30 de hoy "las 10:00" ya haya pasado no impide reservar las 10:00 de mañana
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            var logica = CrearLogica(turnoRepo, canchaRepo, ahora: HoyA(16, 30));

            logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, DateTime.Today.AddDays(1),
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), LogicaTurnoDia.ModalidadDia);

            Assert.HasCount(1, turnoRepo.InstanciasRegistradas!);
        }

        [TestMethod]
        public void ObtenerHorarios_Hoy_NoListaLosHorariosQueYaPasaronOEstanEnCurso()
        {
            // Son las 16:30: no deben aparecer ni el de las 16:00 (en curso) ni turnos que empiecen a y media
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo, ahora: HoyA(16, 30));

            var horarios = logica.ObtenerHorarios(IdCanchaValida, DateTime.Today);

            Assert.IsFalse(horarios.Any(h => h.Horario == "08:00 - 09:00"));
            Assert.IsFalse(horarios.Any(h => h.Horario == "16:00 - 17:00"));
            Assert.IsFalse(horarios.Any(h => h.Horario == "16:30 - 17:30"));
            Assert.IsTrue(horarios.All(h => h.HoraInicio > new TimeSpan(16, 30, 0)));
            Assert.AreEqual("17:00 - 18:00", horarios.First().Horario);
            Assert.HasCount(10, horarios);
            Assert.IsTrue(horarios.All(h => h.Disponible));
        }

        [TestMethod]
        public void ObtenerHorarios_Hoy_FueraDelHorarioDeLaCancha_DevuelveListaVacia()
        {
            // A las 03:00 ya terminaron también las franjas posteriores a medianoche.
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo, ahora: HoyA(27, 0));

            Assert.HasCount(0, logica.ObtenerHorarios(IdCanchaValida, DateTime.Today));
        }

        [TestMethod]
        public void ObtenerHorarios_FechaFutura_ListaTodosLosHorariosAunqueSeaTarde()
        {
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo, ahora: HoyA(23, 0));

            var horarios = logica.ObtenerHorarios(IdCanchaValida, DateTime.Today.AddDays(1));

            Assert.HasCount(19, horarios);
            Assert.AreEqual("08:00 - 09:00", horarios.First().Horario);
        }

        // ObtenerHorarios

        [TestMethod]
        public void ObtenerHorarios_ValidaCanchaYGeneraFranjasConOcupadas()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CrearLogica().ObtenerHorarios(IdCanchaValida, DateTime.Today.AddDays(1)));

            var fecha = DateTime.Today.AddDays(1);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var turnoRepo = new TurnoDíaRepositoryFake();
            turnoRepo.CargarInstancia(new InstanciaTurno
            {
                IdInstancia = 1,
                IdCancha = IdCanchaValida,
                Fecha = fecha,
                Estado = InstanciaTurno.EstadoActiva,
                HorarioCancha = new HorarioCancha { HoraInicio = new TimeSpan(10, 0, 0), HoraFin = new TimeSpan(11, 0, 0) }
            });
            var logica = CrearLogica(turnoRepo, canchaRepo);

            var horarios = logica.ObtenerHorarios(IdCanchaValida, fecha);

            Assert.HasCount(19, horarios);
            var franjaOcupada = horarios.Single(h => h.Horario == "10:00 - 11:00");
            Assert.IsFalse(franjaOcupada.Disponible);
            Assert.AreEqual(18, horarios.Count(h => h.Disponible));
        }

        [TestMethod]
        public void ObtenerHorarios_CanchasDistintasCompartenLaMismaAgendaFija()
        {
            var fecha = ProximoDia(DayOfWeek.Monday);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva(1), CrearCanchaActiva(2));
            var turnoRepo = new TurnoDíaRepositoryFake();
            turnoRepo.CargarInstancia(new InstanciaTurno
            {
                IdCancha = 1,
                Fecha = fecha,
                Estado = InstanciaTurno.EstadoActiva,
                HorarioCancha = new HorarioCancha
                {
                    HoraInicio = TimeSpan.FromHours(10),
                    HoraFin = TimeSpan.FromHours(11)
                }
            });
            var logica = CrearLogica(turnoRepo, canchaRepo);

            var horariosCancha1 = logica.ObtenerHorarios(1, fecha);
            var horariosCancha2 = logica.ObtenerHorarios(2, fecha);

            Assert.HasCount(19, horariosCancha1);
            Assert.HasCount(19, horariosCancha2);
            CollectionAssert.AreEqual(
                horariosCancha1.Select(h => h.HoraInicio).ToList(),
                horariosCancha2.Select(h => h.HoraInicio).ToList());
            Assert.IsFalse(horariosCancha1.Single(h => h.HoraInicio == TimeSpan.FromHours(10)).Disponible);
            Assert.IsTrue(horariosCancha2.Single(h => h.HoraInicio == TimeSpan.FromHours(10)).Disponible);
        }

        [TestMethod]
        public void ObtenerHorarios_UltimaFranjaFinalizaALasTres()
        {
            var fecha = ProximoDia(DayOfWeek.Monday);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo);

            var horarios = logica.ObtenerHorarios(IdCanchaValida, fecha);
            var ultimoHorario = horarios.Last();

            Assert.AreEqual(TimeSpan.FromHours(26), ultimoHorario.HoraInicio);
            Assert.AreEqual(TimeSpan.FromHours(27), ultimoHorario.HoraFin);
            Assert.AreEqual("02:00 - 03:00", ultimoHorario.Horario);
        }

        [TestMethod]
        public void RegistrarAlquiler_AntesDeLasOcho_LanzaArgumentException()
        {
            var fecha = ProximoDia(DayOfWeek.Monday);
            var canchaRepo = new CanchaRepositoryFake();
            canchaRepo.Cargar(CrearCanchaActiva());
            var logica = CrearLogica(canchaRepo: canchaRepo);

            Assert.ThrowsExactly<ArgumentException>(() =>
                logica.RegistrarAlquiler(IdClienteValido, IdEmpleadoValido, IdCanchaValida, fecha,
                    new TimeSpan(7, 0, 0), new TimeSpan(8, 0, 0), LogicaTurnoDia.ModalidadDia));
        }

        // CalcularFechaFin / CalcularCantidadTurnos

        [TestMethod]
        public void CalcularFechaFinYCantidadTurnos_PorModalidad()
        {
            var logica = CrearLogica();

            var casos = new (string Modalidad, DateTime Inicio, DateTime FinEsperado, int CantidadEsperada)[]
            {
                (LogicaTurnoDia.ModalidadDia, new DateTime(2026, 3, 10), new DateTime(2026, 3, 10), 1),
                (LogicaTurnoDia.ModalidadMensual, new DateTime(2026, 1, 1), new DateTime(2026, 2, 1), 5),
                (LogicaTurnoDia.ModalidadAnual, new DateTime(2026, 3, 10), new DateTime(2027, 3, 10), 53),
            };

            foreach (var caso in casos)
            {
                Assert.AreEqual(caso.FinEsperado, logica.CalcularFechaFin(caso.Modalidad, caso.Inicio));
                Assert.AreEqual(caso.CantidadEsperada, logica.CalcularCantidadTurnos(caso.Modalidad, caso.Inicio));
            }
        }
    }

    internal sealed class TurnoDíaRepositoryFake : ITurnoDíaRepository
    {
        private readonly List<InstanciaTurno> _instancias = new();

        public TurnoReservado? TurnoRegistrado { get; private set; }
        public List<InstanciaTurno>? InstanciasRegistradas { get; private set; }
        public (int IdInstancia, DateTime FechaDesde)? CancelacionDesdeInstancia { get; private set; }

        public void CargarInstancia(InstanciaTurno instancia) => _instancias.Add(instancia);

        public bool EstaDisponible(int idCancha, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
            => !_instancias.Any(i =>
                i.IdCancha == idCancha &&
                i.Fecha.Date == fecha.Date &&
                i.Estado == InstanciaTurno.EstadoActiva &&
                i.HorarioCancha.HoraInicio < horaFin &&
                horaInicio < i.HorarioCancha.HoraFin);

        public void RegistrarAlquiler(TurnoReservado turno, List<InstanciaTurno> instancias)
        {
            TurnoRegistrado = turno;
            InstanciasRegistradas = instancias;

            foreach (var instancia in instancias)
            {
                instancia.TurnoReservado = turno;
            }

            _instancias.AddRange(instancias);
        }

        public List<InstanciaTurno> ObtenerInstanciasPorFecha(DateTime fecha, int? idCancha = null)
            => _instancias
                .Where(i => i.Fecha.Date == fecha.Date)
                .Where(i => i.Estado == InstanciaTurno.EstadoActiva)
                .Where(i => i.TurnoReservado == null || i.TurnoReservado.Estado == TurnoReservado.EstadoActivo)
                .Where(i => !idCancha.HasValue || i.IdCancha == idCancha.Value)
                .ToList();

        public List<InstanciaTurno> ObtenerInstanciasPorCliente(int idCliente, bool incluirCancelados = false)
            => _instancias
                .Where(i => i.TurnoReservado != null && i.TurnoReservado.IdCliente == idCliente)
                .Where(i => incluirCancelados ||
                    (i.Estado == InstanciaTurno.EstadoActiva && i.TurnoReservado.Estado == TurnoReservado.EstadoActivo))
                .ToList();

        public InstanciaTurno? ObtenerInstanciaPorId(int idInstancia)
            => _instancias.FirstOrDefault(i => i.IdInstancia == idInstancia);

        public void CancelarInstancia(int idInstancia, int idEmpleadoCancelo)
        {
            var instancia = _instancias.FirstOrDefault(i => i.IdInstancia == idInstancia);
            if (instancia != null)
                instancia.Estado = InstanciaTurno.EstadoCancelada;
        }

        public void CancelarTurnoDesdeInstancia(int idInstancia, DateTime fechaDesde, int idEmpleadoCancelo)
        {
            CancelacionDesdeInstancia = (idInstancia, fechaDesde);
            var instancia = _instancias.FirstOrDefault(i => i.IdInstancia == idInstancia);
            if (instancia?.TurnoReservado == null)
                return;

            foreach (var futura in instancia.TurnoReservado.Instancias.Where(i =>
                i.Fecha >= fechaDesde.Date && i.Estado == InstanciaTurno.EstadoActiva))
            {
                futura.Estado = InstanciaTurno.EstadoCancelada;
            }

            instancia.TurnoReservado.Estado = instancia.TurnoReservado.Instancias.Any(i =>
                i.Estado == InstanciaTurno.EstadoActiva)
                ? TurnoReservado.EstadoActivo
                : TurnoReservado.EstadoCancelado;
        }
    }

    internal sealed class CanchaRepositoryFake : ICanchaRepository
    {
        private readonly List<Cancha> _canchas = new();

        public void Cargar(params Cancha[] canchas) => _canchas.AddRange(canchas);

        public List<Cancha> ObtenerTodas(bool? activa = true)
            => _canchas.Where(c => !activa.HasValue || c.Activa == activa.Value).ToList();

        public Cancha? ObtenerPorId(int idCancha) => _canchas.FirstOrDefault(c => c.IdCancha == idCancha);

        public List<Cancha> ObtenerActivas() => _canchas.Where(c => c.Activa).ToList();

        // El nombre debe ser único entre todas las canchas (activas o no), igual que CanchaRepository.ExisteNombre
        public bool ExisteNombre(string nombre, int? idCanchaExcluir = null)
            => _canchas.Any(c =>
                c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
                (!idCanchaExcluir.HasValue || c.IdCancha != idCanchaExcluir.Value));

        public void Agregar(Cancha cancha) => _canchas.Add(cancha);

        public void Modificar(Cancha cancha)
        {
            var existente = ObtenerPorId(cancha.IdCancha);
            if (existente == null) return;

            existente.Nombre = cancha.Nombre;
            existente.Activa = cancha.Activa;
        }

        public void CambiarEstado(int idCancha, bool nuevoEstado)
        {
            var cancha = ObtenerPorId(idCancha);
            if (cancha != null)
                cancha.Activa = nuevoEstado;
        }
    }

    internal sealed class ClienteRepositoryFake : IClienteRepository
    {
        private readonly List<Cliente> _clientes = new();

        public bool BuscarFueLlamado { get; private set; }

        public void Cargar(params Cliente[] clientes) => _clientes.AddRange(clientes);

        public List<Cliente> ObtenerTodos() => _clientes.ToList();

        public Cliente? ObtenerPorId(int id) => _clientes.FirstOrDefault(c => c.IdCliente == id);

        public List<Cliente> Buscar(string texto)
        {
            BuscarFueLlamado = true;
            texto = texto?.Trim().ToLower() ?? string.Empty;

            return _clientes
                .Where(c =>
                    c.Persona.Nombre.ToLower().Contains(texto) ||
                    c.Persona.Apellido.ToLower().Contains(texto) ||
                    (c.Persona.Dni != null && c.Persona.Dni.ToLower().Contains(texto)) ||
                    c.Email.ToLower().Contains(texto))
                .ToList();
        }

        public void Agregar(Cliente cliente) => _clientes.Add(cliente);

        public void Modificar(Cliente cliente) { }

        public void Bajalogica(int id) { }

        public Persona? BuscarPersonaPorDni(string dni) => null;
    }

    internal sealed class HorarioCanchaRepositoryFake : IHorarioCanchaRepository
    {
        private readonly List<HorarioCancha> _horarios;

        public HorarioCanchaRepositoryFake(List<HorarioCancha>? tablaHorariosCancha = null)
        {
            _horarios = tablaHorariosCancha ?? new List<HorarioCancha>();
        }

        public void Cargar(params HorarioCancha[] horarios) => _horarios.AddRange(horarios);

        public List<HorarioCancha> ObtenerPorDia(string diaSemana, bool activo = true)
            => _horarios
                .Where(h => h.DiaSemana == diaSemana && h.Activo == activo)
                .OrderBy(h => h.HoraInicio)
                .ToList();

        public HorarioCancha? ObtenerPorFranja(string diaSemana, TimeSpan horaInicio, TimeSpan horaFin)
            => _horarios.FirstOrDefault(h =>
                h.DiaSemana == diaSemana && h.HoraInicio == horaInicio && h.HoraFin == horaFin && h.Activo);
    }
}
