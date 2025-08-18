$(document).ready(function () {

    // ✅ Get campaignId from the DOM
    var campaignId = $('#comments-container').data('campaign-id');
    function loadComments() {
 

        $.ajax({
            url: `/Admin/Chat/GetComments`,
            type: 'GET',
            data: { campaignId },
            dataType: 'json',
            success: function (data) {
                var commentsHtml = '';

                if (data.length > 0) {
                    data.forEach(comment => {
                        let emailHash = md5(comment.userName.trim().toLowerCase());
                        let avatarUrl = `https://www.gravatar.com/avatar/${emailHash}?d=identicon`;

                        commentsHtml += `
                    <div class="comment">
                        <img src="${avatarUrl}" alt="User Avatar">
                        <div class="comment-content">
                            <div class="comment-name-time">
                                <strong>${comment.userName}</strong>
                                <small>${new Date(comment.created_at).toLocaleString()}</small>                          
                            </div>
                             <p>${comment.message_text}</p>
                        </div>
                    </div>
                `;
                    });
                } else {
                    commentsHtml = '<p>No comments yet.</p>';
                }

                $("#comments-container").html(commentsHtml);
            },
            error: function (xhr, status, error) {
                console.error("Failed to load comments:", error);
                $("#comments-container").html('<p class="text-danger">Failed to load comments. Please try again.</p>');
            }
        });

    }

    loadComments();













    $("#post-comment").click(function () {
        var message = $("#comment-text").val().trim();
        if (message.length === 0) {
            alert("Comment cannot be empty.");
            return;
        }

 


        $.ajax({
            url: `/Admin/Chat/AddComment?campaignId=${campaignId}`,
            data: {
                message: message
            },
            contentType: `application/x-www-form-urlencoded`,
            type: `POST`,
            success: function (response) {
                $("#comment-text").val('');
                loadComments();
            },
            error: function (error) {
                alert("Error posting comment. Please try again.");
            }

    });

    });

    // MD5 Hash function (needed for Gravatar)
    function md5(string) {
        return CryptoJS.MD5(string).toString();
    }
});



//$.get(`/Chat/GetComments?campaignId=${campaignId}`, function (data) {
//    var commentsHtml = '';
//    if (data.length > 0) {
//        data.forEach(comment => {
//            let emailHash = md5(comment.userName.trim().toLowerCase()); // MD5 Hash function for email
//            let avatarUrl = `https://www.gravatar.com/avatar/${emailHash}?d=identicon`;

//            commentsHtml += `
//                    <div class="comment">
//                        <img src="${avatarUrl}" alt="User Avatar">
//                        <div class="comment-content">
//                            <strong>${comment.userName}</strong>
//                            <small>${new Date(comment.created_at).toLocaleString()}</small>
//                            <p>${comment.message_text}</p>
//                        </div>
//                    </div>
//                `;
//        });
//    } else {
//        commentsHtml = '<p>No comments yet.</p>';
//    }
//    $("#comments-container").html(commentsHtml);
//});