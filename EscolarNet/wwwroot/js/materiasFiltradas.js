var dataTable;

$(document).ready(function () {
    cargarMateriasPorCarrera();
});

function cargarMateriasPorCarrera() {
    var carrera = $("#carreraAlumno").val();
    var idAlumno = $("#idAlumnoSeleccionado").val();

    dataTable = $("#tblMateriasFiltradas").DataTable({
        "ajax": {
            "url": `/Admin/Calificaciones/GetMateriasPorCarrera?carrera=${encodeURIComponent(carrera)}&idAlumno=${idAlumno}`,
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "nombre_Materia", "width": "30%" },
            { "data": "nombre_Carrera", "width": "30%" },
            { "data": "cuatrimestre_Materia", "width": "20%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href="/Admin/Calificaciones/Asignar?idAlumno=${idAlumno}&idMateria=${data}" 
                               class="btn btn-primary text-white" style="cursor:pointer; width:140px;">
                               <i class="fas fa-check"></i> Seleccionar
                            </a>
                        </div>`;
                },
                "width": "20%"
            }
        ],
        "language": {
            "emptyTable": "No hay materias para esta carrera",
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
