(function () {
    $(function () {
        var _formBuildersService = abp.services.app.formBuilders;

        var _$formBuilderInformationForm = $('form[name=FormBuilderInformationsForm]');
        _$formBuilderInformationForm.validate();

        var _FormBuilderorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormBuilders/_FormBuilderOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });

        var options = {
            disableFields: ['autocomplete', 'button', 'hidden'],
            disabledActionButtons: ['clear', 'data', 'save'],

        };

        //var formBuilder1 = $('.fb-editor').formBuilder(options);
        ////   formBuilder1.actions.setLang(abp.localization.currentLanguage.name)

        //debugger
        //formBuilder1.promise.then(formBuilder => {
        //    // after the builder loads, do you stuff here
        //    var formData = $("#FormBuilder_JsonData").val();

        //    formBuilder1.actions.setData(formData);
        //});



        const creatorOptions = {
            showLogicTab: true,
            showThemeTab: true,
            isAutoSave: false
        };



        const surveyJson = {
            "title": "F-37 EMERGENCY DRILL REPORT",
            "showProgressBar": "top",
            "pages": [
                {
                    "name": "page1",
                    "elements": [
                        {
                            "type": "text",
                            "name": "person_completing",
                            "title": "Person Completing"
                        },
                        {
                            "type": "text",
                            "name": "form_designation",
                            "title": "Form and Designation"
                        },
                        {
                            "type": "text",
                            "name": "date",
                            "title": "Date",
                            "inputType": "date"
                        },
                        {
                            "type": "text",
                            "name": "time_alarm_sounded",
                            "title": "Time Alarm Sounded"
                        },
                        {
                            "type": "text",
                            "name": "time_drill_concluded",
                            "title": "Time Drill Concluded"
                        },
                        {
                            "type": "text",
                            "name": "time_to_evacuate",
                            "title": "Time to Evacuate (fire evacuation drills only)"
                        },
                        {
                            "type": "checkbox",
                            "name": "type_of_drill",
                            "title": "Type of Drill",
                            "choices": [
                                { "value": "fire_evacuation", "text": "Fire / Evacuation" },
                                { "value": "lockdown", "text": "Lockdown" },
                                { "value": "modified_lockdown", "text": "Modified Lockdown" },
                                { "value": "earthquake", "text": "Earthquake" },
                                { "value": "tsunami", "text": "Tsunami" },
                                { "value": "medical_emergency", "text": "Medical Emergency" },
                                { "value": "weather_emergency", "text": "Weather Emergency" },
                                { "value": "other", "text": "Other" }
                            ]
                        },
                        {
                            "type": "checkbox",
                            "name": "notification_alert_method",
                            "title": "Notification / Alert Method",
                            "choices": [
                                { "value": "bell_buzzer", "text": "Bell or Buzzer" },
                                { "value": "enhanced_alert_system", "text": "Enhanced Alert System" },
                                { "value": "intercom", "text": "Intercom" },
                                { "value": "phone", "text": "Phone" },
                                { "value": "voice_notification", "text": "Voice Notification" },
                                { "value": "siren", "text": "Siren" },
                                { "value": "other", "text": "Other" }
                            ]
                        },
                        {
                            "type": "checkbox",
                            "name": "weather_conditions",
                            "title": "Weather Conditions",
                            "choices": [
                                { "value": "clear", "text": "Clear" },
                                { "value": "cloudy", "text": "Cloudy" },
                                { "value": "raining", "text": "Raining" },
                                { "value": "rain_wind", "text": "Rain and wind" },
                                { "value": "windy", "text": "Windy" },
                                { "value": "snow_sleet", "text": "Snow / Sleet" },
                                { "value": "hail", "text": "Hail" }
                            ]
                        },
                        {
                            "type": "checkbox",
                            "name": "participants",
                            "title": "Participants (check all that apply)",
                            "choices": [
                                { "value": "senior_management", "text": "Senior Management" },
                                { "value": "safety_personnel", "text": "Safety Personnel" },
                                { "value": "employees_staff", "text": "Employees/Staff" },
                                { "value": "security_officers", "text": "Security Officers" },
                                { "value": "law_enforcement", "text": "Law Enforcement" },
                                { "value": "fire_department", "text": "Fire Department" },
                                { "value": "emergency_medical_services", "text": "Emergency Medical Services" },
                                { "value": "county_emergency_mgmt", "text": "County Emergency Mgmt." },
                                { "value": "other", "text": "Other" }
                            ]
                        },
                        {
                            "type": "checkbox",
                            "name": "situation_at_start_of_drill",
                            "title": "Situation at Start of Drill",
                            "choices": [
                                { "value": "before_business_hours", "text": "Before Business Hours" },
                                { "value": "during_business_hours", "text": "During Business Hours" },
                                { "value": "peak_business_hours", "text": "Peak Business Hours" },
                                { "value": "lunch_time", "text": "Lunch Time" },
                                { "value": "after_business_hours", "text": "After Business Hours" },
                                { "value": "other", "text": "Other" }
                            ]
                        },
                        {
                            "type": "radiogroup",
                            "name": "management_previously_trained",
                            "title": "Management previously trained on emergency procedures this year?",
                            "choices": [
                                { "value": "yes", "text": "Yes" },
                                { "value": "no", "text": "No" }
                            ]
                        },
                        {
                            "type": "radiogroup",
                            "name": "employees_previously_trained",
                            "title": "Employees previously trained on emergency procedures this year?",
                            "choices": [
                                { "value": "yes", "text": "Yes" },
                                { "value": "no", "text": "No" }
                            ]
                        },
                        {
                            "type": "comment",
                            "name": "comments",
                            "title": "Comments"
                        }
                    ]
                },
                {
                    "name": "page2",
                    "elements": [
                        {
                            "type": "radiogroup",
                            "name": "incident_command_system_used",
                            "title": "Incident Command System Used?",
                            "choices": [
                                { "value": "yes", "text": "Yes" },
                                { "value": "no", "text": "No" }
                            ]
                        },
                        {
                            "type": "text",
                            "name": "incident_commander",
                            "title": "Incident Commander"
                        },
                        {
                            "type": "text",
                            "name": "operations_chief",
                            "title": "Operations Chief"
                        },
                        {
                            "type": "checkbox",
                            "name": "problems_encountered",
                            "title": "Problems Encountered (Check all that apply)",
                            "choices": [
                                { "value": "congestion_in_hallways", "text": "Congestion in hallways" },
                                { "value": "alarm_not_heard", "text": "Alarm not heard" },
                                { "value": "employees_unsure_of_what_to_do", "text": "Employees unsure of what to do / proper" },
                                { "value": "staff_unsure_of_responsibilities_response", "text": "Staff unsure of responsibilities / response" },
                                { "value": "weather_related_problems", "text": "Weather-related problems" },
                                { "value": "unable_to_lock_doors", "text": "Unable to lock doors" },
                                { "value": "windows_not_covered", "text": "Windows not covered" },
                                { "value": "windows_left_open", "text": "Windows left open" },
                                { "value": "doors_left_open", "text": "Doors left open" },
                                { "value": "lights_left_on", "text": "Lights left on" },
                                { "value": "personnel_not_accounted_for_attendance", "text": "Personnel not accounted for / attendance" },
                                { "value": "difficulties_with_evacuation_of_disabled_personnel", "text": "Difficulties with evacuation of disabled personnel, customers or visitors" },
                                { "value": "personnel_unaccounted_for", "text": "Personnel unaccounted for (note # below)" },
                                { "value": "radio_communication_problems", "text": "Radio communication problems" },
                                { "value": "network_computer_problems", "text": "Network / computer problems" },
                                { "value": "noise_impedes_communications", "text": "Noise impedes communications" },
                                { "value": "personnel_not_out_of_sight", "text": "Personnel not out of sight (lockdown drill)" },
                                { "value": "long_time_to_evacuate_building", "text": "Long time to evacuate building" },
                                { "value": "personnel_not_serious_about_drill", "text": "Personnel not serious about drill" },
                                { "value": "improper_or_unavailable_supplies", "text": "Improper or unavailable supplies (SIP)" },
                                { "value": "confusion", "text": "Confusion" },
                                { "value": "doors_or_exits_blocked", "text": "Doors or Exits blocked" },
                                { "value": "transportation", "text": "Transportation" },
                                { "value": "interagency_miscommunications", "text": "Interagency miscommunications" },
                                { "value": "command_communication_problems", "text": "Command communication problems" },
                                { "value": "other", "text": "Other" }
                            ]
                        },
                        {
                            "type": "comment",
                            "name": "extenuating_circumstances",
                            "title": "Extenuating Circumstances / Identified Factors / Special Conditions Simulated"
                        },
                        {
                            "type": "checkbox",
                            "name": "mitigation_plans",
                            "title": "Mitigation / Plans for Improvement",
                            "choices": [
                                { "value": "additional_management_training", "text": "Additional management training" },
                                { "value": "additional_staff_training", "text": "Additional staff training" },
                                { "value": "address_need_for_additional_equipment", "text": "Address need for additional equipment" },
                                { "value": "improved_emergency_supplies", "text": "Improved emergency supplies" },
                                { "value": "cooperative_planning_with_responders", "text": "Cooperative planning with responders" },
                                { "value": "revised_emergency_procedures", "text": "Revised emergency procedures" },
                                { "value": "other", "text": "Other" }
                            ]
                        },
                        {
                            "type": "comment",
                            "name": "corrective_efforts",
                            "title": "Explain corrective efforts here"
                        }
                    ]
                }
            ]
        }  



 



 


        var formData = $("#FormBuilder_JsonData").val();

        debugger;


        const creator = new SurveyCreator.SurveyCreator(creatorOptions);
        if(formData!="")
        {
        creator.text =  JSON.stringify(JSON.parse(formData));
        }
        creator.saveSurveyFunc = (saveNo, callback) => {
            //  window.localStorage.setItem("survey-json", creator.text);
            //  callback(saveNo, true);
            debugger;
            save();
  //          saveSurveyJson(
  //              "https://your-web-service.com/",
  //              creator.JSON,
  //              saveNo,
  //              callback
  //          );
        };

         creator.onUploadFile.add((_, options) => {
             const formData = new FormData();
             options.files.forEach(file => {
                 formData.append(file.name, file);
             });
             fetch(abp.appPath + 'App/FormBuilders/AddFile', {
                 method: "post",
                 body: formData
             }).then(response => response.json())
                 .then(result => {
                                  debugger;

                     options.callback(
                         "success",
                         // A link to the uploaded file
                         "https://example.com/files?name=" + result[options.files[0].name]
                     );
                 })
                 .catch(error => {
                     options.callback('error');
                 });
         });

    //    document.addEventListener("DOMContentLoaded", function () {
            creator.render("surveyCreator");
        //    });




         function saveSurveyJson(url, json, saveNo, callback) {
           fetch(url, {
             method: 'POST',
             headers: {
               'Content-Type': 'application/json;charset=UTF-8'
             },
             body: JSON.stringify(json)
           })
           .then(response => {
             if (response.ok) {
               callback(saveNo, true);
             } else {
               callback(saveNo, false);
             }
           })
           .catch(error => {
             callback(saveNo, false);
           });
        }


        $(document).on("click", '#generatePDF', function () {
            generatePDF()
        });

        // Function to generate PDF  
        function generatePDF() {
            debugger;
            creator.surveyModel = new Survey.Model(surveyJson);  

            creator.surveyModel.completeLastPage();
            const surveyData = creator.surveyModel.data;

            const { jsPDF } = window.jspdf;
            const doc = new jsPDF();

            doc.setFontSize(16);
            doc.text("Calibration Form Results", 10, 10);
            doc.setFontSize(12);

            let y = 20;
            for (const [key, value] of Object.entries(surveyData)) {
                let displayValue = value;
                if (typeof value === 'boolean') {
                    displayValue = value ? "Pass" : "Fail";
                }
                doc.text(`${key}: ${displayValue}`, 10, y);
                y += 10;
            }

            doc.save("Calibration_Form_Results.pdf");
        }  


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();

            _FormBuilderorganizationUnitLookupTableModal.open({ id: formBuilder.organizationUnitId, displayName: formBuilder.organizationUnitDisplayName }, function (data) {
                _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$formBuilderInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$formBuilderInformationForm.find('input[name=organizationUnitId]').val('');
        });
        debugger;



    var _OpenAIModal = new app.ModalManager({
        viewUrl: abp.appPath + 'App/FormBuilders/GetSurveyModal',
        modalClass: 'OpenAIModal'
    });

        $(document).on("click", ".AIbutton", function (e) {
            _OpenAIModal.open();

        });


        $(document).on("change",'input:radio[name="clType"]', function () {
            debugger;
            var id = this.value;
            

            if (id == "1") {
                $("#query").hide();
                $("#upload").show();

            }
            else {
                $("#upload").hide()
                $("#query").show();


            }

        });

        $(document).on('click',"#btnupload", function () {
            abp.ui.setBusy();

            //var fileExtension = ['xls', 'xlsx'];
            //var filename = $('#fileupload').val();
            //if (filename.length == 0) {
            //    alert("Please select a file.");
            //    return false;
            //}
            //else {
            //    var extension = filename.replace(/^.*\./, '');
            //    if ($.inArray(extension, fileExtension) == -1) {
            //        alert("Please select only excel files.");
            //        return false;
            //    }
            //}
            var fdata = new FormData();
            var fileUpload = $("#fileupload").get(0);
            var files = fileUpload.files;
            fdata.append(files[0].name, files[0]);
            $.ajax({
                type: "POST",
                dataType: 'json',
                url: abp.appPath + 'App/FormBuilders/GenerateForm',
                data: fdata,
                contentType: false,
                processData: false,
                success: function (response) {
                    debugger
                    abp.ui.clearBusy();

                    if (response) {
                                                            _OpenAIModal.close();

                        creator.text = JSON.stringify(JSON.parse(response));
                        creator.render("surveyCreator");

                    }
                   
                },
                error: function (e) {
                    abp.ui.clearBusy();

                    $('#divPrint').html(e.responseText);
                }
            });
        })


          $(document).on('click',".save-button", function () {
            abp.ui.setBusy();
            debugger;
            
           var data = "Create "+$("#template").val()+" "+ $("#que").val();

            $.ajax({
                type: "POST",
                dataType: 'json',
                url: abp.appPath + 'App/FormBuilders/GenerateForm',
               data: { query: data },
            
                success: function (response) {
                    debugger
                    abp.ui.clearBusy();

                    if (response) {
                                                            _OpenAIModal.close();

                        creator.text = JSON.stringify(JSON.parse(response));
                        creator.render("surveyCreator");

                    }
                   
                },
                error: function (e) {
                    abp.ui.clearBusy();

                    $('#divPrint').html(e.responseText);
                }
            });
        })

        //var $fbPages = $(document.getElementById("form-builder-pages"));
        //var addPageTab = document.getElementById("add-page-tab");
        //var fbInstances = [];

        //$fbPages.tabs({
        //    beforeActivate: function (event, ui) {
        //        if (ui.newPanel.selector === "#new-page") {
        //            return false;
        //        }
        //    }
        //});

        //addPageTab.addEventListener(
        //    "click",
        //    (click) => {
        //        const tabCount = document.getElementById("tabs").children.length;
        //        const tabId = "page-" + tabCount.toString();
        //        const $newPageTemplate = document.getElementById("new-page");
        //        const $newTabTemplate = document.getElementById("add-page-tab");
        //        const $newPage = $newPageTemplate.cloneNode(true);
        //        $newPage.setAttribute("id", tabId);
        //        $newPage.classList.add("fb-editor");
        //        const $newTab = $newTabTemplate.cloneNode(true);
        //        $newTab.removeAttribute("id");
        //        const $tabLink = $newTab.querySelector("a");
        //        $tabLink.setAttribute("contenteditable", "true");
        //        $tabLink.setAttribute("href", "#" + tabId);
        //        $tabLink.innerText = "Page " + tabCount;

        //        $newPageTemplate.parentElement.insertBefore($newPage, $newPageTemplate);
        //        $newTabTemplate.parentElement.insertBefore($newTab, $newTabTemplate);
        //        $fbPages.tabs("refresh");
        //        $fbPages.tabs("option", "active", tabCount - 1);
        //        fbInstances.push($($newPage).formBuilder());
        //    },
        //    false
        //);

        //fbInstances.push($(".fb-editor").formBuilder());

        ////$(document.getElementById("save-all")).click(function () {
        ////    const allData = fbInstances.map((fb) => {
        ////        console.log(fb.actions.getData());
        ////        return fb.formData;
        ////    });
        ////    console.log(allData);
        ////});

        function save() {
            debugger;
            if (!_$formBuilderInformationForm.valid()) {
                return;
            }
            if ($('#FormBuilder_OrganizationUnitId').prop('required') && $('#FormBuilder_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }



            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();
            //const allData = fbInstances.map((fb) => {
            //    console.log(fb.actions.getData());
            //    return fb.formData;
            //});
            formBuilder.JsonData = creator.text;


            abp.ui.setBusy();
            _formBuildersService.createOrEdit(
                formBuilder
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditFormBuilderModalSaved');

               
            }).always(function () {
                abp.ui.clearBusy();
             window.location = "/App/FormBuilders";

            });
        };

        function clearForm() {
            _$formBuilderInformationForm[0].reset();
        }

        $(document).on("click", '#saveBtn', function () {
            save(function () {
                window.location = "/App/FormBuilders";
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
})(jQuery);