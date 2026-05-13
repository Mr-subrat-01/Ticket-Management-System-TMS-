$(function () {
    fetchProjectsWithStats();
    function fetchProjectsWithStats() {
        $.ajax({
            url:'/pm/projects',
            method:'get',
            contentType:'application/json',
            beforeSend:function(){
                $('.loader').css('display','flex');
            },
            success:function(response){
                $('.loader').hide();
                var html =``;
                $('#project-cards').html("");
                if(response && response.length == 0){
                    html =`<strong class="text-center">No projects found</strong>`;
                    $('#project-cards').html(html);
                    return;
                }else{
                    response.forEach((project,index)=>{
                        html =`<a class="project-card" href="/Pm/ProjectDetails/${project.projectName}">
                                    <h4>${project.projectName}</h4>
                                    <div class="row">
                                        <div class="d-flex justify-content-around">
                                            <p>Open <br /> <span class="open-status">${project.openStatus}</span></p>
                                            <p>In Progress <br/> <span class="inprogress-status">${project.inProgress}</span></p>
                                            <p>Resolved <br /> <span class="resolved-status">${project.resolved}</span></p>
                                        </div>
                                    </div>
                                </a>`;
                    $("#project-cards").append(html);
                    });
                }
            },
            error:function(err){
                $('.loader').hide();
                console.log(err);
                showNotification("An error occurred. Please try again later.", "danger");
            }
        });
    }
});