let categoriesTable;

$(document).ready(function () {
    categoriesTable = $('#CategoryTable').DataTable({
        "ajax": {
            "url": "/Admin/Category/GetCategories"
        },
        "columns": [
            { "data": "name" },
            {
                "data": "categoryId",
                "render": function (data) {

                    return `
                        <a class="btn btn-primary" href="/Admin/Category/EditCategory?id=${data}">Edit</a>
                        <a class="btn btn-danger" onclick=RemoveCategory("/Admin/Category/Delete/${data}")>Delete</a>
                    `;

                }
            }
        ]
    });
});


function RemoveCategory(url) {

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {

            var httpXml = new XMLHttpRequest();

            httpXml.onreadystatechange = () => {

                if (httpXml.readyState == 4 && (httpXml.status >= 200 && httpXml.status < 400)) {

                    var result = JSON.parse(httpXml.responseText);

                    if (result.success) {
                        categoriesTable.ajax.reload();
                        toastr.success(result.message);
                    }
                    else {
                        toastr.error(result.message);
                    }

                }

            }

            httpXml.open('DELETE', url, true);
            httpXml.send();


        }
    });

}