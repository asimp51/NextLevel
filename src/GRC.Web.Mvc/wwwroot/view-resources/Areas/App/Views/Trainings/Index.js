(function () {
    $(function () {

        var _$trainingsTable = $('#TrainingsTable');
        var _$personnelTable = $('#PersonnelTable');
        var _$roleTable = $('#RoleTable');
        var _$designationTable = $('#DesignationTable');
        var _$departmentTable = $('#DepartmentTable');
        $('#organization_UnitIds').select2({
            placeholder: "Select Company",
            allowClear: false,
            width: 'resolve'
        });

        var _trainingsService = abp.services.app.trainings;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Trainings.Create'),
            edit: abp.auth.hasPermission('Pages.Trainings.Edit'),
            'delete': abp.auth.hasPermission('Pages.Trainings.Delete'),

        };

        var _createOrEditModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetTrainingsList',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetTrainingList.js',
            modalClass: 'CreateOrEditTrainingModal'
        });

        var _createOrEditModal2 = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetTrainigsMatrix',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetMatrix.js',
            modalClass: 'CreateOrEditTrainingModal'
        });

        var _createOrEditModal3 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetDesignationTrainigsList',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetDesignationTrainigsList.js',
            modalClass: 'CreateOrEditDesignationModal'
        });

        var _createOrEditModal4 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetDepartmentTrainigsList',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetDepartmentTrainigsList.js',
            modalClass: 'CreateOrEditDepartmentModal'
        });

        $(document).on("click", "#Search", function (e) {
            debugger
            var Users = $('#Users option:selected')
                .toArray().map(item => item.value);

            var SkillSets = $('#SkillSets option:selected')
                .toArray().map(item => item.value);


            var Departments = $('#department option:selected')
                .toArray().map(item => item.value);

            if (Users.length != 0) {
                var movies = $('input[name="rowId[]"]').map(function () {
                    return this.value;
                }).get();
                $.each(movies, function (index, value) {
                    debugger;
                    var d = value.substring(1);

                    if (jQuery.inArray(d, Users) != -1) {
                        //     console.log("is in array");
                        if ($("tr#" + value).is(':hidden')) {
                            $("tr#" + value).show();

                        }
                    }
                    else {
                        $("tr#" + value).hide();
                        //     console.log("is NOT in array");
                    }

                    //$("tr#R" + value).each(function () {
                    //   if (!$(this).is(':hidden')) {
                    //    alert('visible');
                    //    }
                    //  });
                });
            }
            //$.each(SkillSets, function (index, value) {
            //    debugger;
            //    $('th:nth-child(5), td:nth-child(5)').hide();
            // ///   $('th:nth-child(' + index + '), td:nth-child(' + index + ')')[(index !=0) ? 'show' : 'hide']();

            //});


            //   _createOrEditModal2.close()

            // _createOrEditModal2.open({ UserIds: Users, SkillSetIds: SkillSets, DepartmentIds: Departments })
        });
        $(document).on("click", ".add", function (e) {
            debugger
            _createOrEditModal1.open({ trainingId: this.id, isEdit: true })
        });
        $(document).on("click", ".book", function (e) {

            _createOrEditModal1.open({ trainingId: this.id, isEdit: false })
        });

        $(document).on("click", "#GetTrainingMatrixButton", function (e) {

            _createOrEditModal2.open()
        });
        var _viewTrainingModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Trainings/ViewtrainingModal',
            modalClass: 'ViewTrainingModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z");
        }

        var dataTable = _$personnelTable.DataTable({
            paging: true,
            serverSide: true,
            searching: false,
            processing: false,
            responsive: true,

            listAction: {
                ajaxFunction: _trainingsService.getAllPersonnel,
                inputFilter: function () {
                    return {
                        filter: $('#UsersTableFilter').val(),
                        //  companyFilter: $('#organization_UnitIds').val()

                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 4,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ Id: data.record.id });

                                }
                            },

                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return false;
                                },
                                action: function (data) {
                                    deleteTraining(data.record.training);
                                }
                            }]
                    }
                },

                {
                    targets: 0,
                    data: "fullName",
                    name: "userName",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.id + "&profilePictureId=" + row.profilePictureId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img height='24px'/>")
                                .addClass("img-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName);
                        return $container[0].outerHTML;
                    }
                },

                {
                    targets: 1,
                    data: "department",
                    render: function (department) {
                        if (department == undefined)
                            return ""
                        else
                            return department;
                    }
                },
                {
                    targets: 2,
                    data: "designation",
                    render: function (designation) {
                        if (designation == undefined)
                            return ""
                        else
                            return designation;
                    }
                },
                //{
                //    targets: 3,
                //    data: "roles",
                //    orderable: false,
                //    render: function (roles) {
                //        var roleNames = '';
                //        for (var j = 0; j < roles.length; j++) {
                //            if (roleNames.length) {
                //                roleNames = roleNames + ', ';
                //            }

                //            roleNames = roleNames + roles[j].roleName;
                //        }

                //        return roleNames;
                //    }
                //},
                {
                    targets: 3,
                    data: "trainingCount"
                },
            ]
        });


        //$('#PersonnelTable').on('click', 'tbody tr', function () {
        //    debugger
        //    var row = dataTable.row($(this)).data();
        //    if (row.id == abp.session.userId || _permissions.edit == true || _permissions.create == true)
        //    _createOrEditModal.open({ Id: row.id });

        //});


        var dataTable1 = _$designationTable.DataTable({
            paging: true,
            serverSide: true,
            searching: false,
            processing: false,
            responsive: true,

            listAction: {
                ajaxFunction: _trainingsService.getAllDesignation,
                inputFilter: function () {
                    return {
                        filter: $('#UsersTableFilter').val(),
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    //   _createOrEditModal.open({ Id: data.record.id });

                                }
                            },

                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return false;
                                },
                                action: function (data) {
                                    deleteTraining(data.record.training);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "ltDesignation.designationTitle",
                    name: "designationTitle"
                },
                {
                    targets: 1,
                    data: "personnelCount",

                },

                {
                    targets: 2,
                    data: "trainingCount"
                },
            ]
        });


        $('#DesignationTable').on('click', 'tbody tr', function () {
            debugger
            var row = dataTable1.row($(this)).data();
            _createOrEditModal1.open({ Id: row.id });

        });




        var dataTable2 = _$departmentTable.DataTable({
            paging: true,
            serverSide: true,
            searching: false,
            processing: false,
            responsive: true,

            listAction: {
                ajaxFunction: _trainingsService.getAllDepartment,
                inputFilter: function () {
                    return {
                        filter: $('#UsersTableFilter').val(),
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    //    _createOrEditModal.open({ Id: data.record.id });

                                }
                            },

                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return false;
                                },
                                action: function (data) {
                                    deleteTraining(data.record.training);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "department.displayName",
                    name: "displayName"
                },
                {
                    targets: 1,
                    data: "personnelCount",

                },

                {
                    targets: 2,
                    data: "trainingCount"
                },
            ]
        });


        $('#DepartmentTable').on('click', 'tbody tr', function () {
            debugger
            var row = dataTable2.row($(this)).data();
            //    _createOrEditModal2.open({ Id: row.id });

        });
        function getTrainings() {
            dataTable.ajax.rel
            oad();
        }

        function deleteTraining(training) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _trainingsService.delete({
                            id: training.id
                        }).done(function () {
                            getTrainings(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $(document).on('click', '#ShowAdvancedFiltersSpan', function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });
        $(document).on('click', '#HideAdvancedFiltersSpan', function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });


        $(document).on('click', '#ShowAdvancedFiltersSpan1', function () {
            $('#ShowAdvancedFiltersSpan1').hide();
            $('#HideAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideDown();
        });
        $(document).on('click', '#HideAdvancedFiltersSpan1', function () {
            $('#HideAdvancedFiltersSpan1').hide();
            $('#ShowAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideUp();
        });



        $('#CreateNewTrainingButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _trainingsService
                .getTrainingsToExcel({
                    filter: $('#TrainingsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTrainingModalSaved', function () {
            getTrainings();
        });

        $('#GetTrainingsButton').click(function (e) {
            e.preventDefault();
            getTrainings();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getTrainings();
            }
        });



    });
})();
