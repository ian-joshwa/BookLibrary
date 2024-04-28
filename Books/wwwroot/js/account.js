//document.addEventListener("DOMContentLoaded", function () {

//    document.getElementById("Profile-Pic").addEventListener("change", function (e) {

//        var reader = new FileReader();
//        reader.onload = function (e) {
//            document.querySelector(".ppic").src = e.target.result;
//        };
//        reader.readAsDataURL(e.target.files[0]);

//    });

//})

var accountRequest = document.querySelector(".account-request");

//document.addEventListener("DOMContentLoaded", function () {

//    var xmlHttp = new XMLHttpRequest();

//    xmlHttp.onreadystatechange = () => {

//        if (xmlHttp.readyState == 4 && (xmlHttp.status >= 200 && xmlHttp.status < 400)) {



//        }

//    }

//    xmlHttp.open('GET', )


//})

var links = document.querySelectorAll(".account-links");

links.forEach(link => {

    link.addEventListener('click', function () {

        links.forEach(lnk => {

            lnk.classList.remove("account-link-active");

        });

        this.classList.add("account-link-active");

    });

});


function ChangeInformation(user) {


    var xmlHttp = new XMLHttpRequest();

    xmlHttp.onreadystatechange = () => {

        if (xmlHttp.readyState == 4 && (xmlHttp.status >= 200 && xmlHttp.status < 400)) {

            var user = JSON.parse(xmlHttp.response);

            accountRequest.innerHTML = "";

            var form = document.createElement('form');
            form.setAttribute('method', 'post');
            form.action = '/Customer/Home/InformationChange';
            form.setAttribute('enctype', 'multipart/form-data');

            var inputFirstName = document.createElement('input');
            var inputLastName = document.createElement('input');

            inputFirstName.type = 'hidden';
            inputLastName.type = 'hidden';


            var accountRight = document.createElement('div');
            accountRight.className = "account-right";

            var accountImg = document.createElement('div');
            accountImg.className = "account-img";

            var accImg = document.createElement('div');
            accImg.className = "acc-img";

            var picc = document.createElement('img');
            picc.className = "picc";
            if (user.profilePic != null) {
                picc.src = user.profilePic;
            }
            else {
                picc.src = "/ProfileImages/user.png";
            }

            accImg.append(picc);

            var editIcon = document.createElement('label');
            editIcon.className = "edit-icon";
            editIcon.setAttribute('for', 'Profile-Pic');

            var i = document.createElement('i');
            i.className = "bi bi-pen";

            editIcon.append(i);

            var ProfilePic = document.createElement('input');
            ProfilePic.className = "profile-pic";
            ProfilePic.setAttribute('id', 'Profile-Pic');
            ProfilePic.setAttribute('type', 'file');
            ProfilePic.setAttribute('name', 'file');
            ProfilePic.setAttribute('accept', '.png, .jpg');
            ProfilePic.style.visibility = 'hidden';


            accountImg.append(accImg);
            accountImg.append(editIcon);
            accountImg.append(ProfilePic);


            var accountDetail = document.createElement('div');
            accountDetail.className = "account-detail";

            var detailInner1 = document.createElement('div');
            detailInner1.className = "detail-inner";

            var Label1 = document.createElement('label');
            Label1.setAttribute('asp-for', 'ApplicationUser.FirstName');
            Label1.textContent = "First Name";

            var Input1 = document.createElement('input');
            Input1.setAttribute('asp-for', 'ApplicationUser.FirstName');
            Input1.className = "form-control";
            Input1.value = user.firstName;

            detailInner1.append(Label1);
            detailInner1.append(Input1);

            var detailInner2 = document.createElement('div');
            detailInner2.className = "detail-inner";

            var Label2 = document.createElement('label');
            Label2.setAttribute('asp-for', 'ApplicationUser.LastName');
            Label2.textContent = "Last Name";

            var Input2 = document.createElement('input');
            Input2.setAttribute('asp-for', 'ApplicationUser.LastName');
            Input2.className = "form-control";
            Input2.value = user.lastName;

            detailInner2.append(Label2);
            detailInner2.append(Input2);

            var button = document.createElement('button');
            button.setAttribute('type', 'submit');
            button.className = "btn btn-success";
            button.textContent = "Save";

            accountDetail.append(detailInner1);
            accountDetail.append(detailInner2);
            accountDetail.append(button);


            accountRight.append(accountImg);
            accountRight.append(accountDetail);

            form.append(accountRight);

            accountRequest.append(form);

        }

    }

    xmlHttp.open('GET', '/Customer/Home/GetUser', true);
    xmlHttp.send();

}


