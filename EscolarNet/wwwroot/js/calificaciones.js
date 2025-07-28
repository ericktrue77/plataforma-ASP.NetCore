var dataTable;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTable = $("#tblAlumnos").DataTable({
        "ajax": {
            "url": "/Admin/Calificaciones/GetAll",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "nombre", "width": "25%" },
            { "data": "carrera", "width": "25%" },
            { "data": "periodo", "width": "25%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Admin/Calificaciones/SeleccionarMateria?idAlumno=${data}" class="btn btn-primary text-white" style="cursor:pointer; width:140px;">
                                <i class="fas fa-arrow-right"></i> Seleccionar
                            </a>
                        </div>`;
                },
                "width": "25%"
            }
        ],
        "language": {
            "emptyTable": "No hay alumnos disponibles",
            "lengthMenu": "Mostrar _MENU_ entradas",
            "loadingRecords": "Cargando...",
            "processing": "Procesando...",
            "search": "Buscar:",
            "zeroRecords": "No se encontraron registros",
            "paginate": {
                "first": "Primero",
                "last": "Último",
                "next": "Siguiente",
                "previous": "Anterior"
            }
        },
        "width": "100%"
    });
}
