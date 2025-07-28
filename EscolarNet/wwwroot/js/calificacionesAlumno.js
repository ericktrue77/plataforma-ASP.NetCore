var dataTable;

$(document).ready(function () {
    cargarTabla();
});

function cargarTabla() {
    dataTable = $("#tblMisCalificaciones").DataTable({
        "ajax": {
            "url": "/Alumno/CalificacionesAlumnos/GetMisCalificaciones",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "materia", "width": "40%" },
            { "data": "cuatrimestre", "width": "30%" },
            { "data": "valor", "width": "30%" }
        ],
        "language": {
            "emptyTable": "No tienes calificaciones aún",
            "lengthMenu": "Mostrar _MENU_ entradas",
            "loadingRecords": "Cargando...",
            "search": "Buscar:",
            "paginate": {
                "next": "Siguiente",
                "previous": "Anterior"
            }
        },
        "width": "100%"
    });
}
