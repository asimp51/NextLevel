ï»¿(function () {
    $(function () {

        var _$contextIssuesTable = $('#ContextIssuesTable');
        var _contextIssuesService = abp.services.app.contextIssues;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ContextIssues.Create'),
            edit: abp.auth.hasPermission('Pages.ContextIssues.Edit'),
            'delete': abp.auth.hasPermission('Pages.ContextIssues.Delete')
        };



        var _viewContextIssueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextIssues/ViewcontextIssueModal',
            modalClass: 'ViewContextIssueModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$contextIssuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _contextIssuesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ContextIssuesTableFilter').val(),
                        issueTypeIssueTypeNameFilter: $('#IssueTypeIssueTypeNameFilterId').val(),
                        issueCategoryIssueCategoryNameFilter: $('#IssueCategoryIssueCategoryNameFilterId').val()
                    };
                }
            },
            responsive: true,
            pageLength: 25,
            order: [[0, 'asc']],
            drawCallback: function (settings) {
                var api = this.api();
                var rows = api.rows({ page: 'current' }).nodes();
                var last = null;

                api.column(0, { page: 'current' }).data().each(function (group, i) {
                    debugger;
                    if (last !== group) {

                        $(rows).eq(i).before(
                            '<tr class="group"><td colspan="3" style="BACKGROUND-COLOR:#9B784E;font-weight:700;color:#FFF;">' + group + '</td></tr>'
                        );

                        last = group;
                    }
                });
            },
            columnDefs: [
                {
                    // width: 120,
                    targets: 2,
                    data: "contextIssue.id",
                    name: "id",
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {
                        return '\
							<div class="dropdown action-button">\
                                 <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
                             <li display="'+ _permissions.edit + '"><a href="/App/ContextIssues/CreateOrEdit/' + full.contextIssue.id + '">' + app.localize('Edit') + '</a></li>\
                               <li display="'+ _permissions.delete + '"><a onclick="deleteObjective(' + full.contextIssue + ')">' + app.localize('Delete') + '</a></li>\
                              </ul >\
                          <button class="btn btn-primary btn-sm dropdown-toggle btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
                          <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
                             </button></div >\
						';
                    },

                },
                {
                    targets: 0,
                    visible: false,
                    data: "issueTypeIssueTypeName",
                    name: "issueTypeFk.issueTypeName"
                },
                {
                    targets: 1,
                    data: "issueCategoryIssueCategoryName",
                    name: "issueCategoryFk.issueCategoryName"
                }

                //       columnDefs: [
                //           {
                //               width: 120,
                //               targets: 0,
                //               data: null,
                //               orderable: false,
                //               autoWidth: false,
                //               defaultContent: '',
                //               rowAction: {
                //                   cssClass: 'btn btn-brand dropdown-toggle',
                //                   text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //                   items: [
                //	{
                //                           text: app.localize('View'),
                //                           action: function (data) {
                //                               window.location="/App/ContextIssues/ViewContextIssue/" + data.record.contextIssue.id;
                //                           }
                //                   },
                //	{
                //                       text: app.localize('Edit'),
                //                       visible: function () {
                //                           return _permissions.edit;
                //                       },
                //                       action: function (data) {
                //                       window.location="/App/ContextIssues/CreateOrEdit/" + data.record.contextIssue.id;                                
                //                       }
                //                   }, 
                //	{
                //                       text: app.localize('Delete'),
                //                       visible: function () {
                //                           return _permissions.delete;
                //                       },
                //                       action: function (data) {
                //                           deleteContextIssue(data.record.contextIssue);
                //                       }
                //                   }]
                //               }
                //           },

            ]

        });

        function getContextIssues() {
            dataTable.ajax.reload();
        }

        function deleteContextIssue(contextIssue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _contextIssuesService.delete({
                            id: contextIssue.id
                        }).done(function () {
                            getContextIssues(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _contextIssuesService
                .getContextIssuesToExcel({
                    filter: $('#ContextIssuesTableFilter').val(),
                    issueTypeIssueTypeNameFilter: $('#IssueTypeIssueTypeNameFilterId').val(),
                    issueCategoryIssueCategoryNameFilter: $('#IssueCategoryIssueCategoryNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditContextIssueModalSaved', function () {
            getContextIssues();
        });

        $('#GetContextIssuesButton').click(function (e) {
            e.preventDefault();
            getContextIssues();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getContextIssues();
            }
        });
    });
})();