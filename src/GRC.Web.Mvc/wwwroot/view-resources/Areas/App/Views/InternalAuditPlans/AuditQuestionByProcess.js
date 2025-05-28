(function () {
    $(function () {

        $('#parentHorizontalTab').easyResponsiveTabs({
            type: 'default', //Types: default, vertical, accordion
            width: 'auto', //auto or any width like 600px
            fit: true, // 100% fit in a container
            useHash: false,
            history: true,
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
            useHash: false,
            history: true,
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

        function GetQuestionPartial(Qid, OrganizationProcessId, PlanId, ChecklistSubClauseId, InternalAuditPlanChecklistId) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                async: true,

                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": Qid,//id == 0 ? $("#id").val() : id,
                    "OrganizationProcessId": OrganizationProcessId,//== 0 ? $("#typeId").val() : auditTypeId
                    "ChecklistSubClauseId": ChecklistSubClauseId,
                    "InternalAuditPlanChecklistId": InternalAuditPlanChecklistId,
                    "PlanId": PlanId
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#" + OrganizationProcessId + "Qpartial" + ChecklistSubClauseId).html("");
                    $("#" + OrganizationProcessId + "Qpartial" + ChecklistSubClauseId).html(data);
                    CKEDITOR.replace('description', {
                        height: '100px',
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
            GetQuestionPartial($("#QuestionId1").val(), $("#OrganizationProcessId").val(), $("#InternalAuditPlanId").val(), $("#ChecklistSubClauseId").val(), $("#InternalAuditPlanChecklistId1").val())
        });
        //$('ul#InnerUl > li.resp-tab-active').attr()
        $(document).on('click touchstart', '.InnerUl li', function (e) { /*$("").click(function () {*/
            debugger;
            $("#SubClauseText").val($(this)[0].innerText);

            $("#OldChecklistSubClauseId").val($("#ChecklistSubClauseId").val());
            var Old = $("#OldChecklistSubClauseId").val();
            var ids = this.id.split("-")
            $("#ChecklistSubClauseId").val(ids[2]);
            var ChecklistSubClauseId = ids[2];
            var OrganizationProcessId = ids[0];
            $("#OrganizationProcessIdold").val(ids[0]);


            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                async: true,

                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": 0,
                    "OrganizationProcessId": OrganizationProcessId,
                    "ChecklistSubClauseId": ids[2], //== 0 ? $("#typeId").val() : auditTypeId
                    "CLC": $("#CLC").val(),
                    "InternalAuditPlanChecklistId": $("#InternalAuditPlanChecklistId1").val(),
                    "PlanId": $("#InternalAuditPlanId").val()

                },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;
                    $("#" + OrganizationProcessId + "Qpartial" + Old).html("");
                    $("#" + OrganizationProcessId + "Qpartial" + ChecklistSubClauseId).html(data);
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });

                }
            });
        });

        $(document).on('click', '.OuterUl li', function (e) { /*$("").click(function () {*/
            debugger;
            var data = $("#InnerUl-" + $(this)[0].id + "> li ")[0].id;
            var ids = data.split("-")

            $("#InnerUl-" + $(this)[0].id).find('li.resp-tab-active').removeClass("resp-tab-active");
            $("#InnerUl-" + $(this)[0].id).css({ 'height': '500px', 'overflow-y': 'scroll' })

            //data = data.split("-");
            //data = data;
            $("#OldChecklistSubClauseId").val($("#ChecklistSubClauseId").val());
            var Old = $("#OldChecklistSubClauseId").val();
            $("#ChecklistSubClauseId").val(ids[2]);
            var ChecklistSubClauseId = ids[2];
            var OrganizationProcessIdold = $("#OrganizationProcessIdold").val();
            var OrganizationProcessId = ids[0];;
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestionByProcess",
                dataType: "html",
                async: true,

                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": 0,
                    "OrganizationProcessId": OrganizationProcessId,
                    "ChecklistSubClauseId": ChecklistSubClauseId, //== 0 ? $("#typeId").val() : auditTypeId
                    "InternalAuditPlanChecklistId": $("#InternalAuditPlanChecklistId1").val(),
                    "PlanId": $("#InternalAuditPlanId").val()


                },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;
                    // var ChecklistSubClauseId = $("#ChecklistSubClauseId").val()
                    $("#" + OrganizationProcessIdold + "Qpartial" + Old).html("");
                    $("#" + OrganizationProcessId + "-Sub-" + ChecklistSubClauseId).addClass("resp-tab-active")

                    $("#" + OrganizationProcessId + "Qpartial" + ChecklistSubClauseId).html(data);
                    //  $("#Qpartial" + ChecklistSubClauseId).removeClass("resp-tab-active")
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });

                }
            });
        });


        var _createOrEditComment = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/UpdateCommentVC',
            modalClass: 'EditKeyResult'
        });
        $(document).on('click', '.plancomments', function (e) { /*$("").click(function () {*/
            e.stopPropagation();
            var id = this.id;
            _createOrEditComment.open({ MasterRecordId: id });
        });
    });
})();