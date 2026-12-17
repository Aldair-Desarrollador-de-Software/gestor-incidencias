Imports GestorIncidencias.Nucleo.Modelos

Namespace Interfaces

    ''' <summary>
    ''' Contrato de persistencia. Hay dos implementaciones: en memoria (demostración y pruebas)
    ''' y SQL Server (procedimientos almacenados).
    ''' </summary>
    Public Interface IRepositorioIncidencias

        ''' <param name="filtro">Puede ser Nothing para obtener todas.</param>
        Function ObtenerTodas(filtro As FiltroIncidencias) As IReadOnlyList(Of Incidencia)

        ''' <returns>La incidencia o Nothing si no existe.</returns>
        Function ObtenerPorId(id As Integer) As Incidencia

        ''' <returns>La incidencia creada, con su identificador asignado.</returns>
        Function Crear(nueva As Incidencia) As Incidencia

        ''' <returns>True si la incidencia existía y se actualizó.</returns>
        Function Actualizar(elemento As Incidencia) As Boolean

        ''' <returns>True si la incidencia existía y se eliminó.</returns>
        Function Eliminar(id As Integer) As Boolean

    End Interface

End Namespace
