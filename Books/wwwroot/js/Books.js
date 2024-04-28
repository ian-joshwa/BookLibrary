var bookTable;

$(document).ready(function () {

    bookTable = $('#BookTable').DataTable({

        "ajax": {
            "url": "/Admin/Book/GetBooks"
        },
        "columns": [

            { "data": "bookName" },
            { "data": "author" },
            { "data": "publishYear" },
            { "data": "bookQuantity" },
            { "data": "category.name" },
            {
                "data": "bookId",
                "render": function (data) {
                    return `
                        <a class="btn btn-primary" href="/Admin/Book/EditBook?id=${data}">Edit</a>
                        <a class="btn btn-danger" onclick=RemoveBook("/Admin/Book/Delete/${data}")>Delete</a>
                    `
                }
            }

        ]


    });

});


function RemoveBook(url) {

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {


        var xmlHttp = new XMLHttpRequest();


        xmlHttp.onreadystatechange = () => {

            if (xmlHttp.readyState == 4 && (xmlHttp.status >= 200 && xmlHttp.status < 400)) {

                var result = JSON.parse(xmlHttp.responseText);

                if (result.success) {
                    bookTable.ajax.reload();
                    toastr.success(result.message);
                }
                else {
                    toastr.error(message);
                }

            }

        }



        xmlHttp.open('DELETE', url, true);
        xmlHttp.send();


    });


}