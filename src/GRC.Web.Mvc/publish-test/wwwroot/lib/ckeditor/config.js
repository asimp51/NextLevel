/**
 * @license Copyright (c) 2003-2021, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see https://ckeditor.com/legal/ckeditor-oss-license
 */

CKEDITOR.editorConfig = function( config ) {
   config.font_names =
        'Calibri/Calibri, Verdana, Geneva, sans-serif;' +
        'Arial/Arial, Helvetica, sans-serif;' +
        'Comic Sans MS/Comic Sans MS, cursive;' +
        'Courier New/Courier New, Courier, monospace;' +
        'Georgia/Georgia, serif;' +
        'Lucida Sans Unicode/Lucida Sans Unicode, Lucida Grande, sans-serif;' +
        'Tahoma/Tahoma, Geneva, sans-serif;' +
        'Times New Roman/Times New Roman, Times, serif;' +
        'Trebuchet MS/Trebuchet MS, Helvetica, sans-serif;' +
        'Verdana/Verdana, Geneva, sans-serif;';


	config.toolbar_Basic = [  
       { name: 'basicstyles', items: ['Bold', 'Italic', 'Underline', 'Strike', 'Subscript', 'Superscript', '-', 'CopyFormatting', 'RemoveFormat'] }, 
	   { name: 'styles', items: ['Styles', 'Format', 'Font', 'FontSize'] },  
		{ name: 'speech', items: ['CKWebSpeech'] }
    ];  
	config.toolbarGroups = [
		{ name: 'basicstyles', groups: [ 'basicstyles', 'cleanup' ] },
		{ name: 'paragraph', groups: [  'indent', 'blocks', 'align', 'bidi', 'paragraph' ] },
		{ name: 'styles', groups: [ 'styles' ] },
		{ name: 'document', groups: [ 'mode', 'document', 'doctools' ] },
		{ name: 'insert', groups: [ 'insert' ] },
        { name: 'ckwebspeech' },
        { name: 'document', groups: ['Undo', 'Redo'] },
        { name: 'links', groups: ['EmojiPanel', 'Link', 'Unlink'] },
		{ name: 'clipboard', groups: [ 'clipboard', 'undo' ] },
		{ name: 'editing', groups: [ 'find', 'selection', 'spellchecker', 'editing' ] },
		{ name: 'colors', groups: [ 'colors' ]},
		'/',
		'/',
		'/',
		{ name: 'forms', groups: [ 'forms' ] },
		'/',
		{ name: 'links', groups: [ 'links' ] },
		'/',
		{ name: 'tools', groups: [ 'tools' ] },
		{ name: 'others', groups: [ 'others' ] },
		/*{ name: 'about', groups: [ 'about' ] }*/
    ];
    //recordmp3js,
    config.extraPlugins = 'base64image,emoji,ckwebspeech,font,mentions,textmatch,ajax,xml,autotag,autocomplete,textwatcher,button,dialog,balloontoolbar,balloonpanel';
	    config.removePlugins = 'easyimage,elementspath,cloudservices,image';

config.ckwebspeech = {
  'culture' : 'en-us',
  'commandvoice' : 'okay', // trigger command listener
  'commands': [            // action list
    // {'[action]': '['text to trigger action']'}
    {'newline': 'new line'},
    {'newparagraph': 'new paragraph'},
    {'undo': 'undo'},
    {'redo': 'redo'}
  ]
};

    config.recordmp3js = {
            "record_limit": 60,
            "upload_url": "http://your-php-file-upload-server/upload",
                "get_link_url": "http://your-php-file-upload-server/get_link"
    
    };
config.mentions =  [{
          feed: function (options, callback) {
              var xhr = new XMLHttpRequest();
              xhr.onreadystatechange = function () {
                  if (xhr.readyState == 4) {
                      if (xhr.status == 200) {
                          var data = JSON.parse(this.responseText);
                          callback(data.result);
                      } else {
                          callback([]);
                      }
                  }
              }
                        //  $.get(abp.appPath + "App/RiskMatrixes/UpdateRiskMatrixToolVC", { IsTool: false }, function (data) { $(".RiskMatrixTool").html(data); });

              xhr.open('GET', abp.appPath +'App/Users/GetUsers?name=' + encodeURIComponent(options.query));
              xhr.send();
          },
          itemTemplate: '<li data-id="{id}">' +
              '<span><img src="/Profile/GetProfilePictureByUser?userId={id}&profilePictureId={profilePictureId}" class="profile-image-sm rounded-circle" />{fullName}</span>' +

            '</li>',
          outputTemplate: '<a href="#" id="{id}">@{fullName}</a><span>&nbsp;</span>',
          minChars: 0
        },

    ];

    config.removeButtons = 'Format,Source,Save,NewPage,Preview,Print,Cut,Copy,Paste,PasteText,SelectAll,Find,Undo,Redo,Form,TextField,Radio,Textarea,Select,Button,Subscript,Superscript,RemoveFormat,Blockquote,CreateDiv,JustifyLeft,JustifyCenter,JustifyRight,JustifyBlock,BidiLtr,BidiRtl,Language,Anchor,Flash,HorizontalRule,Smiley,SpecialChar,PageBreak,Iframe,Maximize,ShowBlocks,About,Styles,ExportPdf,Templates,PasteFromWord,Checkbox,ImageButton,HiddenField,BGColor,Outdent,Indent';


// ADD THIS FOR BASE64IMAGE DEFAULTS



  
};