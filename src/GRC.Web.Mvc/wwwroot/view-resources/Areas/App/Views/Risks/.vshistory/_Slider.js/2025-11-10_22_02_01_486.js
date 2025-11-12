ï»¿(function ($) {
    app.modals.SliderModal = function () {

        
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
           $('.glide__bullet, .glide__slide, .glide__arrow').on('click', function(index) {
               debugger;
    var whichSlide;

    var activeSlide = $(this).attr('data-slide');
    if (activeSlide > 0) {
      whichSlide = ($(this).index() + 1);

    } else {
      whichSlide = $(".glide__slides > .active").data("slide") -1 ;
      if ($(this).hasClass('glide__arrow--next')) {
        whichSlide = (whichSlide + 2);
        if (whichSlide > $(".glide__slide").length) {
          whichSlide = 1;
        }

      }
      if (whichSlide <= 0) {
        whichSlide = $(".glide__slide").length;
      }

    }

    $('.glide__bullet').removeClass('active');
    $('.glide__slide').removeClass('active').removeAttr('style');
    $('#slide-' + whichSlide).addClass('active');
    $('#button-' + whichSlide).addClass('active');
     $('#PRId').val(whichSlide);
    makeSomeTiles(whichSlide);
  });


  function makeSomeTiles(whichSlide) {
    var i = (10 - whichSlide);
    $('.glide__slide').each(function(index) {
      var letDoThis;
      var indexRedux = (index + 1);
      if (indexRedux == whichSlide) {
        $(this).css({
          'z-index': '1000',
          'transform': 'scale(1)'
        });
        i = 8;
      }

      if (indexRedux < whichSlide) {
        $(this).css({
          'z-index': (indexRedux + 1),
          'transform': 'scale(1, ' + ((i / 10) + .08) + ')'
        });
        i++;
      }

      if (indexRedux > whichSlide) {
        $(this).css({
          'z-index': (10 - indexRedux),
          'transform': 'scale(1, ' + ((i / 10) + .08) + ')'
        });
        i--;
      }

    });

  }

        };

		  
        this.save = function () {

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Risks/LinkedProject',
                dataType: "html",
                data: { IsSelected: true, RiskProjectId: $("#PRId").val()/* , ObjectiveId: ObjectiveId */ },
                async: false,
                success: function (data) {
                    debugger
                    _modalManager.close();

                    $(".RiskActivity").html("");
                    $(".RiskActivity").html(data);

                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="increment"]').length;
                            $(this).find("span[id='increment'").text(repeaterItems);
                            //var el = $(this).prev().find(".R").children().children("input").attr("id");
                            //el = parseInt(el.slice(-1));

                            //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                            //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                            //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                            //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                            //}
                            debugger;
                            if ($(this).find("a").length != 0) {
                                var id = $(this).find("a")[0].id;
                                $(this).find("a[id='" + id + "'").attr('id', "");
                                $(this).find("div[class='input-group-append'").attr('id', "");

                                $(this).find("div")[6].innerHTML = "";

                            }
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("a").length != 0) {
                                id = $(this).find("a")[0].id;
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _riskActivitiesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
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
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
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
                    });

                },
                error: function (data) {

                },
            });
        };

       
    };
})(jQuery);