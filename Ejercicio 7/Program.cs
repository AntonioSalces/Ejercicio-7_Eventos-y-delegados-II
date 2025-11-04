using System;
using EjercicioOne;
using EjercicioTwo;
using EjercicioThree;
using EjercicioFour;
using EjercicioFive;
using EjercicioSix;

/*Ejercicio 1: Sistema de Gestión de Proceso de Producción
Crea una clase ProcesoProduccion que simule la producción de un producto y emita el
evento ProduccionCompletada al finalizar cada proceso. Usa TransmisionEventArgs para
incluir detalles como el nombre del producto y el tiempo de producción. Implementa las
clases ServicioNotificacion y ServicioRegistroProduccion:
• ServicioNotificacion enviará una notificación al usuario.
• ServicioRegistroProduccion guardará un registro del proceso completado.*/
namespace EjercicioOne
{
    public class TransmisionEventArgs : EventArgs
    {
        public string Nombre { get; set; }
        public TimeSpan TiempoProduccion { get; set; }
    }

    public class ProcesoProduccion
    {
        public event EventHandler<TransmisionEventArgs> ProduccionEnProceso;

        protected virtual void OnProduccionTerminada(TransmisionEventArgs e)
        {
            if (ProduccionEnProceso != null)
            {
                ProduccionEnProceso(this, e);
            }
        }

        public void ProduccionCompletada(string nombre, TimeSpan tiempoProduccion)
        {
            Console.WriteLine($"[Produccion Completada] Procesando producto {nombre} en un total de {tiempoProduccion} horas");
            OnProduccionTerminada(new TransmisionEventArgs { Nombre = nombre, TiempoProduccion = tiempoProduccion });
        }
    }

    public class ServicioNotificacion
    {
        public void EnviarNotificacionVenta(object s, TransmisionEventArgs e)
        {
            Console.WriteLine($"[Servicio de notificación] Se realizó una produccion de {e.Nombre} en {e.TiempoProduccion}");
        }
    }

    public class ServicioRegistro
    {
        public void RegistrarVenta(object s, TransmisionEventArgs e)
        {
            Console.WriteLine($"[Servicio de registro] Registro: {e.Nombre}. Tiempo: {e.TiempoProduccion}");
        }
    }

    public static class EjercicioUno
    {
        public static void Ejecutar()
        {
            var proceso = new ProcesoProduccion();
            var notificacion = new ServicioNotificacion();
            var registro = new ServicioRegistro();
            proceso.ProduccionEnProceso += notificacion.EnviarNotificacionVenta;
            proceso.ProduccionEnProceso += registro.RegistrarVenta;
            proceso.ProduccionCompletada("Camiseta Betis", TimeSpan.FromHours(3.5));
            proceso.ProduccionCompletada("Bandera Betis", TimeSpan.FromHours(5.2));
            proceso.ProduccionCompletada("Benderin Betis", TimeSpan.FromHours(2.8));
        }
    }
}


/*Ejercicio 2: Sistema de Gestión de Eventos para una Plataforma de Videos en Streaming
Implementa una clase ControlTransmision que emita el evento TransmisionFinalizada al
completar una transmisión en vivo. Usa TransmisionEventArgs para incluir el título del
evento y la duración. Implementa las clases ServicioNotificacionUsuario y
ServicioRegistroEventos:
• ServicioNotificacionUsuario enviará una notificación a los usuarios sobre la
finalización de la transmisión.
• ServicioRegistroEventos registrará la información en el sistema.*/
namespace EjercicioTwo
{
    public class TransmisionEventArgs : EventArgs
    {
        public string Titulo { get; set; }
        public TimeSpan TiempoTransmision { get; set; }
    }

    public class ControlTransmision
    {
        public event EventHandler<TransmisionEventArgs> TransmisionEntransmision;

        protected virtual void OnTransmisionTerminada(TransmisionEventArgs e)
        {
            if (TransmisionEntransmision != null)
            {
                TransmisionEntransmision(this, e);
            }
        }

        public void TransmisionCompletada(string nombre, TimeSpan tiempoTransmision)
        {
            Console.WriteLine($"[Transmisión Completada] Partido: {nombre}. Duración {tiempoTransmision} horas");
            OnTransmisionTerminada(new TransmisionEventArgs { Titulo = nombre, TiempoTransmision = tiempoTransmision });
        }
    }

    public class ServicioNotificacionUsuario
    {
        public void EnviarNotificacionTransmision(object s, TransmisionEventArgs e)
        {
            Console.WriteLine($"[Servicio de notificación] Se juega el partido de {e.Titulo} en {e.TiempoTransmision}");
        }
    }

    public class ServicioRegistroEventos
    {
        public void RegistrarTransmision(object s, TransmisionEventArgs e)
        {
            Console.WriteLine($"[Servicio de registro] Partido: {e.Titulo}. Tiempo: {e.TiempoTransmision}");
        }
    }

    public static class EjercicioDos
    {
        public static void Ejecutar()
        {
            var transmision = new ControlTransmision();
            var notificacion = new ServicioNotificacionUsuario();
            var registro = new ServicioRegistroEventos();
            transmision.TransmisionEntransmision += notificacion.EnviarNotificacionTransmision;
            transmision.TransmisionEntransmision += registro.RegistrarTransmision;
            transmision.TransmisionCompletada("Betis - Valencia", TimeSpan.FromHours(3.0));
            transmision.TransmisionCompletada("Sevilla - Betis", TimeSpan.FromHours(2.0));
            transmision.TransmisionCompletada("Palma del Río - Betis", TimeSpan.FromHours(1.5));
        }
    }
}

/*Ejercicio 3: Sistema de Gestión de Pedidos y Confirmaciones en un Restaurante
Diseña una clase GestorPedidos que gestione pedidos de un restaurante. Cuando un
pedido se confirma, debe emitir el evento PedidoConfirmado. Usa PedidoEventArgs
para incluir detalles del pedido, como el nombre del cliente y los detalles de los artículos.
Implementa las clases ServicioCocina y ServicioNotificacionCliente:
• ServicioCocina recibe el evento y empieza a preparar el pedido.
• ServicioNotificacionCliente notifica al cliente que el pedido ha sido confirmado.*/
namespace EjercicioThree
{
    public class PedidoEventArgs : EventArgs
    {
        public string NombreCliente { get; set; }
        public string DetallesArticulos { get; set; }
    }

    public class GestorPedidos
    {
        public event EventHandler<PedidoEventArgs> PedidoConfirmado;

        protected virtual void OnPedidoConfirmado(PedidoEventArgs e)
        {
            if (PedidoConfirmado != null)
            {
                PedidoConfirmado(this, e);
            }
        }

        public void ConfirmarPedido(string nombreCliente, string detallesArticulos)
        {
            Console.WriteLine($"[Confirmación pedido] Pedido confirmado para {nombreCliente}: {detallesArticulos}");
            OnPedidoConfirmado(new PedidoEventArgs { NombreCliente = nombreCliente, DetallesArticulos = detallesArticulos });
        }
    }

    public class ServicioCocina
    {
        public void PrepararPedido(object sender, PedidoEventArgs e)
        {
            Console.WriteLine($"[Servicio Cocina] Preparando pedido de {e.NombreCliente}: {e.DetallesArticulos}");
        }
    }

    public class ServicioNotificacionCliente
    {
        public void NotificarCliente(object sender, PedidoEventArgs e)
        {
            Console.WriteLine($"[Servicio Notificación] Hola {e.NombreCliente}, tu pedido ha sido confirmado.");
        }
    }

    public static class EjercicioTres
    {
        public static void Ejecutar()
        {
            var gestor = new GestorPedidos();
            var cocina = new ServicioCocina();
            var notificacion = new ServicioNotificacionCliente();
            gestor.PedidoConfirmado += cocina.PrepararPedido;
            gestor.PedidoConfirmado += notificacion.NotificarCliente;
            gestor.ConfirmarPedido("Juan Pérez", "Bocadillo del Betis y cerveza fría");
            gestor.ConfirmarPedido("Ana Gómez", "Ensalada verde y tarta del Betis");
            gestor.ConfirmarPedido("Luis Martínez", "Hamburguesa Betis y patatas fritas");
        }
    }
}

/*Ejercicio 4: Sistema de Monitoreo de Stock en un Almacén
Crea una clase ControlStock que verifique los niveles de stock de productos y emita el
evento StockBajo cuando el nivel esté por debajo de un mínimo. Usa StockEventArgs
para incluir el nombre del producto y el nivel actual. Implementa las clases
ServicioPedidoReposicion y ServicioAlertaStock:
• ServicioPedidoReposicion recibe el evento y genera un pedido de reposición.
• ServicioAlertaStock envía una alerta al sistema.*/
namespace EjercicioFour
{
    public class StockEventArgs : EventArgs
    {
        public string NombreProducto { get; set; }
        public int NivelActual { get; set; }
    }

    public class ControlStock
    {
        public event EventHandler<StockEventArgs> StockBajo;

        protected virtual void OnStockBajo(StockEventArgs e)
        {
            if (StockBajo != null)
                StockBajo(this, e);
        }

        public void VerificarStock(string nombreProducto, int nivelActual, int nivelMinimo)
        {
            Console.WriteLine($"[Verificar stock] Verificando stock de {nombreProducto}: nivel actual {nivelActual}");
            if (nivelActual < nivelMinimo)
            {
                Console.WriteLine($"*** ALERTA: Stock bajo para {nombreProducto} ***");
                OnStockBajo(new StockEventArgs { NombreProducto = nombreProducto, NivelActual = nivelActual });
            }
        }
    }

    public class ServicioPedidoReposicion
    {
        public void GenerarPedidoReposicion(object sender, StockEventArgs e)
        {
            Console.WriteLine($"[Servicio Pedido] Generando pedido de reposición para {e.NombreProducto} (nivel actual: {e.NivelActual})");
        }
    }

    public class ServicioAlertaStock
    {
        public void EnviarAlertaStock(object sender, StockEventArgs e)
        {
            Console.WriteLine($"[Servicio Alerta] Alerta de stock bajo para {e.NombreProducto} con nivel {e.NivelActual}");
        }
    }

    public static class EjercicioCuatro
    {
        public static void Ejecutar()
        {
            var controlStock = new ControlStock();
            var pedidoReposicion = new ServicioPedidoReposicion();
            var alertaStock = new ServicioAlertaStock();
            controlStock.StockBajo += pedidoReposicion.GenerarPedidoReposicion;
            controlStock.StockBajo += alertaStock.EnviarAlertaStock;
            controlStock.VerificarStock("Camisetas Betis", 5, 10);
            controlStock.VerificarStock("Balones oficiales", 15, 10);
            controlStock.VerificarStock("Bufandas Betis", 2, 5);
        }
    }
}

/*Ejercicio 5: Sistema de Reserva de Habitaciones y Notificación
Implementa un sistema de reservas de habitaciones en un hotel. La clase
GestorReservas debe emitir el evento ReservaConfirmada cuando una reserva es
confirmada. Usa ReservaEventArgs para incluir el nombre del cliente, el tipo de
habitación y las fechas. Crea dos clases:
• ServicioLimpieza recibe el evento y programa la limpieza de la habitación.
• ServicioNotificacionCliente envía una confirmación al cliente.*/
namespace EjercicioFive
{
    public class ReservaEventArgs : EventArgs
    {
        public string NombreCliente { get; set; }
        public string TipoHabitacion { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
    }

    public class GestorReservas
    {
        public event EventHandler<ReservaEventArgs> ReservaConfirmada;

        protected virtual void OnReservaConfirmada(ReservaEventArgs e)
        {
            if (ReservaConfirmada != null)
                ReservaConfirmada(this, e);
        }

        public void ConfirmarReserva(string nombreCliente, string tipoHabitacion, DateTime fechaEntrada, DateTime fechaSalida)
        {
            Console.WriteLine($"[Reserva Confirmada] {nombreCliente} reservó {tipoHabitacion} del {fechaEntrada:d} al {fechaSalida:d}");
            OnReservaConfirmada(new ReservaEventArgs
            {
                NombreCliente = nombreCliente,
                TipoHabitacion = tipoHabitacion,
                FechaEntrada = fechaEntrada,
                FechaSalida = fechaSalida
            });
        }
    }

    public class ServicioLimpieza
    {
        public void ProgramarLimpieza(object sender, ReservaEventArgs e)
        {
            Console.WriteLine($"[Servicio Limpieza] Programando limpieza para habitación {e.TipoHabitacion} reservada por {e.NombreCliente}");
        }
    }

    public class ServicioNotificacionCliente
    {
        public void EnviarConfirmacion(object sender, ReservaEventArgs e)
        {
            Console.WriteLine($"[Servicio Notificación] Hola {e.NombreCliente}, tu reserva de {e.TipoHabitacion} está confirmada del {e.FechaEntrada:d} al {e.FechaSalida:d}.");
        }
    }

    public static class EjercicioCinco
    {
        public static void Ejecutar()
        {
            var gestor = new GestorReservas();
            var limpieza = new ServicioLimpieza();
            var notificacion = new ServicioNotificacionCliente();
            gestor.ReservaConfirmada += limpieza.ProgramarLimpieza;
            gestor.ReservaConfirmada += notificacion.EnviarConfirmacion;
            gestor.ConfirmarReserva("Juan Pérez", "Suite Betis", new DateTime(2025, 11, 10), new DateTime(2025, 11, 15));
            gestor.ConfirmarReserva("Ana Gómez", "Doble Betis", new DateTime(2025, 12, 1), new DateTime(2025, 12, 4));
            gestor.ConfirmarReserva("Luis Martínez", "Individual Betis", new DateTime(2025, 12, 20), new DateTime(2025, 12, 22));
        }
    }
}

/*Ejercicio 6: Sistema de Gestión de Incidencias en un Servicio de Atención al Cliente
Diseña un sistema que gestione incidencias reportadas por los clientes. Crea la clase
GestorIncidencias, que emitirá el evento IncidenciaReportada cada vez que un cliente
reporte un problema. Usa IncidenciaEventArgs para incluir detalles como el ID de la
incidencia, el cliente y la descripción del problema. Implementa las siguientes clases
receptoras:
• ServicioTecnico que se encargará de clasificar y asignar la incidencia a un técnico
disponible.
• ServicioNotificacionCliente que notificará al cliente sobre el estado de su
incidencia.
• ServicioRegistroIncidencias que registrará la incidencia en una base de datos
ficticia.*/
namespace EjercicioSix
{
    public class IncidenciaEventArgs : EventArgs
    {
        public int IdIncidencia { get; set; }
        public string Cliente { get; set; }
        public string Descripcion { get; set; }
    }

    public class GestorIncidencias
    {
        public event EventHandler<IncidenciaEventArgs> IncidenciaReportada;

        protected virtual void OnIncidenciaReportada(IncidenciaEventArgs e)
        {
            if (IncidenciaReportada != null)
                IncidenciaReportada(this, e);
        }

        public void ReportarIncidencia(int id, string cliente, string descripcion)
        {
            Console.WriteLine($"[Incidencia Reportada] ID: {id}, Cliente: {cliente}, Descripción: {descripcion}");
            OnIncidenciaReportada(new IncidenciaEventArgs { IdIncidencia = id, Cliente = cliente, Descripcion = descripcion });
        }
    }

    public class ServicioTecnico
    {
        public void AsignarTecnico(object sender, IncidenciaEventArgs e)
        {
            Console.WriteLine($"[Servicio Técnico] Asignando incidencia {e.IdIncidencia} a técnico disponible.");
        }
    }

    public class ServicioNotificacionCliente
    {
        public void NotificarCliente(object sender, IncidenciaEventArgs e)
        {
            Console.WriteLine($"[Servicio Notificación] Hola {e.Cliente}, tu incidencia ID {e.IdIncidencia} está siendo procesada.");
        }
    }

    public class ServicioRegistroIncidencias
    {
        public void RegistrarIncidencia(object sender, IncidenciaEventArgs e)
        {
            Console.WriteLine($"[Servicio Registro] Incidencia ID {e.IdIncidencia} registrada: {e.Descripcion}");
        }
    }

    public static class EjercicioSeis
    {
        public static void Ejecutar()
        {
            var gestor = new GestorIncidencias();
            var tecnico = new ServicioTecnico();
            var notificacion = new ServicioNotificacionCliente();
            var registro = new ServicioRegistroIncidencias();

            gestor.IncidenciaReportada += tecnico.AsignarTecnico;
            gestor.IncidenciaReportada += notificacion.NotificarCliente;
            gestor.IncidenciaReportada += registro.RegistrarIncidencia;

            gestor.ReportarIncidencia(101, "Juan Pérez", "Problema con la compra de entradas para el partido Betis - Real Madrid");
            gestor.ReportarIncidencia(102, "Ana Gómez", "Fallo en la app móvil para ver partidos en vivo del Betis");
            gestor.ReportarIncidencia(103, "Luis Martínez", "Retraso en la entrega de la camiseta oficial del Betis comprada online");
        }
    }
}

namespace Ejercicio_6_Eventos_y_delegados_II
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Ejercicio 1: Sistema de Gestión de Proceso de Producción -----");
            EjercicioUno.Ejecutar();
            Console.WriteLine();

            Console.WriteLine("----- Ejercicio 2: Sistema de Gestión de Eventos para una Plataforma de Videos en Streaming -----");
            EjercicioDos.Ejecutar();
            Console.WriteLine();

            Console.WriteLine("----- Ejercicio 3: Sistema de Gestión de Pedidos y Confirmaciones en un Restaurante -----");
            EjercicioTres.Ejecutar();
            Console.WriteLine();

            Console.WriteLine("----- Ejercicio 4: Sistema de Monitoreo de Stock en un Almacén -----");
            EjercicioCuatro.Ejecutar();
            Console.WriteLine();

            Console.WriteLine("----- Ejercicio 5: Sistema de Reserva de Habitaciones y Notificación -----");
            EjercicioCinco.Ejecutar();
            Console.WriteLine();

            Console.WriteLine("----- Ejercicio 6: Sistema de Gestión de Incidencias en un Servicio de Atención al Cliente -----");
            EjercicioSeis.Ejecutar();
            Console.WriteLine();


            Console.ReadKey();
        }
    }
}
