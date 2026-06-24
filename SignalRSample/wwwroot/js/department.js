var dataTable;
var connectionDepartment = new signalR.HubConnectionBuilder().withUrl("/hubs/department").build();

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Home/GetAllDepartments"
        },
        "columns": [
            { "data": "id", "width": "10%" },
            { "data": "name", "width": "25%" },
            { "data": "code", "width": "20%" },
            { "data": "location", "width": "25%" },
            { "data": "managerName", "width": "20%" }
        ]
    });
}

connectionDepartment.on("newDepartment", () => {
    dataTable.ajax.reload();
    toastr.success("New department added successfully!");
});

function fulfilled() {
    console.log("SignalR Connection established successfully.");
}
function rejected(err) {
    console.error("SignalR Connection failed: ", err);
}

connectionDepartment.start().then(fulfilled, rejected);
