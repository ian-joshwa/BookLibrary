


//let statusBtn = document.querySelectorAll(".status");

//statusBtn.forEach(el => {

//    if (el.innerHTML == "Available") {
//        el.style.backgroundColor = '#28a745';
//    }
//    if (el.innerHTML == "Not Available") {
//        el.style.backgroundColor = 'rgb(229 23 43 / 83%)';
//    }

//});
var books = document.querySelector(".books");
var catLinks = document.querySelectorAll('.cat-link');
var autLinks = document.querySelectorAll('.aut-link');

catLinks.forEach(lk => {

    lk.addEventListener('click', function (event) {
        event.preventDefault();

        catLinks.forEach(cts => {
            cts.classList.remove('cat-link-active');
        });

        this.classList.add('cat-link-active');

        books.innerHTML = "";

        var httpXml = new XMLHttpRequest();

        httpXml.onreadystatechange = () => {

            if (httpXml.readyState == 4 && httpXml.status >= 400) {
                books.innerHTML = "Something Went Wrong!!";
            }
            else if (httpXml.readyState == 4 && (httpXml.status >= 200 && httpXml.status < 400)) {

                var result = JSON.parse(httpXml.responseText);

                if (result == "") {
                    books.innerHTML = "No Books Found";
                }
                else {

                    for (var bk of result) {

                        var div = document.createElement('div');
                        div.className = "col-6";

                        var mainLink = document.createElement('a');
                        mainLink.className = "main-link";
                        mainLink.href = `/Customer/Home/BookDetail/${bk.bookId}`;

                        var bookCard = document.createElement('div');
                        bookCard.className = "book-card";

                        var statusDiv = document.createElement('div');
                        statusDiv.className = "status";
                        if (bk.bookQuantity > 0) {
                            statusDiv.innerHTML = "Available";
                            statusDiv.style.backgroundColor = '#28a745';
                        }
                        else {
                            statusDiv.innerHTML = "Not Available";
                            statusDiv.style.backgroundColor = 'rgb(229 23 43 / 83%)';
                        }

                        var img = document.createElement('img');
                        img.className = "book-card-img";
                        img.src = bk.image;

                        var divInner = document.createElement('div');
                        divInner.className = "book-card-inner";

                        var pHeading = document.createElement('p');
                        pHeading.className = "book-card-heading";
                        pHeading.innerText = bk.bookName;

                        var pAuthor = document.createElement('p');
                        pAuthor.className = "book-card-author";
                        pAuthor.innerText = bk.author;

                        var pYear = document.createElement('p');
                        pYear.className = "book-card-year";
                        pYear.innerText = bk.publishYear;

                        divInner.append(pHeading);
                        divInner.append(pAuthor);
                        divInner.append(pYear);

                        bookCard.append(statusDiv);
                        bookCard.append(img);
                        bookCard.append(divInner);

                        mainLink.append(bookCard);

                        div.append(mainLink);

                        books.append(div);

                    }
                }
            }
        }

        httpXml.open('GET', this.href, true);
        httpXml.send();

    });

});

autLinks.forEach(lk => {

    lk.addEventListener('click',function (event) {

        event.preventDefault();

        autLinks.forEach(ats => {
            ats.classList.remove('aut-link-active');
        });

        this.classList.add('aut-link-active');

    });

});



document.addEventListener('DOMContentLoaded', function () {

    var xmlHttp = new XMLHttpRequest();

    xmlHttp.onreadystatechange = () => {

        if (xmlHttp.readyState == 4 && xmlHttp.status >= 400) {
            books.innerHTML = "Something went wrong!!";
        }
        else if (xmlHttp.readyState == 4 && (xmlHttp.status >= 200 && xmlHttp.status < 400)) {

            var result = JSON.parse(xmlHttp.responseText);

            if (result == "") {
                books.innerHTML = "No Books Found";
            }
            else {
                for (var bk of result) {

                    var div = document.createElement('div');
                    div.className = "col-6";

                    var mainLink = document.createElement('a');
                    mainLink.className = "main-link";
                    mainLink.href = `/Customer/Home/BookDetail/${bk.bookId}`;

                    var bookCard = document.createElement('div');
                    bookCard.className = "book-card";

                    var statusDiv = document.createElement('div');
                    statusDiv.className = "status";
                    if (bk.bookQuantity > 0) {
                        statusDiv.innerHTML = "Available";
                        statusDiv.style.backgroundColor = '#28a745';
                    }
                    else {
                        statusDiv.innerHTML = "Not Available";
                        statusDiv.style.backgroundColor = 'rgb(229 23 43 / 83%)';
                    }

                    var img = document.createElement('img');
                    img.className = "book-card-img";
                    img.src = bk.image;

                    var divInner = document.createElement('div');
                    divInner.className = "book-card-inner";

                    var pHeading = document.createElement('p');
                    pHeading.className = "book-card-heading";
                    pHeading.innerText = bk.bookName;

                    var pAuthor = document.createElement('p');
                    pAuthor.className = "book-card-author";
                    pAuthor.innerText = bk.author;

                    var pYear = document.createElement('p');
                    pYear.className = "book-card-year";
                    pYear.innerText = bk.publishYear;

                    divInner.append(pHeading);
                    divInner.append(pAuthor);
                    divInner.append(pYear);

                    bookCard.append(statusDiv);
                    bookCard.append(img);
                    bookCard.append(divInner);

                    mainLink.append(bookCard);

                    div.append(mainLink);

                    books.append(div);
                }
            }

        }


    }

    xmlHttp.open('GET', '/Customer/Home/GetAllBooks', true);

    xmlHttp.send();





});


let cat = document.querySelector('.cat');
let catContent = document.querySelector('.cat-content');

let aut = document.querySelector('.aut');
let autContent = document.querySelector('.aut-content');

cat.addEventListener('click', function () {

    if (cat.classList.contains('active')) {
        cat.classList.remove('active');
        catContent.classList.remove('cat-content-active');
    }
    else {
        cat.classList.add('active');
        catContent.classList.add('cat-content-active');
    }

})


aut.addEventListener('click', function () {

    if (aut.classList.contains('active')) {
        aut.classList.remove('active');
        autContent.classList.remove('aut-content-active');
    }
    else {
        aut.classList.add('active');
        autContent.classList.add('aut-content-active');
    }

})
