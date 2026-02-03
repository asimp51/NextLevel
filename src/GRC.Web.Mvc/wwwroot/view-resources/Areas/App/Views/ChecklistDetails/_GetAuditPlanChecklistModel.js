
(function ($) {
    app.modals.SelectAuditPlanChecklist = function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;
        var link;
        //var dataTable;
        debugger;
        var clType = $("#clType").val();
        var _modalManager;
        this.init = function (modalManager) {
            var _viewChecklistModal; // Will be created when View button is clicked

            _modalManager = modalManager;
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var _$checklistDetailsTable = modal.find('#ChecklistDetailsTable');
            debugger;
            //if (dataTable)
            //    dataTable.destroy();
            var dataTable1 = _$checklistDetailsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,

                //ajax: function (data, callback, settings) {
                //    debugger

                //    var filter = { filter: clType  };
                //    filter.maxResultCount = data.length;
                //    filter.skipCount = data.start;
                //    abp.ui.setBusy(_$checklistDetailsTable);
                //    _checklistDetailsService.getAll(filter).done(function (result) {
                //        callback({
                //            recordsTotal: result.totalCount,
                //            recordsFiltered: result.totalCount,
                //            data: result.items
                //        });
                //    }).always(function () {
                //        abp.ui.clearBusy(_$checklistDetailsTable);
                //    });

                //},

                listAction: {
                    ajaxFunction: _checklistDetailsService.getAll,
                    inputFilter: function () {
                        return {
                            filter: $("#clType").val(),
                            checklistNameFilter: $('#ChecklistNameFilterId').val(),
                            descriptionFilter: $('#DescriptionFilterId').val()
                        };
                    }
                },
                //headerCallback: function (t, a, l, s, e) {
                //    t.getElementsByTagName("th")[0].innerHTML = '\n                    <label class="checkbox checkbox-single">\n                        <input type="checkbox" value="" class="group-checkable"/>\n                        <span></span>\n                    </label>'
                //},
                columnDefs: [{
                    targets: 0,
                    width: "30px",
                    data: "checklistDetail.id",
                    className: "dt-left",
                    orderable: !1,
                    render: function (t, a, l, s) {
                        return '\n                        <label class="checkbox checkbox-single">\n                            <input name="chkName" type="radio" value="' + l.checklistDetail.id + '" class="checkable"/>\n                            <span></span>\n                        </label>'
                    }
                },
                {
                    targets: 1,
                    data: "checklistDetail.checklistName",
                    name: "checklistName"
                },
                {
                    targets: 2,
                    data: "checklistDetail.description",
                    name: "description"
                    },
                    {
                        targets: 3,
                        data: "checklistDetail.creationTime",
                        name: "creationTime",
                        render: function (creationTime) {
                            return moment(creationTime).format('L');
                        }
                    },

                ],
                select: {
                    style: 'os',
                    selector: 'td:first-child'
                },
                order: [[1, 'asc']],
                //columnDefs: [
                //    {
                //        width: 120,
                //        targets: 0,
                //        data: null,
                //        orderable: false,
                //        autoWidth: false,
                //        defaultContent: '',
                //        rowAction: {
                //            cssClass: 'checkbox',
                //            text: '<input type="checkbox" name="Checkboxes4">',
                //            items: [
                //                {
                //                    text: app.localize('View'),
                //                    action: function (data) {
                //                        window.location = "/App/ChecklistDetails/ViewChecklistDetail/" + data.record.checklistDetail.id;
                //                    }
                //                },
                //               ]
                //        }
                //    },
                //    {
                //        targets: 1,
                //        data: "checklistDetail.checklistName",
                //        name: "checklistName"
                //    },
                //]
            });

            $('input:radio[name="clType"]').on('change', function (e) {
                debugger;
                $("#clType").val(this.value);
                $("#saveCL").show();
                $("#viewCL").show();

                dataTable1.ajax.reload();

                

            });
            modal.find(':button:contains("View")').click(function () {
                auditPlanId = modal.find("#auditPlanId").val();
                auditscheduleId = modal.find("#InternalAuditScheduleCLId").val();

                var checkedRadio = modal.find("input[type='radio'][name='chkName']:checked");
                checklistId = checkedRadio.length > 0 ? checkedRadio.val() : undefined;
                clType = $("#clType").val()
                debugger;
                if (checklistId != undefined && clType=="1")
                {
                    // Create modal with correct script based on current clType
                   var  _viewClauseChecklistModal = new app.XLModalManager({
                        viewUrl: abp.appPath + "App/InternalAuditPlans/ViewAuditPlanChecklistModel",
                        scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_AuditQuestionModel.js",
                       modalClass: "ClauseAuditPlanChecklist"
                    });

                    _viewClauseChecklistModal.open({ checklistId: checklistId, chklistType: clType, Title: $("#CheckT").val(), Description: $("#CheckD").val()});
                }
                else if (checklistId != undefined && clType == "2") {
                    // Create modal with correct script based on current clType
                   var _viewProcessChecklistModal = new app.XLModalManager({
                        viewUrl: abp.appPath + "App/InternalAuditPlans/ViewAuditPlanChecklistModel",
                        scriptUrl:  abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_AuditQuestionByProcessModel.js",
                       modalClass: "ProcessAuditPlanChecklist"
                    });

                    _viewProcessChecklistModal.open({ checklistId: checklistId, chklistType: clType, Title: $("#CheckT").val(), Description: $("#CheckD").val() });
                }
                else {
                    abp.message.warn('Please select a checklist first.');
                }
                   // link = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId + "&auditscheduleId=" + auditscheduleId;
             //   }
             //   else {
                   // link = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId + "&auditscheduleId=" + auditscheduleId;

             //   }
              //  window.location = link;
            });

            modal.find("#ChecklistDetailsTable").on("click", "input[type=radio]", function () {
                debugger;
                var $tds = $(this).closest('tr').find('td');
                var id = $tds.eq(1).text();
                var requestor = $tds.eq(2).text();
             //   $(this).attr("value", requestor);
                $("#CheckT").val(id);
                $("#CheckD").val(requestor);
                var clType = $("#clType").val()

                //alert(id)
                //alert(requestor)
                if (clType == "2") {
                    auditPlanId = modal.find("#auditPlanId").val();
                    auditscheduleId = modal.find("#InternalAuditScheduleCLId").val();

                    var checkedRadio = modal.find("input[type='radio'][name='chkName']:checked");
                    checklistId = checkedRadio.length > 0 ? checkedRadio.val() : undefined;
                    if (checklistId != undefined) {

                        $.ajax({
                            type: "POST",
                            url: abp.appPath + 'App/InternalAuditPlans/GetProcecces',
                            dataType: "html",
                            // contentType: "application/json; charset=utf-8",
                            data: { checklistId: checklistId, chklistType: clType, Title: $("#CheckT").val(), Description: $("#CheckD").val() },
                            success: function (data) {
                                debugger;
                                $("#clPList").html("");
                                $("#clPList").html(data);
                                abp.ui.clearBusy();

                            },
                            error: function (data) {
                                abp.ui.clearBusy();

                            },
                        });
                    }

                }
            });

            modal.find(':button:contains("Save")').click(function () {
                auditPlanId = modal.find("#auditPlanId").val();
                auditscheduleId = modal.find("#InternalAuditScheduleCLId").val();

                var checkedRadio = modal.find("input[name='chkName']:checked");
                checklistId = checkedRadio.length > 0 ? checkedRadio.val() : undefined;
                clType = $("#clType").val()

                // Validation: Check if checklist type is selected
                if (!clType) {
                    abp.message.warn(app.localize('PleaseSelectChecklistType') || 'Please select a checklist type (By Clause or By Process).');
                    return;
                }

                // Validation: Check if checklist is selected
                if (checklistId == undefined) {
                    abp.message.warn(app.localize('PleaseSelectChecklist') || 'Please select a checklist.');
                    return;
                }

                if (clType == "1") {
                    // By Clause - no process selection needed
                    link = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId + "&auditscheduleId=" + auditscheduleId;
                    window.location = link;
                }
                else {
                    // By Process - validate that at least one process is selected
                    var Processes = $('input[type=checkbox][name=ProcessN]:checked').map(function () {
                        return this.value;
                    }).get().join(",");

                    // Validation: Check if at least one process is selected
                    if (!Processes || Processes.trim() === "") {
                        abp.message.warn(app.localize('PleaseSelectAtLeastOneProcess') || 'Please select at least one process before saving.');
                        return;
                    }

                    link = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId + "&auditscheduleId=" + auditscheduleId + "&Processes=" + Processes;
                    window.location = link;
                }
            });
        };

       
        //$(document).keypress(function (e) {
        //    auditPlanId = modal.find("#auditPlanId").val();
        //    var clType = modal.find("#clType").val();
        //    if (clType == "1") {
        //        link = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;
        //    }
        //    else {
        //        link = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;

        //    }
        //    checklistId = modal.find("input[name='chkName']:checked").val();
        //    if (e.keyCode == 13) {
        //        //  $(':button:contains("Save")').click();
        //        window.location = link;
        //        //  $('.SelectAuditPlanChecklist').close()
        //    }
        //});



      
      
     
     
        
     
    };
})(jQuery);