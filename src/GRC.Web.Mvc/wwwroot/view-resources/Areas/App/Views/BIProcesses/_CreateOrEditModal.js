(function ($) {
    app.modals.CreateOrEditBIProcessModal = function () {

        var _biProcessesService = abp.services.app.biProcesses;

        var _modalManager;
        var _$biProcessInformationForm = null;

		        var _BIProcessbiDepartmentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/BIDepartmentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_BIProcessBIDepartmentLookupTableModal.js',
            modalClass: 'BIDepartmentLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biProcessInformationForm = _modalManager.getModal().find('form[name=BIProcessInformationsForm]');
            _$biProcessInformationForm.validate();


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

        };

		          $('#OpenBIDepartmentLookupTableButton').click(function () {

            var biProcess = _$biProcessInformationForm.serializeFormToObject();

            _BIProcessbiDepartmentLookupTableModal.open({ id: biProcess.biDepartmentId, displayName: biProcess.biDepartmentDepartment }, function (data) {
                _$biProcessInformationForm.find('input[name=biDepartmentDepartment]').val(data.displayName); 
                _$biProcessInformationForm.find('input[name=biDepartmentId]').val(data.id); 
            });
        });
		
		$('#ClearBIDepartmentDepartmentButton').click(function () {
                _$biProcessInformationForm.find('input[name=biDepartmentDepartment]').val(''); 
                _$biProcessInformationForm.find('input[name=biDepartmentId]').val(''); 
        });
		
        $(document).on("click", ".AIbutton", function (e) {
            var activity = $("#riskActivity").val();
            debugger
            e.stopImmediatePropagation();
            var source = new EventSource(abp.appPath + "App/RiskHazards/GetSuggestions?Activityname=" + activity);
            abp.ui.setBusy("#" + modalId);

            source.onmessage = function (event) {
                if (event.data == "stopC" || event.data == 'stopC') {
                    debugger;

                    abp.ui.clearBusy("#" + modalId);

                    source.close(); // stop retry

                }

                if ($.isNumeric(event.data))
                    name = "Repeated[" + (parseInt(event.data) - 1) + "][description]";
                if ($.isNumeric(event.data) && event.data != "1" && event.data != ' "') {
                    $("#addHazard10").trigger("click");
                    if ($.isNumeric(event.data) || event.data == ".") {

                    }
                    else {
                        document.getElementsByName(name)[0].value += event.data;

                    }



                }
                else {

                    if (event.data == "1") {

                        //    document.getElementsByName(name)[0].value =event.data;
                    }
                    else if (event.data == ".") {

                        //    document.getElementsByName(name)[0].value =event.data;
                    }
                    else if (event.data == "stopC" || event.data == 'stopC') {

                        //    document.getElementsByName(name)[0].value =event.data;
                    }
                    else {
                        if (document.getElementsByName(name)[0].value != "")
                            document.getElementsByName(name)[0].value += event.data;
                        else
                            document.getElementsByName(name)[0].value = $.trim(event.data);

                    }

                }

            }
        });

        this.save = function () {
            if (!_$biProcessInformationForm.valid()) {
                return;
            }
            if ($('#BIProcess_BIDepartmentId').prop('required') && $('#BIProcess_BIDepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIDepartment')));
                return;
            }

            

            var biProcess = _$biProcessInformationForm.serializeFormToObject();
            
            Processes = [];
            for (i in biProcess.Repeated) {
                debugger;
                var json = {};
                json["Id"] = biProcess.Repeated[i].BIProcessId || '0';
                json["Title"] = biProcess.Repeated[i].Title || '';

                Processes.push(json);
            }

            biProcess.Processes = Processes;
            
			
			 _modalManager.setBusy(true);
			 _biProcessesService.createOrEdit(
				biProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               //  abp.event.trigger('app.createOrEditBIProcessModalSaved');
                 abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);