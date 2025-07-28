var dataTable;

$(document).ready(function () {
    cargarCalificaciones();
});

function cargarCalificaciones() {
    var idAlumno = $("#idAlumnoSeleccionado").val();

    dataTable = $("#tblMateriasCalificadas").DataTable({
        "ajax": {
            "url": `/Admin/Calificaciones/GetMateriasCalificadas?idAlumno=${idAlumno}`,
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "materia", "width": "30%" },
            { "data": "cuatrimestre", "width": "20%" },
            { "data": "calificacion", "width": "20%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Admin/Calificaciones/EditarCalificacion/${data}" class="btn btn-sm btn-success m-1">
                            <i class="fas fa-edit"></i> Editar
                            </a>

                            <a onclick=Delete("/Admin/Calificaciones/EliminarCalificacion/${data}") class="btn btn-sm btn-danger m-1">
                                    <i class="fas fa-trash-alt"></i> Borrar
                                </a>
                        </div>`;
                },
                "width": "30%"
            }
        ],
        "language": {
            "emptyTable": "No hay calificaciones registradas",
            "search": "Buscar:",
            "lengthMenu": "Mostrar _MENU_ entradas",
            "loadingRecords": "Cargando...",
            "paginate": {
                "next": "Siguiente",
                "previous": "Anterior"
            }
        },
        "width": "100%"
    });
}

function Delete(url) {
    swal({
        title: "¿Estás seguro de eliminar?",
        text: "Esta acción no se puede deshacer.",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Sí, eliminar",
        closeOnConfirm: true
    }, function () {
        $.ajax({
            type: 'DELETE',
            url: url,
            success: function (data) {
                if (data.success) {
                    toastr.success(data.message);
                    dataTable.ajax.reload();
                } else {
                    toastr.error(data.message);
                }
            }
        });
    });
}
