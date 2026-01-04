"use strict";

// Class definition
var KTWizard4 = function () {
	// Base elements
	var _wizardEl;
	var _formEl;
	var _wizardObj;
	var _validations = [];
	var _objectivesService = abp.services.app.objectives;
	var _$objectiveInformationForm = $('form[name=ObjectiveInformationsForm]');
	_$objectiveInformationForm.validate();
	// Private functions
	var _initWizard = function () {
		// Initialize form wizard
		_wizardObj = new KTWizard(_wizardEl, {
			startStep: 1, // initial active step number
			clickableSteps: false  // allow step clicking
		});

		// Validation before going to next page
		_wizardObj.on('change', function (wizard) {
			debugger;
			if (wizard.getNewStep() == 1) {
				$(".team").show(); // Skip if stepped back
			}
			else {
				$(".team").hide();
			}

			if (wizard.getNewStep() == 2) {
				$(".text-dark").html(CKEDITOR.instances.description.getData())
			}
			if (_wizardObj.getNewStep() == 3) {
				if (!_$objectiveInformationForm.valid()) {
					return;
				}
				$("#description").val(CKEDITOR.instances.description.getData())

				var objective = _$objectiveInformationForm.serializeFormToObject();
				objective.ResposibleName = $("#userId option:selected").html(),
					objective.ObjectiveLevelName = $("#objectiveLevelId option:selected").html(),

					objective.DepartmentName = $("#organizationUnitId option:selected").html(),
					objective.agendaTask = getAllTasks(objective.Repeated);
				var checkboxes = $('#lnkobj').val();
				if (checkboxes != "") {
					var len = checkboxes.split(",");
					//for (var i = 0; i < len.length; i++) {
					//	data.push(len[i]);

					//}
					objective.linkedObjective = len
				}

				$.ajax({
					type: "POST",
					url: abp.appPath + 'App/Objectives/GetReport',
					dataType: "html",
					//   contentType: "application/json; charset=utf-8",
					//     async: false,
					data: { obj: objective },
					success: function (data) {
						debugger;
						$(".report").html("");
						$(".report").html(data);
						//  $("#form2")[0].reset();
					},
					error: function (data) {


					}
				});
				//_wizardObj.goNext();
			}


			// Validate form before change wizard step
			var validator = _validations[wizard.getStep() - 1]; // get validator for currnt step

			if (validator) {
				validator.validate().then(function (status) {
					if (status == 'Valid' && (($("input[type='radio'][name='isTeam']:checked").val() == "1" && $("#organizationUnitId").val() != "") || ($("input[type='radio'][name='isTeam']:checked").val() == "2" && $("#teamId").val() != ""))) {

						wizard.goTo(wizard.getNewStep());

						KTUtil.scrollTop();
					}
					else {
						
						if (($("input[type='radio'][name='isTeam']:checked").val() == "1" && $("#organizationUnitId").val() == "")) {
							abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnitDisplayName')));
                   return;
						}
						if (($("input[type='radio'][name='isTeam']:checked").val() == "2" && $("#teamId").val() == "")) {
							abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
							return;
						}
						
												abp.message.error("Sorry, looks like there are some errors detected, please try again.")

						// Swal.fire({
							// text: "Sorry, looks like there are some errors detected, please try again.",
							// icon: "error",
							// buttonsStyling: false,
							// confirmButtonText: "Ok, got it!",
							// customClass: {
								// confirmButton: "btn font-weight-bold btn-light"
							// }
						// }).then(function () {
							// KTUtil.scrollTop();
						// });
					}
				});
			}

			return false;  // Do not change wizard step, further action will be handled by he validator
		});

		// Change event
		_wizardObj.on('changed', function (wizard) {
			KTUtil.scrollTop();
		});

		// Submit event
		_wizardObj.on('submit', function (wizard) {
			if (!_$objectiveInformationForm.valid()) {
				return;
			}
		
			debugger;
			$("#description").val(CKEDITOR.instances.description.getData())

		
			var IsQuar = $('input[type="radio"][id="Objective_IsQuarterly"]:checked').val();
			var period = $("#Objective_ObjectivePeriod").val();
			if (IsQuar == "1") {
				const myArray = period.split(" ");
				if (myArray[0] == "Q1") {

					$("#Objective_FromDate").data("DateTimePicker").date("01/01/" + myArray[1]);
					$("#Objective_ToDate").data("DateTimePicker").date("03/31/" + myArray[1]);

				}
				else if (myArray[0] == "Q2") {
					$("#Objective_FromDate").data("DateTimePicker").date("04/01/" + myArray[1]);
					$("#Objective_ToDate").data("DateTimePicker").date("06/30/" + myArray[1]);
				}
				else if (myArray[0] == "Q3") {
					$("#Objective_FromDate").data("DateTimePicker").date("07/01" + myArray[1]);
					$("#Objective_ToDate").data("DateTimePicker").date("09/30/" + myArray[1]);
				}
				else {
					$("#Objective_FromDate").data("DateTimePicker").date("10/01" + myArray[1]);
					$("#Objective_ToDate").data("DateTimePicker").date("12/31/" + myArray[1]);
				}


			}
			else {


            }
			var objective = _$objectiveInformationForm.serializeFormToObject();
			objective.userId = objective["Objective.UserId"]

			objective.agendaTask = getAllTasks(objective.Repeated);
			var checkboxes = $('#lnkobj').val();
			var checkboxes1 = $('#UNlnkobj').val();

			//var data = [];
			if (checkboxes != "") {
				var len = checkboxes.split(",");
				//for (var i = 0; i < len.length; i++) {
				//	data.push(len[i]);

				//}
				objective.linkedObjective = len
			}
			if (checkboxes1 != "") {
				var len1 = checkboxes1.split(",");
				//for (var i = 0; i < len.length; i++) {
				//	data.push(len[i]);

				//}
				objective.UNlinkedObjective = len1
			}
			
			//objective.LinkedObjective = $("#lnkobj").val();

			abp.ui.setBusy();
			_objectivesService.createOrEdit(
				objective
			).done(function () {
				abp.notify.info(app.localize('SavedSuccessfully'));
				abp.event.trigger('app.createOrEditObjectiveModalSaved');
				window.location = "/App/Objectives";
				
			}).always(function () {
				abp.ui.clearBusy();
			});
		});
		
		
		function getAllTasks(objective) {
			var Tasks = [];
			debugger;
			$.each(objective, function (i, val) {

				val.AssignedToName = $("select[name='Repeated[" + i + "][0]'] option:selected").html();
				if ($("select[name='Repeated[" + i + "][resultType]'] option:selected").html() != "Other")
				{
					val.resultTypeName = $("select[name='Repeated[" + i + "][resultType]'] option:selected").html();

				}
				val.userId = $("select[name='Repeated[" + i + "][0]'] option:selected").val();

				//NewPurchaseItemExist = {
				//    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
				//    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
				//    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
				//    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
				//    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

				//};

				debugger;
				console.log(val);
				if (val.title != "")
				{ 
					Tasks.push(val);
				}
			});

			return Tasks;
		}
	}

	var _initValidation = function () {
		// Init form validation rules. For more info check the FormValidation plugin's official documentation:https://formvalidation.io/
		// Step 1
		_validations.push(FormValidation.formValidation(
			_formEl,
			{
				fields: {
					//objectiveCode: {
					//	validators: {
					//		notEmpty: {
					//			message: 'Objective Code is required'
					//		}
					//	}
					//},
					objectiveLevelId: {
						validators: {
							notEmpty: {
								message: 'Objective Level is required'
							}
						}
					},
					isTeam: {
						validators: {
							notEmpty: {
								message: 'Please Select'
							}
						}
					},
					isQuarterly: {
						validators: {
							notEmpty: {
								message: 'Please Select'
							}
						}
					}
					
					
				},
				plugins: {
					trigger: new FormValidation.plugins.Trigger(),
					// Bootstrap Framework Integration
					bootstrap: new FormValidation.plugins.Bootstrap({
						//eleInvalidClass: '',
						eleValidClass: '',
					})
				}
			}
		));

		// Step 2
		_validations.push(FormValidation.formValidation(
			_formEl,
			{
				fields: {
					address1: {
						validators: {
							notEmpty: {
								message: 'Address is required'
							}
						}
					},
					postcode: {
						validators: {
							notEmpty: {
								message: 'Postcode is required'
							}
						}
					},
					city: {
						validators: {
							notEmpty: {
								message: 'City is required'
							}
						}
					},
					state: {
						validators: {
							notEmpty: {
								message: 'State is required'
							}
						}
					},
					country: {
						validators: {
							notEmpty: {
								message: 'Country is required'
							}
						}
					}
				},
				plugins: {
					trigger: new FormValidation.plugins.Trigger(),
					// Bootstrap Framework Integration
					bootstrap: new FormValidation.plugins.Bootstrap({
						//eleInvalidClass: '',
						eleValidClass: '',
					})
				}
			}
		));

		// Step 3
		_validations.push(FormValidation.formValidation(
			_formEl,
			{
				fields: {
					ccname: {
						validators: {
							notEmpty: {
								message: 'Credit card name is required'
							}
						}
					},
					ccnumber: {
						validators: {
							notEmpty: {
								message: 'Credit card number is required'
							},
							creditCard: {
								message: 'The credit card number is not valid'
							}
						}
					},
					ccmonth: {
						validators: {
							notEmpty: {
								message: 'Credit card month is required'
							}
						}
					},
					ccyear: {
						validators: {
							notEmpty: {
								message: 'Credit card year is required'
							}
						}
					},
					cccvv: {
						validators: {
							notEmpty: {
								message: 'Credit card CVV is required'
							},
							digits: {
								message: 'The CVV value is not valid. Only numbers is allowed'
							}
						}
					}
				},
				plugins: {
					trigger: new FormValidation.plugins.Trigger(),
					// Bootstrap Framework Integration
					bootstrap: new FormValidation.plugins.Bootstrap({
						//eleInvalidClass: '',
						eleValidClass: '',
					})
				}
			}
		));
		
		
		
		
	}





	return {
		// public functions
		init: function () {
			_wizardEl = KTUtil.getById('kt_wizard');
			_formEl = KTUtil.getById('kt_form');

			_initWizard();
			_initValidation();
		}
	};
}();

jQuery(document).ready(function () {
	KTWizard4.init();
});
