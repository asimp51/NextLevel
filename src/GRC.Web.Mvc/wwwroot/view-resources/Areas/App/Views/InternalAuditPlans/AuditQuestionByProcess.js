(function () {
    $(function () {
      
        $('#parentHorizontalTab').easyResponsiveTabs({
            type: 'default', //Types: default, vertical, accordion
            width: 'auto', //auto or any width like 600px
            fit: true, // 100% fit in a container
            closed: 'accordion', // Start closed if in accordion view
            tabidentify: 'hor_1', // The tab groups identifier
            activate: function (event) { // Callback function if tab is switched
                var $tab = $(this);
                var $info = $('#nested-tabInfo');
                var $name = $('span', $info);

                $name.text($tab.text());

                $info.show();
            }
        });

        $('.ChildVerticalTab').easyResponsiveTabs({
            type: 'vertical',
            width: 'auto',
            fit: true,
            tabidentify: 'ver_1', // The tab groups identifier
            activetab_bg: '#fff', // background color for active tabs in this group
            inactive_bg: '#F5F5F5', // background color for inactive tabs in this group
            active_border_color: '#c1c1c1', // border color for active tabs heads in this group
            active_content_border_color: '#5AB1D0' // border color for active tabs contect in this group so that it matches the tab head border
        });
        function clearForm() {
            _$internalAuditPlanInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                //  window.location = "/App/InternalAuditPlans";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        function GetQuestionPartial(Qid, OrganizationProcessId, ChecklistSubClauseId) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": Qid,//id == 0 ? $("#id").val() : id,
                    "OrganizationProcessId": OrganizationProcessId,//== 0 ? $("#typeId").val() : auditTypeId
                    "ChecklistSubClauseId": ChecklistSubClauseId
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#Qpartial" + ChecklistSubClauseId).html("");
                    $("#Qpartial" + ChecklistSubClauseId).html(data);
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });
                    $('.easyPieChart').easyPieChart({
                        barColor: '#ef1e25',
                        trackColor: '#f9f9f9',
                        scaleColor: '#dfe0e0',
                        scaleLength: 5,
                        lineCap: 'round',
                        lineWidth: 3,
                        trackWidth: undefined,
                        size: 80,
                        rotate: 0, // in degrees
                        animate: {
                            duration: 1000,
                            enabled: true
                        },
                    });
                    //abp.event.on('app.Nextquestion', function () {
                    //    $("#btnNext").on('click', function () {
                    //        debugger;
                    //        var ckId = $("#ChecklistSubClauseId").val();

                    //        abp.ui.setBusy();
                    //        $.ajax({
                    //            type: "POST",
                    //            url: abp.appPath + "App/InternalAuditPlans/AddEditQuestion",
                    //            dataType: "html",
                    //            //contentType: "application/json; charset=utf-8",
                    //            data: {
                    //                "id": $("#QuestionId").val(),//id == 0 ? $("#id").val() : id,
                    //                "ChecklistSubClauseId": $("#ChecklistSubClauseId").val(),
                    //                "flow": "Next",
                    //                "CLC": $("#CLC").val(),
                    //                //== 0 ? $("#typeId").val() : auditTypeId
                    //            },
                    //            success: function (data) {
                    //                abp.ui.clearBusy();
                    //                $("#Qpartial" + ckId).html("");
                    //                $("#Qpartial" + ckId).html(data);
                    //                CKEDITOR.replace('description', {
                    //                    height: '100px',
                    //                });
                    //                $('.easyPieChart').easyPieChart({
                    //                    barColor: '#ef1e25',
                    //                    trackColor: '#f9f9f9',
                    //                    scaleColor: '#dfe0e0',
                    //                    scaleLength: 5,
                    //                    lineCap: 'round',
                    //                    lineWidth: 3,
                    //                    trackWidth: undefined,
                    //                    size: 80,
                    //                    rotate: 0, // in degrees
                    //                    animate: {
                    //                        duration: 1000,
                    //                        enabled: true
                    //                    },
                    //                });

                    //            }
                    //        });
                    //    });
                    //});

                }
            });
        }

        $(document).ready(function (e) {
            GetQuestionPartial($("#QuestionId1").val(), $("#OrganizationProcessId").val(), $("#ChecklistSubClauseId").val())
        });
        //$('ul#InnerUl > li.resp-tab-active').attr()
        $(document).on('click', '.InnerUl li', function (e) { /*$("").click(function () {*/
            debugger;
            $("#OldChecklistSubClauseId").val($("#ChecklistSubClauseId").val());
            var Old = $("#OldChecklistSubClauseId").val();
            $("#ChecklistSubClauseId").val($(this)[0].id);
            var ChecklistSubClauseId = $(this)[0].id
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": 0,
                    "OrganizationProcessId": $("#OrganizationProcessId").val(),
                    "ChecklistSubClauseId": $(this)[0].id, //== 0 ? $("#typeId").val() : auditTypeId
                    "CLC": $("#CLC").val()
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;
                    $("#Qpartial" + Old).html("");
                    $("#Qpartial" + ChecklistSubClauseId).html(data);
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });
                    $('.easyPieChart').easyPieChart({
                        barColor: '#ef1e25',
                        trackColor: '#f9f9f9',
                        scaleColor: '#dfe0e0',
                        scaleLength: 5,
                        lineCap: 'round',
                        lineWidth: 3,
                        trackWidth: undefined,
                        size: 80,
                        rotate: 0, // in degrees
                        animate: {
                            duration: 1000,
                            enabled: true
                        },
                    });

                }
            });
        });

        $(document).on('click', '.OuterUl li', function (e) { /*$("").click(function () {*/
            debugger;
            $("#OldChecklistSubClauseId").val($("#ChecklistSubClauseId").val());
            var Old = $("#OldChecklistSubClauseId").val();
            $("#OrganizationProcessId").val($(this)[0].id.substring(1));

            $("#ChecklistSubClauseId").val($(this)[0].id);
            var ChecklistSubClauseId = $(this)[0].id
            var CLC = 1;
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": 0,
                    "OrganizationProcessId": $(this)[0].id,
                    "ChecklistSubClauseId": ChecklistSubClauseId, //== 0 ? $("#typeId").val() : auditTypeId
                    "CLC": CLC
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;
                    $("#Qpartial" + Old).html("");
                    $("#Qpartial" + ChecklistSubClauseId).html(data);
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });

                }
            });
        });

    });
})();