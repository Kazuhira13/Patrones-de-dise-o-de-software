
using static Patrones_de_diseño_de_software.Abstract_Builder;
using static Patrones_de_diseño_de_software.Adapter;
using static Patrones_de_diseño_de_software.Bridge;
using static Patrones_de_diseño_de_software.Builder;
using static Patrones_de_diseño_de_software.Composite;
using static Patrones_de_diseño_de_software.Factory_Method;
using static Patrones_de_diseño_de_software.Prototype;


//Aplicación al proyecto Clínica Dental 1. Factory Method
NotificadorFactory factory;

if (tipo == "EMAIL")
    factory = new EmailFactory();
else
    factory = new SmsFactory();

INotificador notificador = factory.CrearNotificador();
notificador.Enviar("Recordatorio de cita dental");

//2. Abstract Builder
ICitaBuilder builder = new CitaNormalBuilder();

builder.AgregarPaciente(1);
builder.AgregarOdontologo(3);
builder.AgregarFecha(DateTime.Now.AddDays(2));
builder.AgregarMotivo("Limpieza dental");

Cita cita = builder.ObtenerCita();

//3. Builder
Cita nuevaCita = new CitaBuilder()
    .ConPaciente(idPaciente)
    .ConOdontologo(idOdontologo)
    .ConFecha(fechaCita)
    .ConMotivo("Evaluación general")
    .Build();

//4. Prototype
Tratamiento tratamientoBase = ObtenerTratamientoBase();

Tratamiento tratamientoNuevo = tratamientoBase.Clonar();
tratamientoNuevo.Precio = 350;
tratamientoNuevo.Nombre = "Limpieza dental profunda";

//5. Singleton
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

//6. Adapter
INotificador notificador = new SmsAdapter(servicioSmsExterno);
notificador.Enviar(telefonoPaciente, "Recordatorio de cita");

//7. Bridge
Notificacion notificacion = new RecordatorioCita(new CanalSms());
notificacion.Enviar();

//8. Composite
GrupoMenu menuPrincipal = new GrupoMenu { Nombre = "Menú principal" };

menuPrincipal.Agregar(new OpcionMenu { Nombre = "Pacientes" });
menuPrincipal.Agregar(new OpcionMenu { Nombre = "Citas" });
menuPrincipal.Agregar(new OpcionMenu { Nombre = "Tratamientos" });

menuPrincipal.Mostrar();