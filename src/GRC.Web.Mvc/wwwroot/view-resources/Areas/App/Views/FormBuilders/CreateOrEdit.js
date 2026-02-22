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
                        $("#organizationUnitId").select2();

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



        const surveyJson ={  
  "pages": [  
    {  
      "name": "page1",  
      "elements": [  
        {  
          "type": "text",  
          "name": "organization_name",  
          "title": "ORGANIZATION NAME",  
          "defaultValue": "Rawabi Specialized Contracting Company (RSCC)"  
        },  
        {  
          "type": "text",  
          "name": "address",  
          "title": "ADDRESS(ES)",  
          "defaultValue": "Building No. 2966, 6718 10th Street, Al Aqrabiyah Dist. Al Khobar 34446, Kingdom of Saudi Arabia"  
        },  
        {  
          "type": "text",  
          "name": "management_representative",  
          "title": "MANAGEMENT REPRESENTATIVE",  
          "defaultValue": "Mr. Georgy Cherian"  
        },  
        {  
          "type": "text",  
          "name": "program_prep_date",  
          "title": "PROGRAM PREP. DATE",  
          "defaultValue": "10.05.2022"  
        },  
        {  
          "type": "text",  
          "name": "audit_date",  
          "title": "AUDIT DATE",  
          "defaultValue": "08.06.2022"  
        },  
        {  
          "type": "text",  
          "name": "standard",  
          "title": "STANDARD",  
          "defaultValue": "ISO 9001:2015"  
        },  
        {  
          "type": "text",  
          "name": "audit_type",  
          "title": "AUDIT TYPE",  
          "defaultValue": "Recertification Audit"  
        },  
        {  
          "type": "text",  
          "name": "audit_objective",  
          "title": "AUDIT OBJECTIVE",  
          "defaultValue": "Reviewing the appropriateness of the standard requirements and deficiencies, reporting on opportunities for improvement."  
        },  
        {  
          "type": "text",  
          "name": "audit_criteria",  
          "title": "AUDIT CRITERIA",  
          "defaultValue": "Standard on Auditing and Customer Management system documentation created by and defined processes."  
        },  
        {  
          "type": "text",  
          "name": "audit_team_lead_auditor",  
          "title": "Lead Auditor",  
          "defaultValue": "Adil Nazir"  
        },  
        {  
          "type": "text",  
          "name": "audit_team_auditor1",  
          "title": "Auditor-1"  
        },  
        {  
          "type": "text",  
          "name": "audit_team_auditor2",  
          "title": "Auditor-2"  
        },  
        {  
          "type": "text",  
          "name": "audit_team_technical_expert",  
          "title": "Technical Expert"  
        },  
        {  
          "type": "text",  
          "name": "scope",  
          "title": "SCOPE",  
          "defaultValue": "General Contracting, Construction Work for Residential, Commercial & Industrial Projects, Concrete Remediation, Repairs Works for Roofing & Waterproofing Systems; Plant and Industrial Maintenance Works, Marine Construction and Dredging"  
        },  
        {  
          "type": "text",  
          "name": "audit_duration",  
          "title": "AUDIT DURATION",  
          "defaultValue": "1.0 Man-Day"  
        },  
        {  
          "type": "text",  
          "name": "audit_language",  
          "title": "AUDIT LANGUAGE",  
          "defaultValue": "English"  
        }  
      ]  
    },  
    {  
      "name": "page2",  
      "elements": [  
        {  
          "type": "matrix",  
          "name": "audit_plan",  
          "title": "AUDIT PLAN",  
          "columns": [  
            "Time",  
            "Audit Area / Department / Site",  
            "Processes / Activity / Standard / Clause",  
            "Department / Branch / Responsible Person",  
            "Audit Team"  
          ],  
          "rows": [  
            {  
              "value": "row1",  
              "text": "09:00 - 09:30",  
              "defaultValue": ["Opening Meeting", "Introduction of the organization, Audit Objectives, Criteria, Scope, Audit Plan (ISO 9001: Clause 4.1, 4.2, 4.3, 4.4)", "Management, MR, HODs", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row2",  
              "text": "09:30 - 10:45",  
              "defaultValue": ["Leadership (ISO 9001: Clause 5.1, 5.2, 5.3)", "Review of Leadership and Commitment, appropriateness of the QMS with policy, objectives and context of the organization, organizational roles, responsibilities and authorities", "Management", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row3",  
              "text": "10:45 - 11:30",  
              "defaultValue": ["Planning for the Management System (ISO 9001: Clause 6.1, 6.2, 6.3)", "Review of Identified risks and opportunities of the organization, Actions to address risks and opportunities, quality objectives and planning to achieve them, Planning of changes", "Operation Manager / MR", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row4",  
              "text": "11:30 - 12:30",  
              "defaultValue": ["Support Functions (ISO 9001: Clause 7.1)", "Resources, Environment for the operation of processes, Competence, Awareness, Communication, Documented information / revision management (ISO 9001: Clause 7.2 - 7.5)", "HOD / HR / MR", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row5",  
              "text": "12:30 - 13:30",  
              "defaultValue": ["Lunch Break", "", "", "", "", "", ""]  
            },  
            {  
              "value": "row6",  
              "text": "13:30 - 14:30",  
              "defaultValue": ["Operational Activities Review (ISO 9001: Clause 8.1, 8.2, 8.4, 8.5, 8.6, 8.7)", "Operational Departments, Infrastructure and resources, Information for external providers, relevant risks & opportunities, Quality Plan for Service / SOP, Maintenance of records, Documented Information, Relevant Work instructions, Risk based thinking, Quality Control and Assurance, Non-conforming output, Identification and Traceability, Post-delivery activities, Preservation, Release of products and services", "Operations Manager / MR", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row7",  
              "text": "14:30 - 15:30",  
              "defaultValue": ["MR FUNCTIONS (ISO 9001: Clause 9.1, 9.2, 9.3 & 10.1, 10.2, 10.3)", "Internal Audits, Management Reviews, Nonconformity & Corrective Actions, Analysis of Data and Improvement", "MR", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row8",  
              "text": "15:30 - 16:30",  
              "defaultValue": ["Audit Report Preparation", "", "", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row9",  
              "text": "16:30 - 16:45",  
              "defaultValue": ["Closing Meeting", "Summary of Findings", "Management, MR, HOD", "LA", "A1", "A2", "TE"]  
            },  
            {  
              "value": "row10",  
              "text": "17:00",  
              "defaultValue": ["End of the audit", "", "", "", "", "", ""]  
            }  
          ]  
        }  
      ]  
    },  
    {  
      "name": "page3",  
      "elements": [  
        {  
          "type": "text",  
          "name": "approval_name",  
          "title": "Approval of the Company: Name/Surname:"  
        },  
        {  
          "type": "text",  
          "name": "approval_date",  
          "title": "Date:"  
        },  
        {  
          "type": "text",  
          "name": "approval_stamp",  
          "title": "Stamp:"  
        },  
        {  
          "type": "text",  
          "name": "approval_signature",  
          "title": "Signature:"  
        }  
      ]  
    }  
  ]  
}  




 



 


        var formData = $("#FormBuilder_JsonData").val();

        debugger;


        const creator = new SurveyCreator.SurveyCreator(creatorOptions);
            //    creator.text =  JSON.stringify(surveyJson);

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
            // Show AI overlay instead of setBusy
            if (typeof FormAI !== 'undefined' && FormAI.show) {
                FormAI.show(app.localize('ZakiIsThinking'), app.localize('AIAnalyzingDocument'), 'document');
            } else {
                abp.ui.setBusy();
            }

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
                    if (typeof FormAI !== 'undefined' && FormAI.hide) {
                        FormAI.hide();
                    } else {
                        abp.ui.clearBusy();
                    }

                    if (response) {
                                                            _OpenAIModal.close();

                        creator.text = JSON.stringify(JSON.parse(response));
                        creator.render("surveyCreator");

                    }

                },
                error: function (e) {
                    if (typeof FormAI !== 'undefined' && FormAI.hide) {
                        FormAI.hide();
                    } else {
                        abp.ui.clearBusy();
                    }

                    $('#divPrint').html(e.responseText);
                }
            });
        })


          $(document).on('click',".save-button", function () {
            // Show AI overlay instead of setBusy
            if (typeof FormAI !== 'undefined' && FormAI.show) {
                FormAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingForm'), 'form');
            } else {
                abp.ui.setBusy();
            }

           var data = "Create "+$("#template").val()+" "+ $("#que").val();

            $.ajax({
                type: "POST",
                dataType: 'json',
                url: abp.appPath + 'App/FormBuilders/GenerateForm',
               data: { query: data },

                success: function (response) {
                    if (typeof FormAI !== 'undefined' && FormAI.hide) {
                        FormAI.hide();
                    } else {
                        abp.ui.clearBusy();
                    }

                    if (response) {
                                                            _OpenAIModal.close();

                        creator.text = JSON.stringify(JSON.parse(response));
                        creator.render("surveyCreator");

                    }

                },
                error: function (e) {
                    if (typeof FormAI !== 'undefined' && FormAI.hide) {
                        FormAI.hide();
                    } else {
                        abp.ui.clearBusy();
                    }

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
            formBuilder.organizationUnitId = $("#organizationUnitId").val();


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