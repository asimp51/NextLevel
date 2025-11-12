ï»¿(function ($) {
    app.modals.CreateOrEditInterestedPartyModal = function () {

        var _interestedPartiesService = abp.services.app.interestedParties;

        var _modalManager;
        var _$interestedPartyInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$interestedPartyInformationForm = _modalManager.getModal().find('form[name=InterestedPartyInformationsForm]');
            _$interestedPartyInformationForm.validate();

            modal.find('#kt_repeater_1').repeater({
                repeaters: [{
                    selector: '.inner-repeater',
                    show: function () {

                        $(this).slideDown();
                    },

                    hide: function (deleteElement) {
                        abp.message.confirm(
                            app.localize('Are you sure you want to delete this element?'),
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    $(this).slideUp(deleteElement);

                                    //_organizationUnitService.deleteOrganizationUnit({
                                    //    id: node.id
                                    //}).done(function () {
                                    //    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    //    instance.delete_node(node);
                                    //    organizationTree.refreshUnitCount();
                                    //}).fail(function (err) {
                                    //    setTimeout(function () { abp.message.error(err.message); }, 500);
                                    //});
                                }
                            }
                        );
                        //if (confirm('Are you sure you want to delete this element?')) {
                        //    $(this).slideUp(deleteElement);
                        //}
                    },
                }],
                show: function () {
                    $(".selectpicker").selectpicker()

                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    abp.message.confirm(
                        app.localize('Are you sure you want to delete this element?'),
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                $(this).slideUp(deleteElement);

                                //_organizationUnitService.deleteOrganizationUnit({
                                //    id: node.id
                                //}).done(function () {
                                //    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                //    instance.delete_node(node);
                                //    organizationTree.refreshUnitCount();
                                //}).fail(function (err) {
                                //    setTimeout(function () { abp.message.error(err.message); }, 500);
                                //});
                            }
                        }
                    );

                    //abp.message.confirm(
                    //    'Are you sure you want to delete this element?',
                    //    function (isConfirmed) {
                    //        if (isConfirmed) {
                    //            $(this).slideUp(deleteElement);
                    //        }
                    //    }
                    //);
                    //if (confirm('Are you sure you want to delete this element?')) {
                    //    $(this).slideUp(deleteElement);
                    //}
                }
            });

        };

		  

        this.save = function () {
            if (!_$interestedPartyInformationForm.valid()) {
                return;
            }
            InterestedPartyList=[];
            var interestedParty = _$interestedPartyInformationForm.serializeFormToObject();
            debugger
            for (i in interestedParty.Repeated) {
                var json = {};
                json["Id"] = interestedParty.Repeated[i].id == "" ? 0 : interestedParty.Repeated[i].id || '';
                json["interestedPartyName"] = interestedParty.Repeated[i].interestedPartyName || '';
                json["OrganizationUnitId"] = interestedParty.Repeated[i].OrganizationUnitId || '';

                InterestedPartyList.push(json);
                InterestedPartyIssueList = [];

                for (j in interestedParty.Repeated[i].Repeated0) {
                    var json1 = {};
                    json1["Id"] = interestedParty.Repeated[i].Repeated0[j].impactid == "" ? 0 : interestedParty.Repeated[i].Repeated0[j].impactid || '';
                    json1["needs"] = interestedParty.Repeated[i].Repeated0[j].needs || '';
                    json1["opportunity"] = interestedParty.Repeated[i].Repeated0[j].opportunity || '';
                    json1["risk"] = interestedParty.Repeated[i].Repeated0[j].risk || '';

                    InterestedPartyIssueList.push(json1);
                    InterestedPartyList[i].InterestedPartyIssueList = InterestedPartyIssueList;

                }
            }
            interestedParty.InterestedPartyList = InterestedPartyList,
			 _modalManager.setBusy(true);
			 _interestedPartiesService.createOrEdit(
				interestedParty
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInterestedPartyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);