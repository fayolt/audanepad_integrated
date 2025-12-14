

"use strict";
//var connection = new signalR.HubConnectionBuilder().withUrl("/NotificationHub").build();


var connection = new signalR.HubConnectionBuilder()
    .configureLogging(signalR.LogLevel.Debug)
   // .withUrl("https://audanepadapps.com/NotificationHub", {
    .withUrl("http://localhost:5000/NotificationHub", {
    //  skipNegotiation: true,
     // transport: signalR.HttpTransportType.WebSockets
    })
    .build();



connection.on("sendToUser", (empmodel) => {
    var IdentityUserId = $("#IdentityUserId").val();  
    var SysAdminIndicator = $("#SysAdminIndicator").val();  
    var divisionheadindicatorvar = $("#DivisionHeadIndicator").val(); 
    var DirectorIndicator = $("#DirectorIndicator").val(); 
    var OCEOIndicator = $("#OCEOIndicator").val(); 

    var model_obj = jQuery.parseJSON(empmodel);

    alert(model_obj.DivisionHeadIndicator);


    if(model_obj.OCEOIndicator == OCEOIndicator)
    {
        document.getElementById("procurementdeptmain").innerHTML = model_obj.ProcurementCategoryMain;
        document.getElementById("procprocesstotal").innerHTML = model_obj.ProcurementProcessingforProcurementDept;
        document.getElementById("procprocesstask").innerHTML = model_obj.ProcurementProcessingforProcurementDept;


        document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
        document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
        document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept
    }
    else if(model_obj.DirectorIndicator == DirectorIndicator)
    {
        document.getElementById("procurementdeptmain").innerHTML = model_obj.ProcurementCategoryMain;
        document.getElementById("procprocesstotal").innerHTML = model_obj.ProcurementProcessingforProcurementDept;
        document.getElementById("procprocesstask").innerHTML = model_obj.ProcurementProcessingforProcurementDept;


        document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
        document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
        document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept
    }
    else if(model_obj.DivisionHeadIndicator == DivisionHeadIndicator)
    {
        document.getElementById("procurementdeptmain").innerHTML = model_obj.ProcurementCategoryMain;
        document.getElementById("procprocesstotal").innerHTML = model_obj.ProcurementProcessingforProcurementDept;
        document.getElementById("procprocesstask").innerHTML = model_obj.ProcurementProcessingforProcurementDept;


        document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
        document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
        document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept

    }


  


    // if(IdentityUserId==model_obj.IdentityUserId)
    // {
    //     if(model_obj.Procurement==true)
    //     {
    //         document.getElementById("procurementdeptmain").innerHTML = model_obj.ProcurementCategoryMain;
    //         document.getElementById("procprocesstotal").innerHTML = model_obj.ProcurementProcessingforProcurementDept;
    //         document.getElementById("procprocesstask").innerHTML = model_obj.ProcurementProcessingforProcurementDept;


    //         document.getElementById("workplandeptmain").innerHTML = model_obj.ProgrammeCategoryMain;
    //         document.getElementById("wpprocesstotal").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
    //         document.getElementById("wpprocesstask").innerHTML = model_obj.WorkplanTasksforProgrammeDept;
    //     }
    // }





  // var notificationdiv=document.getElementById("procurementdeptmain");
  // notificationdiv.appendChild(procdeptMainIndicator)

});
connection.start().catch(function (err) {
    return console.error(err.toString());
});












/*connection.start().then(function () {

}).catch(function (err) {
    return console.error(err.toString());
});*/