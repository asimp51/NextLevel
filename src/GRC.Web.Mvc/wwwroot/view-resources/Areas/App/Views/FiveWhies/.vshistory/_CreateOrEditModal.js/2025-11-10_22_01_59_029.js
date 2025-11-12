ï»¿(function ($) {
    app.modals.CreateOrEditFiveWhyModal = function () {

        var _fiveWhiesService = abp.services.app.fiveWhies;

        var _modalManager;
        var _$fiveWhyInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$fiveWhyInformationForm = _modalManager.getModal().find('form[name=FiveWhyInformationsForm]');
            _$fiveWhyInformationForm.validate();
            debugger
            $('#kt_repeater_18').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    debugger;
                    var repeaterItems = $('span[id="increment"]').length;
                    $(this).find("span[id='increment'").text(repeaterItems);
                    var id = $(this).find("a")[1].id;
                   $(this).find("a[id='" + id + "'").attr('id', "0");
                    $(this).find("a[id='0'").hide();

                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    debugger;

                    var id = $(this).find("a")[1].id;
                    id = id.split("-");

                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                    var innettext = this.innerText;
                    if (id[0] != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {

                                    _fiveWhiesService.delete({
                                        id: id[0]
                                    }).done(function () {
                                        // getFiveWhies(true);
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                        for (let i = 0; i < repeaterItems; i++) {
                                            if ((parseInt(innettext) - 1) == i) {
                                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                            }
                                            else if ((parseInt(innettext) - 1) < i) {
                                                $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                            }
                                            else {
                                                $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                            }
                                            // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        }
                                    });
                                }
                                else {
                                    $(this).slideUp(deleteElement);

                                    for (let i = 0; i < repeaterItems; i++) {
                                        if ((parseInt(innettext) - 1) == i) {
                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else if ((parseInt(innettext) - 1) < i) {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                        }
                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    }

                                }
                            }

                        );


                    }
                    else {
                        $(this).slideUp(deleteElement);
                    }
                }
            });

            var currentUrl = window.location.href;

            // Check if "Incident" is present in the URL  
            if (currentUrl.includes("Incidents")) {
                modal.find('#IncidentId').val($("#id").val());
            } else {
                modal.find('#CARId').val($("#id").val());
            }  



        };
        abp.event.on('app.GetFiveWhy', function (data) {
            getFiveWhyTable(data);
        });

        function getFiveWhyTable(data) {
            debugger;

            $.ajax({
                dataType: "html",
                type: "post",
                url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                data: { id: $("#ParentLeadid").val(), Type: data.Type },
                async: false,
                success: function (data) {
                    debugger;
                    $("#WhysTables").html("");
                    $("#WhysTables").html(data);


                }
            });
        }

        abp.event.on('app.createOrEditFiveWhy', function (data) {
            getFiveWhy(data.Id);
        });
        function getFiveWhy(data) {
            debugger;
           
            $.ajax({
                dataType: "html",
                type: "post",
                url: abp.appPath + "App/FiveWhies/GetWhysVC",
                data: { id: data, isEdit: true, leadId: $("#ParentLeadid").val(), Type: $("#Type").val()},
                async: false,
                success: function (data) {
                    $("#5Whys").html("");
                    $("#5Whys").html(data);
                   // abp.event.trigger('app.GetFiveWhy', { Type: $("#Type").val() });

                    $('#kt_repeater_18').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            var repeaterItems = $('span[id="increment"]').length;
                            $(this).find("span[id='increment'").text(repeaterItems);
                            var id = $(this).find("a")[1].id;
                            $(this).find("a[id='" + id + "'").attr('id', "0");
                            $(this).find("a[id='0'").hide();

                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            debugger;
                            var id = $(this).find("a")[1].id;
                            id = id.split("-");

                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                            var innettext = this.innerText;
                            abp.message.confirm(
                                '',
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        if (id[0] != "0") {
                                            _fiveWhiesService.delete({
                                                id: id[0]
                                            }).done(function () {
                                            //    getFiveWhies(true);
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(innettext) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(innettext) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }
                                            });
                                        }
                                        else {
                                            $(this).slideUp(deleteElement);

                                            for (let i = 0; i < repeaterItems; i++) {
                                                if ((parseInt(innettext) - 1) == i) {
                                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                }
                                                else if ((parseInt(innettext) - 1) < i) {
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                }
                                                else {
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                }
                                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            }

                                        }
                                    }
                                }
                            );



                        }
                    });

                }
            });
        }
        $(document).on('click', "#button-addon2", function (event) {
            event.stopImmediatePropagation();
            debugger
            var id = this.value.split('-');
          
          
                $("#button-addon2").val(this.value);

            

            getFiveWhy(id[1],true)
        });
        $(document).on('click', ".addWhy", function (event) {
            event.stopImmediatePropagation();
            var id = this.id.split('-');
            debugger;
            $("#FiveWhy_Question").val($("#Question" + id[0]).val());
            $("#Wid").val(id[0]);
            $("#Parentid").val(id[1]);

            $("#button-addon2").show();
            $("#button-addon2").val(this.id);
            getFiveWhy(id[0])
        });
        this.save = function () {
            if (!_$fiveWhyInformationForm.valid()) {
                return;
            }
            debugger;
            var fiveWhy = _$fiveWhyInformationForm.serializeFormToObject();
            Whys = [];
            for (i in fiveWhy.Repeated) {
                var json = {};
                json["Id"] = fiveWhy.Repeated[i].WhyId || '0';
                json["Question"] = fiveWhy.Repeated[i].question || '';
                json["ParentId"] = $("#Parentid").val() || '';

                Whys.push(json);
            }

            fiveWhy.Whys = Whys;
			 _modalManager.setBusy(true);
			 _fiveWhiesService.createOrEdit(
				fiveWhy
             ).done(function (data) {
                 debugger;
               abp.notify.info(app.localize('SavedSuccessfully'));
              // _modalManager.close();
                 if ($("#Wid").val() == "") {
                     $("#ParentLeadid").val(data);
                     if ($("#Parentid").val() == "") {
                         $("#FiveId").val(data);
                         $(".viewDiv").show();
                         $(".downloadRCA").show();
                         $(".viewRCA").attr("id", data);
                         $(".rcaMethod").hide();


                     }
                 }
                 
                 abp.event.trigger('app.createOrEditFiveWhy', { Id: data }); 
               //  abp.event.trigger('app.GetFiveWhy', { Type: $("#rcaMethod").val() });
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);

