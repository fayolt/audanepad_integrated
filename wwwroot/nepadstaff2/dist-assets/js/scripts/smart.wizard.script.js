"use strict";

$(document).ready(function () {
  // Step show event
  $("#smartwizard").on("showStep", function (e, anchorObject, stepNumber, stepDirection, stepPosition) {
    //alert("You are on step "+stepNumber+" now");
    if (stepPosition === 'first') {
      $("#prev-btn").addClass('disabled');
    } else if (stepPosition === 'final') {
      $("#next-btn").addClass('disabled');
    } else {
      $("#prev-btn").removeClass('disabled');
      $("#next-btn").removeClass('disabled');
    }
  }); // Toolbar extra buttons

  var btnFinish = $('<button></button>').text('Finish').addClass('btn btn-info').on('click', function () {
   // alert('Finish Clicked');

   // var url="/NEPADStaff/WorkplanDraftList"
    // non_redirect_blank(url);


    var projid = $("#Project_Id").val();  
    var fyear = $("#FYear").val();  
    var fperiod = $("#FPeriod").val();  
    var periodtxt = $("#FisPeriod").val();  
    var empid = $("#Employee_Id").val(); 
    var dirid = $("#Directorate_Id").val(); 
    var divid = $("#Division_Id").val(); 
    var progid = $("#Programme_Id").val();  
    var mainrecid = $("#WPMainRecordId").val();

    var dialog = $('#dialog');
    var undo = $("#undo");

    function onClose() {
        undo.fadeIn();
    }

    if(mainrecid === "" && typeof mainrecid === "string")
    {
        $.ajax({
                    type: "POST",
                    url: '/Admin/CheckMainWPRecordStatus',     //your action
                    //data:{"projid": projid, "fyear": fyear, "fperiod": fperiod, "selectkeys": this.selectedKeyNames().join(","), "empid": empid, selectedrows: JSON.parse( JSON.stringify(models))},
                    data:{"projid": projid, "fyear": fyear, "fperiod": fperiod, "empid": empid, "dirid": dirid, "divid": divid, "progid": progid, "periodtxt": periodtxt},
                    dataType: 'json',
                    success: function (result) {
                        var response = result.rtnmsg;
                        var mainwprecordid = result.rtnmainrecid;

                        if (response == "recordfound") {

                           $("#windowstaff").append("<div id='getstaffwindow'></div>");

                           var wnd2 = $("#getstaffwindow").kendoWindow({
                                //actions: ["Close"],
                                draggable: true,
                                modal: true,
                                animation: false,
                                resizable: true,
                                content: "/NEPADStaff/ReviewAndSubmitWorkplan?mainrecordid=" + mainwprecordid,
                                width: 600,
                                height: 500,

                                title: "Review and Submit Workplan",
                                // close: onClose,
                                deactivate: function () {
                                    this.destroy();
                                }

                            }).data("kendoWindow");
                            wnd2.center().open();
                            
                        }
                        else if(response == "norecord")
                        {

                            dialog.kendoDialog({
                                width: "300px",
                                title: "No Outcome or MTP",
                                closable: false,
                                modal: true,
                                content: "<p>Please define at least one outcome or link an MTP Priority to the workplan<p>",
                                actions: [
                                    { text: 'Ok' }
                                ],
                                close: onClose
                            });

                            dialog.data("kendoDialog").open();
                            undo.fadeOut();
                        }

                    },
                    error: function (data) {
                                
                    }
                })


    }
    else
    {
       $("#windowstaff").append("<div id='getstaffwindow'></div>");
       
          var wnd2 = $("#getstaffwindow").kendoWindow({
              //actions: ["Close"],
              draggable: true,
              modal: true,
              animation: false,
              resizable: true,
              content: "/NEPADStaff/ReviewAndSubmitWorkplan?mainrecordid=" + mainrecid,
              width: 600,
              height: 500,

              title: "Review and Submit Workplan",
              // close: onClose,
              deactivate: function () {
                  this.destroy();
              }

          }).data("kendoWindow");
          wnd2.center().open();

    }



  });
  var btnCancel = $('<button></button>').text('Cancel').addClass('btn btn-danger').on('click', function () {
    $('#smartwizard').smartWizard("reset");
  }); // Smart Wizard

  $('#smartwizard').smartWizard({
    selected: 0,
    theme: 'default',
    transitionEffect: 'fade',
    showStepURLhash: true,
    toolbarSettings: {
     // toolbarPosition: 'both',
      toolbarButtonPosition: 'end',
      toolbarExtraButtons: [btnFinish]
      //toolbarExtraButtons: [btnFinish, btnCancel]
    }
  }); // External Button Events

  $("#reset-btn").on("click", function () {
    // Reset wizard
    $('#smartwizard').smartWizard("reset");
    return true;
  });
  $("#prev-btn").on("click", function () {
    // Navigate previous
    $('#smartwizard').smartWizard("prev");
    return true;
  });
  $("#next-btn").on("click", function () {
    // Navigate next
    $('#smartwizard').smartWizard("next");
    return true;
  });
  $("#theme_selector").on("change", function () {
    // Change theme
    $('#smartwizard').smartWizard("theme", $(this).val());
    return true;
  }); // Set selected theme on page refresh

  $("#theme_selector").change();
});

