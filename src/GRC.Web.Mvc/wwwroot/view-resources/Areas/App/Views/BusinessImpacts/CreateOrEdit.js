(function () {
    $(function () {
        var _businessImpactsService = abp.services.app.businessImpacts;

        var _$businessImpactInformationForm = $('form[name=BusinessImpactInformationsForm]');
        _$businessImpactInformationForm.validate();

        var _createOrEditHModal = new app.XL1ModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIProcessModal'
        });

        var _createOrEditRModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIDepartments/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIDepartmentModal'
        });
        function formatState(state) {
            debugger;
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }

        //debugger;
        $(".select2-employee").select2();

        $(document).on("click", ".addhazard", function () {
            debugger
            var id = this.id;
            var activity = $(this).data("title");
            var ImpactId = $(this).data("impactid");

            _createOrEditHModal.open({ id: id, Activityname: activity, ImpactId: ImpactId });

        });

        $(document).on("click", ".addrisk", function () {
            var id = this.id;
            var activity = $(this).data("title");
            var ImpactId = $(this).data("impactid");
            _createOrEditRModal.open({ id: id, Activityname: activity, ImpactId: ImpactId });

        });


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        abp.event.on('app.UpdateActivity', function (input) {

            abp.ui.setBusy();
            //   e.preventDefault()

            $.get(abp.appPath + "App/BusinessImpacts/UpdateDepartmentsVC",
                { Departments: input.departments, businessImpactId: input.id },
                function (data) {
                    $(".RiskActivity").html(" ");
                    debugger
                    $(".RiskActivity").html(data);
                    //$('#kt_repeater_1').repeater({
                    //    initEmpty: false,

                    //    defaultValues: {
                    //        'text-input': 'foo'
                    //    },

                    //    show: function () {
                    //        debugger;
                    //        $(this).find("div[id='ion'").hide();

                    //        var repeaterItems = $('span[id="increment"]').length;
                    //        $(this).find("span[id='increment'").text(repeaterItems);
                    //        //var el = $(this).prev().find(".R").children().children("input").attr("id");
                    //        //el = parseInt(el.slice(-1));

                    //        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                    //        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                    //        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                    //        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                    //        //}
                    //        debugger;
                    //        if ($(this).find("a").length != 0) {
                    //            var id = $(this).find("a")[0].id;
                    //            $(this).find("a[id='" + id + "'").attr('id', "");
                    //            $(this).find("div[class='input-group-append'").attr('id', "");

                    //            $(this).find("div")[6].innerHTML = "";

                    //        }
                    //        $(this).slideDown();
                    //    },

                    //    hide: function (deleteElement) {
                    //        var params = [this];
                    //        debugger
                    //        var id = "";
                    //        if ($(this).find("a").length != 0) {
                    //            id = $(this).find("a")[0].id;
                    //        }
                    //        if (id != "") {
                    //            abp.message.confirm(
                    //                '',
                    //                app.localize('AreYouSure'),
                    //                function (isConfirmed) {
                    //                    if (isConfirmed) {
                    //                        _riskActivitiesService.delete({
                    //                            id: id
                    //                        }).done(function () {
                    //                            $(this).slideUp(deleteElement);
                    //                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                    //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                    //                            for (let i = 0; i < repeaterItems; i++) {
                    //                                if ((parseInt(this.innerText) - 1) == i) {
                    //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                                }
                    //                                else if ((parseInt(this.innerText) - 1) < i) {
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                                }
                    //                                else {
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                    //                                }
                    //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                            }

                    //                        });
                    //                    }
                    //                }
                    //            );
                    //        }
                    //        else {
                    //            $(this).slideUp(deleteElement);
                    //            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                    //            for (let i = 0; i < repeaterItems; i++) {
                    //                if ((parseInt(this.innerText) - 1) == i) {
                    //                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                }
                    //                else if ((parseInt(this.innerText) - 1) < i) {
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                }
                    //                else {
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                    //                }
                    //                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //            }

                    //        }

                    //    }
                    //});

                }).always(function () {
                    abp.ui.clearBusy();
                });

        });


        //$('#kt_repeater_1').repeater({
        //    initEmpty: false,

        //    defaultValues: {
        //        'text-input': 'foo'
        //    },

        //    show: function () {
        //        debugger;
        //        $(this).find("div[id='ion'").hide();

        //        var repeaterItems = $('span[id="increment"]').length;
        //        $(this).find("span[id='increment'").text(repeaterItems);
        //        //var el = $(this).prev().find(".R").children().children("input").attr("id");
        //        //el = parseInt(el.slice(-1));

        //        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
        //        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
        //        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
        //        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

        //        //}
        //        debugger;
        //        if ($(this).find("a").length != 0) {
        //            var id = $(this).find("a")[0].id;
        //            $(this).find("a[id='" + id + "'").attr('id', "");
        //            $(this).find("div[class='input-group-append'").attr('id', "");

        //            $(this).find("div")[6].innerHTML = "";

        //        }
        //        $(this).slideDown();
        //    },

        //    hide: function (deleteElement) {
        //        var params = [this];
        //        debugger
        //        var id = "";
        //        if ($(this).find("a").length != 0) {
        //            id = $(this).find("a")[0].id;
        //        }
        //        if (id != "") {
        //            abp.message.confirm(
        //                '',
        //                app.localize('AreYouSure'),
        //                function (isConfirmed) {
        //                    if (isConfirmed) {
        //                        _riskActivitiesService.delete({
        //                            id: id
        //                        }).done(function () {
        //                            $(this).slideUp(deleteElement);
        //                            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                            for (let i = 0; i < repeaterItems; i++) {
        //                                if ((parseInt(this.innerText) - 1) == i) {
        //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                }
        //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                            }

        //                        });
        //                    }
        //                }
        //            );
        //        }
        //        else {
        //            $(this).slideUp(deleteElement);
        //            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //            for (let i = 0; i < repeaterItems; i++) {
        //                if ((parseInt(this.innerText) - 1) == i) {
        //                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                }
        //                else if ((parseInt(this.innerText) - 1) < i) {
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                }
        //                else {
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                }
        //                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //            }

        //        }

        //    }
        //});


        $('#organizationUnits').on('change', function () {
            debugger;
            var selectedOptions = $(this).find(':selected').map(function () {
                return $(this).val();
            }).get().join(', ');
            console.log('Selected options:', selectedOptions);
            abp.event.trigger('app.UpdateActivity', { departments: selectedOptions, businessImpactId: $("#id").val() })
        });
        function save(successCallback) {
            if (!_$businessImpactInformationForm.valid()) {
                return;
            }


            debugger;
            var businessImpact = _$businessImpactInformationForm.serializeFormToObject();
            Departments = [];
            //var OrganizationUnits = [];
            //$("#OrganizationUnits :selected").each(function () {

            //    OrganizationUnits.push(this.value);
            //});
            //for (i in businessImpact.Repeated) {
            //    var json = {};
            //    json["Id"] = businessImpact.Repeated[i].BusinessImpactId || '0';
            //    json["Department"] = businessImpact.Repeated[i].Department || '0';

            //    Departments.push(json);
            //}
            var selectedOptions = $("#organizationUnits").find(':selected').map(function () {
                return $(this).val();
            }).get().join(', ');
            var selectedOptions1 = $("#teams").find(':selected').map(function () {
                return $(this).val();
            }).get().join(', ');
            // businessImpact.Departments = Departments,
            businessImpact.OrganizationUnits = selectedOptions;
            businessImpact.Teams = selectedOptions1;


            abp.ui.setBusy();
            _businessImpactsService.createOrEdit(
                businessImpact
            ).done(function (data) {
                $("#id").val(data);

                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditBusinessImpactModalSaved');
                abp.event.trigger('app.UpdateActivity', { departments: selectedOptions, id: data });

                //if(typeof(successCallback)==='function'){
                //     successCallback();
                //}
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$businessImpactInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/BusinessImpacts";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });


    });
})();