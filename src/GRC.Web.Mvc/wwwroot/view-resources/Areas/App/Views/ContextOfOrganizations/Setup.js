(function () {
    $(function () {

        var _$issueCategoriesTable = $('#IssueCategoriesTable');
        var _issueCategoriesService = abp.services.app.issueCategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IssueCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSIssueCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblQMSIssueCategoryModal'
        });



        $('#CreateNewTblQMSIssueCategoryButton').click(function () {
            _createOrEditModal.open();
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IssueCategories.Create'),
            edit: abp.auth.hasPermission('Pages.IssueCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.IssueCategories.Delete')
        };



        var _viewIssueCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IssueCategories/ViewissueCategoryModal',
            modalClass: 'ViewIssueCategoryModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$issueCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            bFilter: false,

            processing: true,
            listAction: {
                ajaxFunction: _issueCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IssueCategoriesTableFilter').val(),
                        issueCategoryNameFilter: $('#IssueCategoryNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    //width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        window.location = "/App/IssueCategories/ViewIssueCategory/" + data.record.issueCategory.id;
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.issueCategory.id });

                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIssueCategory(data.record.issueCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "issueCategory.issueCategoryName",
                    name: "issueCategoryName"
                }
            ]
        });

        function getIssueCategories() {
            dataTable.ajax.reload();
        }

        function deleteIssueCategory(issueCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _issueCategoriesService.delete({
                            id: issueCategory.id
                        }).done(function () {
                            getIssueCategories(true);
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
            _issueCategoriesService
                .getIssueCategoriesToExcel({
                    filter: $('#IssueCategoriesTableFilter').val(),
                    issueCategoryNameFilter: $('#IssueCategoryNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIssueCategoryModalSaved', function () {
            getIssueCategories();
        });

        $('#GetIssueCategoriesButton').click(function (e) {
            e.preventDefault();
            getIssueCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIssueCategories();
            }
        });
    });

    ///////////////////////////////////////////////////////// Context Issue //////////////////////////////////////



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

    var _createOrEditModal1 = new app.ModalManager({
        viewUrl: abp.appPath + 'App/ContextIssues/CreateOrEditModal',
        scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ContextIssues/_CreateOrEditModal.js',
        modalClass: 'CreateOrEditContextIssuesModal'
    });


    var getDateFilter = function (element) {
        if (element.data("DateTimePicker").date() == null) {
            return null;
        }
        return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
    }

    var dataTable1 = _$contextIssuesTable.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        bFilter: false,
        "aaSorting": [1, 'asc'],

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
        columnDefs: [
            {
                // width: 120,
                targets: 2,
                data: null,
                orderable: false,
                autoWidth: false,
                defaultContent: '',
                rowAction: {
                    cssClass: '',
                    text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                    items: [
                        //{
                        //                          text: app.localize('View'),
                        //                          action: function (data) {
                        //                              window.location="/App/ContextIssues/ViewContextIssue/" + data.record.contextIssue.id;
                        //                          }
                        //                  },
                        {
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                                _createOrEditModal1.open({ id: data.record.contextIssue.id });
                            }
                        },
                        {
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteContextIssue(data.record.contextIssue);
                            }
                        }]
                }
            },

            {
                targets: 0,
                name: "issueTypeId",
                data: "contextIssue.issueTypeId",
                bSortable: false,
                render: (data, type, row, meta) => {
                    debugger;
                    var issueType = {
                        1:
                        {
                            'title': 'Internal',
                            'class': 'badge-warning'
                        },
                        2:
                        {
                            'title': 'External',
                            'class': 'badge-success'
                        },

                    };
                    if (typeof issueType[data] === 'undefined') {
                        return data;
                    }
                    return '<span>' + issueType[data].title + '</span>';


                }

            },
            {
                targets: 1,
                data: "organizationUnitName",
                name: "organizationUnitFk.displayName"
            },
            //{
            //    targets: 1,
            //    data: "issueCategoryIssueCategoryName",
            //    name: "issueCategoryFk.issueCategoryName"
            //}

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
        dataTable1.ajax.reload();
    }

    $('#CreateNewContextIssueButton').click(function () {
        _createOrEditModal1.open();
    });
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


    ////////////////////////////////////////////////// Issue Type /////////////////////////////////////////


    var _$issueTypesTable = $('#IssueTypesTable');
    var _issueTypesService = abp.services.app.issueTypes;
    var _createOrEditModal2 = new app.ModalManager({
        viewUrl: abp.appPath + 'App/IssueTypes/CreateOrEditModal',
        scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSIssueTypes/_CreateOrEditModal.js',
        modalClass: 'CreateOrEditTblQMSIssueTypesModal'
    });




    $('.date-picker').datetimepicker({
        locale: abp.localization.currentLanguage.name,
        format: 'L'
    });

    var _permissions = {
        create: abp.auth.hasPermission('Pages.IssueTypes.Create'),
        edit: abp.auth.hasPermission('Pages.IssueTypes.Edit'),
        'delete': abp.auth.hasPermission('Pages.IssueTypes.Delete')
    };



    var _viewIssueTypeModal = new app.ModalManager({
        viewUrl: abp.appPath + 'App/IssueTypes/ViewissueTypeModal',
        modalClass: 'ViewIssueTypeModal'
    });




    var getDateFilter = function (element) {
        if (element.data("DateTimePicker").date() == null) {
            return null;
        }
        return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
    }

    var dataTable2 = _$issueTypesTable.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        bFilter: false,

        listAction: {
            ajaxFunction: _issueTypesService.getAll,
            inputFilter: function () {
                return {
                    filter: $('#IssueTypesTableFilter').val(),
                    issueTypeNameFilter: $('#IssueTypeNameFilterId').val()
                };
            }
        },
        columnDefs: [
            {
                width: 120,
                targets: 0,
                data: null,
                orderable: false,
                autoWidth: false,
                defaultContent: '',
                rowAction: {
                    cssClass: 'btn btn-brand dropdown-toggle',
                    text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                    items: [
                        //{
                        //    text: app.localize('View'),
                        //    action: function (data) {
                        //        window.location = "/App/IssueTypes/ViewIssueType/" + data.record.issueType.id;
                        //    }
                        //},
                        {
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                                _createOrEditModal2.open({ id: data.record.issueType.id });
                            }
                        },
                        {
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIssueType(data.record.issueType);
                            }
                        }]
                }
            },
            {
                targets: 1,
                data: "issueType.issueTypeName",
                name: "issueTypeName"
            }
        ]
    });

    function getIssueTypes() {
        dataTable2.ajax.reload();
    }

    function deleteIssueType(issueType) {
        abp.message.confirm(
            '',
            app.localize('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _issueTypesService.delete({
                        id: issueType.id
                    }).done(function () {
                        getIssueTypes(true);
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

    $('#CreateNewTblQMSIssueTypeButton').click(function () {
        _createOrEditModal2.open();
    });

    $('#ExportToExcelButton').click(function () {
        _issueTypesService
            .getIssueTypesToExcel({
                filter: $('#IssueTypesTableFilter').val(),
                issueTypeNameFilter: $('#IssueTypeNameFilterId').val()
            })
            .done(function (result) {
                app.downloadTempFile(result);
            });
    });

    abp.event.on('app.createOrEditIssueTypeModalSaved', function () {
        getIssueTypes();
    });

    $('#GetIssueTypesButton').click(function (e) {
        e.preventDefault();
        getIssueTypes();
    });

    $(document).keypress(function (e) {
        if (e.which === 13) {
            getIssueTypes();
        }
    });

    /////////////////////////////////////////////////////// Interested Parties //////////////////////////////////////////////////


    var _$interestedPartiesTable = $('#InterestedPartiesTable');
    var _interestedPartiesService = abp.services.app.interestedParties;

    $('.date-picker').datetimepicker({
        locale: abp.localization.currentLanguage.name,
        format: 'L'
    });

    var _permissions = {
        create: abp.auth.hasPermission('Pages.InterestedParties.Create'),
        edit: abp.auth.hasPermission('Pages.InterestedParties.Edit'),
        'delete': abp.auth.hasPermission('Pages.InterestedParties.Delete')
    };

    var _createOrEditModal = new app.ModalManager({
        viewUrl: abp.appPath + 'App/InterestedParties/CreateOrEditModal',
        scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InterestedParties/_CreateOrEditModal.js',
        modalClass: 'CreateOrEditInterestedPartyModal'
    });

    var _viewInterestedPartyModal = new app.ModalManager({
        viewUrl: abp.appPath + 'App/InterestedParties/ViewinterestedPartyModal',
        modalClass: 'ViewInterestedPartyModal'
    });




    var getDateFilter = function (element) {
        if (element.data("DateTimePicker").date() == null) {
            return null;
        }
        return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
    }

    var dataTable = _$interestedPartiesTable.DataTable({
        paging: true,
        serverSide: true,
        processing: true,
        listAction: {
            ajaxFunction: _interestedPartiesService.getAll,
            inputFilter: function () {
                return {
                    filter: $('#InterestedPartiesTableFilter').val(),
                    interestedPartyNameFilter: $('#InterestedPartyNameFilterId').val()
                };
            }
        },
        columnDefs: [
            {
                width: 120,
                targets: 0,
                data: null,
                orderable: false,
                autoWidth: false,
                defaultContent: '',
                rowAction: {
                    cssClass: 'btn btn-brand dropdown-toggle',
                    text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                    items: [
                        {
                            text: app.localize('View'),
                            action: function (data) {
                                _viewInterestedPartyModal.open({ id: data.record.interestedParty.id });
                            }
                        },
                        {
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                                _createOrEditModal.open({ id: data.record.interestedParty.id });
                            }
                        },
                        {
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInterestedParty(data.record.interestedParty);
                            }
                        }]
                }
            },
            {
                targets: 1,
                data: "interestedParty.interestedPartyName",
                name: "interestedPartyName"
            }
        ]
    });

    function getInterestedParties() {
        dataTable.ajax.reload();
    }

    function deleteInterestedParty(interestedParty) {
        abp.message.confirm(
            '',
            app.localize('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _interestedPartiesService.delete({
                        id: interestedParty.id
                    }).done(function () {
                        getInterestedParties(true);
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

    $('#CreateNewInterestedPartyButton').click(function () {
        _createOrEditModal.open();
    });

    $('#ExportToExcelButton').click(function () {
        _interestedPartiesService
            .getInterestedPartiesToExcel({
                filter: $('#InterestedPartiesTableFilter').val(),
                interestedPartyNameFilter: $('#InterestedPartyNameFilterId').val()
            })
            .done(function (result) {
                app.downloadTempFile(result);
            });
    });

    abp.event.on('app.createOrEditInterestedPartyModalSaved', function () {
        getInterestedParties();
    });

    $('#GetInterestedPartiesButton').click(function (e) {
        e.preventDefault();
        getInterestedParties();
    });

    $(document).keypress(function (e) {
        if (e.which === 13) {
            getInterestedParties();
        }
    });

})();