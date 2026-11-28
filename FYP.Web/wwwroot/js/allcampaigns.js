

$(document).ready(function () {
    loadCampaigns('AllCampaigns');


    // 🔍 Capture search form submit
    $("#searchForm").on("submit", function (e) {
        e.preventDefault();
        const searchString = $("#searchInput").val().trim();
        if (searchString) {
            searchCampaigns(searchString);
        } else {
            loadCampaigns('AllCampaigns'); // reset to all campaigns if input empty
        }
    });
});


const currentDocumentTitle = document.title;




// 🔍 Search function
function searchCampaigns(searchString) {
    $.ajax({
        url: `/Admin/Campaigns/Search?searchString=${encodeURIComponent(searchString)}`,
        method: "GET",
        success: function (result) {
            $("#campaignContainer").html(result);
        },
        error:
            function (error) {
                console.log(error);
            }
    });
}







function loadCampaigns(endpoint) {
    if (endpoint == 'AllCampaigns') {

        document.title = "All Campaigns" + currentDocumentTitle;
    }
    else {
        document.title = "Your Campaigns" + currentDocumentTitle;
    }
    $.ajax({
        url: `/Admin/Campaigns/${endpoint}`,
        method: "GET",
        success: function (result) {
            console.log('success');
            $("#campaignContainer").html(result);
        },
        error: function (xhr) {

            //alert("Please login first!");
            //window.location.href = '/Identity/Account/Login'; // redirect to login

            if (xhr.status === 401) {
                Swal.fire({
                    title: "Not Authorized",
                    text: "Please login first",
                    icon: "warning",
                    showCancelButton: true,
                    confirmButtonColor: "#3085d6",
                    cancelButtonColor: "#d33",
                    confirmButtonText: "Go To Login Page"
                }).then((result) => {
                    if (result.isConfirmed) {
                        window.location.href = '/Identity/Account/Login'; // redirect to login
                    }
                });
            }
            else {
                Swal.fire({
                    title: "Error",
                    text: "Could Not Load Campaigns",
                    icon: "warning",
                    confirmButtonColor: "#3085d6",
                    cancelButtonColor: "#d33",
                    confirmButtonText: "Ok"
                });
            }

        }

    });
}













