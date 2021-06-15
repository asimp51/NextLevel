<script>
    var _applicationCommentsesService = abp.services.app.applicationCommentses;


                    var _createOrEditModalAg = new app.ModalManager({
                        viewUrl: abp.appPath + 'App/AgendaTasks/CreateOrEditModal',
                        scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
                        modalClass: 'CreateOrEditAgendaTaskModal'
                    });


                    $('.editdetailplan').click(function (e) {
                        var button = $(this);
                        _createOrEditModalAg.open({ id: button.attr("data-template-id"), ModuleId: 2 });


                    });
    abp.event.on('app.UpdateCommentVC', function (data) {
        UpdateCommentVC(data);
    });

    function UpdateCommentVC(data) {
        debugger;
        abp.ui.setBusy();
        e.preventDefault()

        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/Objective/UpdateCommentVC',
            dataType: "html",
           // contentType: "application/json; charset=utf-8",
            data: { ModuleId: data.ModuleId, MasterRecordId: data.MasterRecordId},
            success: function (data) {
                debugger;
                $(".custom-scroll").html("");
                $(".custom-scroll").html(data);

            },
            error: function (data) {

            },
        });
        
    }

                        $('#submitreply').click(function (e) {
                            debugger;
                            _applicationCommentsesService.createOrEdit({
                                comment: $("#comment").val(),
                                masterRecordId:@MasterRecordId,
                                moduleId:2
                                // contentType: "application/json; charset=utf-8",
                                //data: JSON.stringify({
                                //    "Progress": data.from,

                                //}),

                            }).done(function (data) {
                                //  abp.notify.info(app.localize('SavedSuccessfully'));
                                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                                var dataR = $("#MasterRecordId").val();
                                $("#Ob" + dataR).find("td:eq(3) > div").attr("data-progressbar-value", data)
                                abp.event.trigger('app.UpdateCommentVC', {
                                    MasterRecordId: @MasterRecordId,
                                    ModuleId:2

                                });
                            })

                        },


    @*$('#comments').click(function (e) {
                        debugger;
                        e.preventDefault()

                        $.ajax({
                            type: "POST",
                            url: abp.appPath + 'App/Objectives/GetComments',
                            dataType: "html",
                            contentType: "application/json; charset=utf-8",
                            data: { MasterRecordId: @MasterRecordId },

                            success: function (data) {
                                debugger;
                                $(".custom-scroll").html("");
                                $(".custom-scroll").html(data);


                                //$('html, body').animate({
                                //    'scrollTop': $(".anidiv").offset().top
                                //}, 500);
                            },
                            error: function (data) {

                            },
                        });

                    });*@

</script>
