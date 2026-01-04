"use strict";

// Class definition
var KTWizard2 = function () {
	// Base elements
	var _wizardEl;
	var _formEl;
	var _wizardObj;
	var _validations = [];
	var _improvementProjectsService = abp.services.app.improvementProjects;
	var _$improvementProjectInformationForm = $('form[name=ImprovementProjectInformationsForm]');
	_$improvementProjectInformationForm.validate();
	// Private functions
	//var _initValidation = function () {
	//	// Init form validation rules. For more info check the FormValidation plugin's official documentation:https://formvalidation.io/
	//	// Step 1
	//	_validations.push(FormValidation.formValidation(
	//		_formEl,
	//		{
	//			fields: {
	//				title: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Title is required'
	//						}
	//					}
	//				},
	//				projectTypeId: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Project type is required'
	//						}
	//					}
	//				},
	//				projectSubTypeId: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Project sub type is required'
	//						}
	//					}
	//				},
	//				startDate: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Start date is required'
	//						}
	//					}
	//				},
	//				endDate: {
	//					validators: {
	//						notEmpty: {
	//							message: 'End date is required'
	//						}
	//					}
	//				},
					
					
	//			},
	//			plugins: {
	//				trigger: new FormValidation.plugins.Trigger(),
	//				// Bootstrap Framework Integration
	//				bootstrap: new FormValidation.plugins.Bootstrap({
	//					//eleInvalidClass: '',
	//					eleValidClass: '',
	//				})
	//			}
	//		}
	//	));

	//	// Step 2
	//	_validations.push(FormValidation.formValidation(
	//		_formEl,
	//		{
	//			fields: {
	//				package: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Package details is required'
	//						}
	//					}
	//				},
	//				weight: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Package weight is required'
	//						},
	//						digits: {
	//							message: 'The value added is not valid'
	//						}
	//					}
	//				},
	//				width: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Package width is required'
	//						},
	//						digits: {
	//							message: 'The value added is not valid'
	//						}
	//					}
	//				},
	//				height: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Package height is required'
	//						},
	//						digits: {
	//							message: 'The value added is not valid'
	//						}
	//					}
	//				},
	//				packagelength: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Package length is required'
	//						},
	//						digits: {
	//							message: 'The value added is not valid'
	//						}
	//					}
	//				}
	//			},
	//			plugins: {
	//				trigger: new FormValidation.plugins.Trigger(),
	//				// Bootstrap Framework Integration
	//				bootstrap: new FormValidation.plugins.Bootstrap({
	//					//eleInvalidClass: '',
	//					eleValidClass: '',
	//				})
	//			}
	//		}
	//	));

	//	// Step 3
	//	_validations.push(FormValidation.formValidation(
	//		_formEl,
	//		{
	//			fields: {
	//				delivery: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Delivery type is required'
	//						}
	//					}
	//				},
	//				packaging: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Packaging type is required'
	//						}
	//					}
	//				},
	//				preferreddelivery: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Preferred delivery window is required'
	//						}
	//					}
	//				}
	//			},
	//			plugins: {
	//				trigger: new FormValidation.plugins.Trigger(),
	//				// Bootstrap Framework Integration
	//				bootstrap: new FormValidation.plugins.Bootstrap({
	//					//eleInvalidClass: '',
	//					eleValidClass: '',
	//				})
	//			}
	//		}
	//	));

	//	// Step 4
	//	_validations.push(FormValidation.formValidation(
	//		_formEl,
	//		{
	//			fields: {
	//				locaddress1: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Address is required'
	//						}
	//					}
	//				},
	//				locpostcode: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Postcode is required'
	//						}
	//					}
	//				},
	//				loccity: {
	//					validators: {
	//						notEmpty: {
	//							message: 'City is required'
	//						}
	//					}
	//				},
	//				locstate: {
	//					validators: {
	//						notEmpty: {
	//							message: 'State is required'
	//						}
	//					}
	//				},
	//				loccountry: {
	//					validators: {
	//						notEmpty: {
	//							message: 'Country is required'
	//						}
	//					}
	//				}
	//			},
	//			plugins: {
	//				trigger: new FormValidation.plugins.Trigger(),
	//				// Bootstrap Framework Integration
	//				bootstrap: new FormValidation.plugins.Bootstrap({
	//					//eleInvalidClass: '',
	//					eleValidClass: '',
	//				})
	//			}
	//		}
	//	));
	//}

	var _initWizard = function () {
		// Initialize form wizard
		_wizardObj = new KTWizard(_wizardEl, {
			startStep: 1, // initial active step number
			clickableSteps: false  // allow step clicking
		});

		// Validation before going to next page
		_wizardObj.on('change', function (wizard) {
			debugger
			if (wizard.getNewStep() == 1) {
				$(".team").show(); // Skip if stepped back
			}
			else {
				$(".team").hide();
            }
			if (_wizardObj.getNewStep() == 5) {
				if (!_$improvementProjectInformationForm.valid()) {
					return;
				}
				$("#description").val(CKEDITOR.instances.description.getData())

				var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();
				improvementProject.ApproverName = $("#projectApproverId option:selected").html(),
					improvementProject.ManagerName = $("#projectManagerId option:selected").html(),
					improvementProject.DepartmentName = $("#organizationUnitId option:selected").html(),

					
					improvementProject.ProjectTypeName = $("#projectTypeId option:selected").html(),
					improvementProject.ProjectSubTypeName = $("#projectSubTypeId option:selected").html();

					var ProjectResources = [];
				var ProjectGoal = [];
				var WeekDay = [];

				$("#description").val(CKEDITOR.instances.description.getData())
				$("#ProjectResources :selected").each(function () {
					ProjectResources.push(this.value);
				});
				$("#ProjectGoal :selected").each(function () {
					debugger
					ProjectGoal.push(this.text);
				});
				$('[name="DayId"]').each(function (i, e) {
					if ($(e).is(':checked')) {
						debugger
						//  var comma = areaofinterest.length === 0 ? '' : ',';
						WeekDay.push(e.id); //(comma + e.value);
					}
				});
				debugger;
				improvementProject.ProjectBudget = getAllTasks(improvementProject.Repeated,false);
				improvementProject.ProjectResources = getAllTasks(improvementProject.Repeated1,true),
					improvementProject.ProjectGoals = ProjectGoal,
					improvementProject.ProjectDays = WeekDay
				$.ajax({
					type: "POST",
					url: abp.appPath + 'App/ImprovementProjects/GetReport',
					dataType: "html",
					//   contentType: "application/json; charset=utf-8",
					//     async: false,
					data: { obj: improvementProject },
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
					if (status == 'Valid') {
						wizard.goTo(wizard.getNewStep());

						KTUtil.scrollTop();
					} else {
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
			//var $valid = $("#kt_form").valid();
			//debugger;
			//if (!$valid) {
			//	validator.focusInvalid();
			//} else {
			//	wizard.goTo(wizard.getNewStep());

			////			KTUtil.scrollTop();
			//}
			return true;  // Do not change wizard step, further action will be handled by he validator
		});

		// Change event
		_wizardObj.on('changed', function (wizard) {
			KTUtil.scrollTop();
		});
		//var prevButton = _wizardObj.querySelector('[data-wizard-type="action-prev"]');
		//var nextButton = _wizardObj.querySelector('[data-wizard-type="action-next"]');
		//nextButton.addEventListener('click', function () {
			
			// Go to the next step only if validation is success
	//	});
		
		// Submit event

		_wizardObj.on('submit', function (wizard) {
			if (!_$improvementProjectInformationForm.valid()) {
				return;
			}
		
			var ProjectResources = [];
			var ProjectGoal = [];
			var WeekDay = [];

			$("#description").val(CKEDITOR.instances.description.getData())
			$("#ProjectResources :selected").each(function () {
				ProjectResources.push(this.value);
			});
			$("#ProjectGoal :selected").each(function () {
				ProjectGoal.push(this.value);
			});
			$('[name="DayId"]').each(function (i, e) {
				if ($(e).is(':checked')) {
					//  var comma = areaofinterest.length === 0 ? '' : ',';
					WeekDay.push(e.value); //(comma + e.value);
				}
			});


			var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();
			improvementProject.ProjectBudget = getAllTasks(improvementProject.Repeated,false);
			improvementProject.ProjectResources = getAllTasks(improvementProject.Repeated1,true),
				improvementProject.ProjectGoal = ProjectGoal,
				improvementProject.ProjectDay = WeekDay

			abp.ui.setBusy();
			_improvementProjectsService.createOrEdit(
				improvementProject
			).done(function () {
				abp.notify.info(app.localize('SavedSuccessfully'));
				abp.event.trigger('app.createOrEditImprovementProjectModalSaved');
				window.location = "/App/ImprovementProjects";
				//if (typeof (successCallback) === 'function') {
				//	successCallback();
				//}
			}).always(function () {
				abp.ui.clearBusy();
			});
			
		});
		//function getAllTasks(improvementProject) {
		//	var Budget = [];
		//	debugger;
		//	$.each(improvementProject, function (i, val) {
		//		//NewPurchaseItemExist = {
		//		//    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
		//		//    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
		//		//    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
		//		//    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
		//		//    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

		//		//};


		//		console.log(val);
		//		Budget.push(val);
		//	});

		//	return Budget;
		//}


		function getAllTasks(objective,check) {
			var Tasks = [];
			$.each(objective, function (i, val) {
				if (check) {
					val.RequiredResouseName = $("select[name='Repeated1[" + i + "][requiredResouseId]'] option:selected").html();
				}
			//	val.resultTypeName = $("select[name='Repeated[" + i + "][resultType]'] option:selected").html();

				//NewPurchaseItemExist = {
				//    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
				//    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
				//    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
				//    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
				//    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

				//};

				console.log(val);
				Tasks.push(val);
			});

			return Tasks;
		}

	}

	return {
		// public functions
		init: function () {
			_wizardEl =  KTUtil.getById('kt_wizard');
			_formEl =  KTUtil.getById('kt_form');

		//	_initValidation();
			_initWizard();
		}
	};
}();

jQuery(document).ready(function () {
	KTWizard2.init();
});
