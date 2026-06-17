(function ($) {
    app.modals.CreateOrEditRiskHazardModal = function () {

        var _riskHazardsService = abp.services.app.riskHazards;

        var _modalManager;
        var _$riskHazardInformationForm = null;

        var _RiskHazardriskImpactLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskImpactLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazardRiskImpactLookupTableModal.js',
            modalClass: 'RiskImpactLookupTableModal'
        }); var _RiskHazardriskTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazardRiskTypeLookupTableModal.js',
            modalClass: 'RiskTypeLookupTableModal'
        }); var _RiskHazardriskActivityLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskActivityLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazardRiskActivityLookupTableModal.js',
            modalClass: 'RiskActivityLookupTableModal'
        });

        this.init = function (modalManager) {
            debugger;
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            //$('#' + modalId).on('shown.bs.modal', function () {
            //    $(document).off('focusin.modal');
            //});
            _$riskHazardInformationForm = _modalManager.getModal().find('form[name=RiskHazardInformationsForm]');
            _$riskHazardInformationForm.validate();

            modal.find('#kt_repeater_2').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    debugger;
                    $(this).find("div[id='ion'").hide();

                    var repeaterItems = $('span[id="incrementH"]').length;
                    $(this).find("span[id='incrementH'").text(repeaterItems);
                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    var params = [this];
                    debugger
                    var id = "";
                    if ($(this).find("input").length != 0) {
                        id = $(this).find("input").val();
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _riskHazardsService.delete({
                                        id: id
                                    }).done(function () {
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                        abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                        for (let i = 0; i < repeaterItems; i++) {
                                            if ((parseInt(this.innerText) - 1) == i) {
                                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                            }
                                            else if ((parseInt(this.innerText) - 1) < i) {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                            }
                                            else {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                            }
                                            // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        }
                                    });
                                }
                            }
                        );
                    }
                    else {
                        $(this).slideUp(deleteElement);
                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                        for (let i = 0; i < repeaterItems; i++) {
                            if ((parseInt(this.innerText) - 1) == i) {
                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                            }
                            else if ((parseInt(this.innerText) - 1) < i) {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                            }
                            else {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                            }
                        }
                    }
                }
            });
            function formatState(state) {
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
            function formatState1(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;
                var $state = $(
                    '<span><img class="profile-image-sm rounded-circle" /> <span></span></span>'
                );

                // Use .text() instead of HTML string concatenation to avoid script injection issues
                $state.find("span").text(state.text);
                $state.find("img").attr("src", profilePicture);

                return $state;
            }
            //modal.find(".select2-employee").select2({
            //    templateResult: formatState,
            //    templateSelection: formatState1

            //});
            $(document).on("click", ".AIbutton", function (e) {
                abp.ui.setBusy("#" + modalId);
                e.stopImmediatePropagation();
                abp.ajax({
                    url: abp.appPath + 'App/RiskHazards/GetSuggestions',
                    type: 'GET',
                    data: { Activityname: $("#riskActivity").val() }
                }).done(function (response) {
                    if (response.success && response.items && response.items.length > 0) {
                        response.items.forEach(function (item, idx) {
                            if (idx > 0) { $("#addHazard10").trigger("click"); }
                            var fields = document.getElementsByName("Repeated[" + idx + "][description]");
                            if (fields.length > 0) { fields[0].value = $.trim(item); }
                        });
                    } else if (!response.success) {
                        abp.message.error(response.message || app.localize('AIGenerationFailed'));
                    }
                }).fail(function () {
                    abp.message.error(app.localize('AIGenerationFailed') || 'AI generation failed.');
                }).always(function () {
                    abp.ui.clearBusy("#" + modalId);
                });
                /* old repeater re-init kept as reference
                $.ajax({
                    method: 'POST',
                    url: abp.appPath + "App/RiskHazards/GetSuggestions",
                    datatype: 'html',
                    async: true,
                    data: { id: $("#riskActivityId").val(), Activityname: $("#riskActivity").val() },
                    success: function (response) {
                        abp.ui.clearBusy();
                        $("#RiskHazardInformationsForm").html("")
                        $("#RiskHazardInformationsForm").html(response)
                        $('#kt_repeater_2').repeater({
                            initEmpty: false,

                            defaultValues: {
                                'text-input': 'foo'
                            },

                            show: function () {
                                debugger;
                                $(this).find("div[id='ion'").hide();

                                var repeaterItems = $('span[id="incrementH"]').length;
                                $(this).find("span[id='incrementH'").text(repeaterItems);
                                $(this).slideDown();
                            },

                            hide: function (deleteElement) {
                                var params = [this];
                                debugger
                                var id = "";
                                if ($(this).find("input").length != 0) {
                                    id = $(this).find("input").val();
                                }
                                if (id != "") {
                                    abp.message.confirm(
                                        '',
                                        app.localize('AreYouSure'),
                                        function (isConfirmed) {
                                            if (isConfirmed) {
                                                _riskHazardsService.delete({
                                                    id: id
                                                }).done(function () {
                                                    $(this).slideUp(deleteElement);
                                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                    abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                                    var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                                    for (let i = 0; i < repeaterItems; i++) {
                                                        if ((parseInt(this.innerText) - 1) == i) {
                                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                        }
                                                        else if ((parseInt(this.innerText) - 1) < i) {
                                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                                        }
                                                        else {
                                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                                        }
                                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                    }
                                                });
                                            }
                                        }
                                    );
                                }
                                else {
                                    $(this).slideUp(deleteElement);
                                    var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                    for (let i = 0; i < repeaterItems; i++) {
                                        if ((parseInt(this.innerText) - 1) == i) {
                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else if ((parseInt(this.innerText) - 1) < i) {
                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                        }
                                        else {
                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                        }
                                    }
                                }
                            }
                        });

                    }
                }); */
            });

        };

        $('#OpenRiskImpactLookupTableButton').click(function () {

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            _RiskHazardriskImpactLookupTableModal.open({ id: riskHazard.riskImpactId, displayName: riskHazard.riskImpactTitle }, function (data) {
                _$riskHazardInformationForm.find('input[name=riskImpactTitle]').val(data.displayName);
                _$riskHazardInformationForm.find('input[name=riskImpactId]').val(data.id);
            });
        });



        $('#ClearRiskImpactTitleButton').click(function () {
            _$riskHazardInformationForm.find('input[name=riskImpactTitle]').val('');
            _$riskHazardInformationForm.find('input[name=riskImpactId]').val('');
        });

        $('#OpenRiskTypeLookupTableButton').click(function () {

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            _RiskHazardriskTypeLookupTableModal.open({ id: riskHazard.riskTypeId, displayName: riskHazard.riskTypeTitle }, function (data) {
                _$riskHazardInformationForm.find('input[name=riskTypeTitle]').val(data.displayName);
                _$riskHazardInformationForm.find('input[name=riskTypeId]').val(data.id);
            });
        });

        $('#ClearRiskTypeTitleButton').click(function () {
            _$riskHazardInformationForm.find('input[name=riskTypeTitle]').val('');
            _$riskHazardInformationForm.find('input[name=riskTypeId]').val('');
        });

        $('#OpenRiskActivityLookupTableButton').click(function () {

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            _RiskHazardriskActivityLookupTableModal.open({ id: riskHazard.riskActivityId, displayName: riskHazard.riskActivityActivity }, function (data) {
                _$riskHazardInformationForm.find('input[name=riskActivityActivity]').val(data.displayName);
                _$riskHazardInformationForm.find('input[name=riskActivityId]').val(data.id);
            });
        });

        $('#ClearRiskActivityActivityButton').click(function () {
            _$riskHazardInformationForm.find('input[name=riskActivityActivity]').val('');
            _$riskHazardInformationForm.find('input[name=riskActivityId]').val('');
        });



        this.save = function () {
            if (!_$riskHazardInformationForm.valid()) {
                return;
            }
            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            var checkIsRisk = $("#checkIsRisk").val();
            if (checkIsRisk == "false") {
                Hazards = [];
                for (i in riskHazard.Repeated) {
                    debugger;
                    var json = {};
                    json["Id"] = riskHazard.Repeated[i].RiskHazardId || '0';
                    json["Description"] = riskHazard.Repeated[i].description || '';
                    json["RiskActivityId"] = $("#riskActivityId").val();

                    Hazards.push(json);
                }

                riskHazard.Hazards = Hazards;
            }
            //if ($('#RiskHazard_RiskImpactId').prop('required') && $('#RiskHazard_RiskImpactId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('RiskImpact')));
            //    return;
            //}
            //if ($('#RiskHazard_RiskTypeId').prop('required') && $('#RiskHazard_RiskTypeId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('RiskType')));
            //    return;
            //}
            //if ($('#RiskHazard_RiskActivityId').prop('required') && $('#RiskHazard_RiskActivityId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('RiskActivity')));
            //    return;
            //}


            _modalManager.setBusy(true);
            _riskHazardsService.createOrEdit(
                riskHazard
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
              //  abp.event.trigger('app.createOrEditRiskHazardModalSaved');
             //   abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });
                abp.event.trigger('app.UpdateActivity', { id: $("#riskId").val() });

            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);

